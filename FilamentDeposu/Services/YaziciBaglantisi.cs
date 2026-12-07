using System.IO;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using FilamentDeposu.Models;
using MQTTnet;
using MQTTnet.Exceptions;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FilamentDeposu.Services
{
    /// <summary>Bağlantı kurulamadığında kullanıcıya gösterilecek Türkçe açıklamayla fırlatılır.</summary>
    public sealed class YaziciBaglantiHatasi : Exception
    {
        /// <summary>true: ayar düzeltilmeden çözülmez (erişim kodu yanlış, sertifika başka yazıcının); yeniden denenmez.</summary>
        public bool Kalici { get; }

        public YaziciBaglantiHatasi(string mesaj, bool kalici, Exception? ic = null) : base(mesaj, ic) => Kalici = kalici;
    }

    /// <summary>
    /// Bambu Lab yazıcısına yerel ağdan MQTT ile bağlanır ve durum raporlarını dinler (yalnızca okur,
    /// yazıcıya komut göndermez). Bağlantı: TLS, port 8883, kullanıcı "bblp", parola = erişim kodu.
    ///
    /// <see cref="Baslat"/> arka planda çalışan bir döngü başlatır: bağlanır, tam durumu ister ("pushall"),
    /// raporları biriktirir; bağlantı koparsa artan aralıklarla yeniden dener. Her değişiklikte
    /// <see cref="DurumDegisti"/> olayı, Baslat'ın çağrıldığı iş parçacığında (arayüzde) tetiklenir.
    /// </summary>
    public sealed class YaziciBaglantisi : IDisposable
    {
        public const int Port = 8883;
        public const string KullaniciAdi = "bblp";

        /// <summary>Yazıcıdan tam durum isteği (cevabı report konusuna gelir).</summary>
        public const string TamDurumIstegi = "{\"pushing\":{\"sequence_id\":\"0\",\"command\":\"pushall\"}}";

        private static readonly TimeSpan BaglanmaSuresi = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan HamDosyaAraligi = TimeSpan.FromSeconds(10);

        /// <summary>
        /// Bir Baslat çağrısının çalışması. Durdur'dan sonra eski döngünün geç gelen bildirimleri
        /// yeni bağlantının durumunu ezmesin diye her çalışmanın verisi ayrı tutulur.
        /// </summary>
        private sealed class Oturum
        {
            public readonly CancellationTokenSource Iptal = new();
            public readonly object Kilit = new();
            public JObject Ham = new();
            public DateTime? SonRapor;
            public DateTime SonDosyaYazimi = DateTime.MinValue;

            public bool Bitti => Iptal.IsCancellationRequested;
        }

        private SynchronizationContext? _arayuz;
        private readonly object _kilit = new();
        private Oturum? _oturum;
        private YaziciDurumu _durum = YaziciDurumu.Ayarlanmadi();

        public YaziciBaglantisi()
        {
            _arayuz = SynchronizationContext.Current;
        }

        /// <summary>Durum değişince (bağlantı ya da yazıcıdan yeni rapor) tetiklenir.</summary>
        public event EventHandler<YaziciDurumu>? DurumDegisti;

        public YaziciDurumu Durum
        {
            get { lock (_kilit) return _durum; }
        }

        /// <summary>Kaçıncı denemede ne kadar beklenecek; varsayılan <see cref="BeklemeSuresi"/>. Testlerde kısaltılır.</summary>
        public Func<int, TimeSpan> BeklemeHesabi { get; set; } = BeklemeSuresi;

        /// <summary>Doluysa biriken ham durum (JSON) en fazla 10 sn'de bir bu dosyaya yazılır; alan adlarını incelemek için.</summary>
        public string? HamDurumDosyasi { get; set; }

        /// <summary>Bağlantıyı başlatır; çalışan bir bağlantı varsa önce onu durdurur.</summary>
        public void Baslat(YaziciAyarlari ayarlar)
        {
            // Nesne formun alan ilk değerlerinde oluşturulduysa arayüz bağlamı o an henüz kurulmamış olabilir.
            _arayuz ??= SynchronizationContext.Current;
            Durdur();
            YaziciAyarlari a = YaziciAyarService.Duzenle(ayarlar);
            if (!a.Tamam)
            {
                Bildir(null, YaziciDurumu.Ayarlanmadi());
                return;
            }

            var oturum = new Oturum();
            lock (_kilit)
                _oturum = oturum;
            _ = Task.Run(() => DonguAsync(oturum, a));
        }

        /// <summary>Bağlantıyı kapatır. Arka plandaki döngü kendiliğinden biter (beklenmez).</summary>
        public void Durdur()
        {
            Oturum? oturum;
            lock (_kilit)
            {
                oturum = _oturum;
                _oturum = null;
            }
            oturum?.Iptal.Cancel();
        }

        public void Dispose() => Durdur();

        // ===============================================================
        // Arka plan döngüsü
        // ===============================================================

        private async Task DonguAsync(Oturum o, YaziciAyarlari ayarlar)
        {
            CancellationToken iptal = o.Iptal.Token;
            int deneme = 0;
            while (!iptal.IsCancellationRequested)
            {
                string mesaj;
                Bildir(o, BaglantiDurumu.Baglaniyor, deneme == 0 ? "Bağlanıyor…" : "Yeniden bağlanıyor…");
                try
                {
                    using IMqttClient istemci = new MqttClientFactory().CreateMqttClient();
                    var koptu = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
                    istemci.ApplicationMessageReceivedAsync += e =>
                    {
                        MesajIsle(o, e.ApplicationMessage.ConvertPayloadToString());
                        return Task.CompletedTask;
                    };

                    lock (o.Kilit)
                    {
                        o.Ham = new JObject();
                        o.SonRapor = null;
                    }
                    await BaglanAsync(istemci, ayarlar, iptal);
                    istemci.DisconnectedAsync += e =>
                    {
                        koptu.TrySetResult(KopmaNedeni(e));
                        return Task.CompletedTask;
                    };
                    if (!istemci.IsConnected)
                        koptu.TrySetResult("Bağlantı koptu.");

                    deneme = 0;
                    Bildir(o, BaglantiDurumu.Bagli, "Bağlı");
                    using (iptal.Register(() => koptu.TrySetCanceled()))
                        mesaj = await koptu.Task;
                }
                catch (OperationCanceledException) when (iptal.IsCancellationRequested)
                {
                    return;
                }
                catch (YaziciBaglantiHatasi ex) when (ex.Kalici)
                {
                    Bildir(o, BaglantiDurumu.Hata, ex.Message);
                    return;
                }
                catch (YaziciBaglantiHatasi ex)
                {
                    mesaj = ex.Message;
                }
                catch (Exception ex)
                {
                    mesaj = "Bağlantı hatası: " + IcHata(ex).Message;
                }

                deneme++;
                TimeSpan bekleme = BeklemeHesabi(deneme);
                Bildir(o, BaglantiDurumu.Koptu, $"{mesaj} {bekleme.TotalSeconds:0} sn sonra yeniden denenecek.");
                try
                {
                    await Task.Delay(bekleme, iptal);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }

        /// <summary>Yeniden denemeden önce beklenecek süre: 5, 10, 20, 40, sonra hep 60 saniye.</summary>
        public static TimeSpan BeklemeSuresi(int deneme) =>
            TimeSpan.FromSeconds(Math.Min(60, 5 * Math.Pow(2, Math.Clamp(deneme - 1, 0, 4))));

        private void MesajIsle(Oturum o, string metin)
        {
            YaziciDurumu yeni;
            string? dosyaYolu = null;
            string? dosyaIcerigi = null;
            lock (o.Kilit)
            {
                if (o.Bitti || !YaziciRaporu.Isle(o.Ham, metin))
                    return;
                o.SonRapor = DateTime.Now;
                YaziciDurumu simdiki = Durum;
                yeni = YaziciRaporu.Coz(o.Ham, simdiki.Baglanti, simdiki.Mesaj, o.SonRapor);

                if (HamDurumDosyasi != null && DateTime.Now - o.SonDosyaYazimi >= HamDosyaAraligi)
                {
                    o.SonDosyaYazimi = DateTime.Now;
                    dosyaYolu = HamDurumDosyasi;
                    dosyaIcerigi = o.Ham.ToString(Formatting.Indented);
                }
            }

            Bildir(o, yeni);
            if (dosyaYolu != null && dosyaIcerigi != null)
                HamDosyayaYaz(dosyaYolu, dosyaIcerigi);
        }

        private static void HamDosyayaYaz(string yol, string icerik)
        {
            try
            {
                File.WriteAllText(yol, icerik);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Yalnızca inceleme amaçlı; yazılamazsa bağlantıyı etkilemesin.
            }
        }

        private void Bildir(Oturum o, BaglantiDurumu baglanti, string mesaj)
        {
            YaziciDurumu yeni;
            lock (o.Kilit)
                yeni = YaziciRaporu.Coz(o.Ham, baglanti, mesaj, o.SonRapor);
            Bildir(o, yeni);
        }

        /// <summary>Durumu günceller ve olayı arayüz iş parçacığında tetikler. Durdurulmuş oturumun bildirimi atılır.</summary>
        private void Bildir(Oturum? o, YaziciDurumu durum)
        {
            lock (_kilit)
            {
                if (o != null && (o.Bitti || !ReferenceEquals(o, _oturum)))
                    return;
                _durum = durum;
            }

            if (_arayuz != null)
                _arayuz.Post(_ => { if (o == null || !o.Bitti) DurumDegisti?.Invoke(this, durum); }, null);
            else
                DurumDegisti?.Invoke(this, durum);
        }

        private static string KopmaNedeni(MqttClientDisconnectedEventArgs e) =>
            e.Exception is { } hata ? "Bağlantı koptu: " + IcHata(hata).Message : "Bağlantı koptu.";

        // ===============================================================
        // Bağlanma ve bağlantı testi
        // ===============================================================

        /// <summary>
        /// Bağlanır, rapor konusuna abone olur ve tam durumu ister. Bağlanamazsa YaziciBaglantiHatasi fırlatır.
        /// </summary>
        private static async Task BaglanAsync(IMqttClient istemci, YaziciAyarlari a, CancellationToken iptal)
        {
            string? sertifikaHatasi = null;
            MqttClientOptions secenekler = new MqttClientOptionsBuilder()
                .WithTcpServer(a.IpAdresi, a.Port)
                .WithCredentials(KullaniciAdi, a.ErisimKodu)
                .WithClientId("FilamentDeposu-" + Guid.NewGuid().ToString("N")[..8])
                .WithProtocolVersion(MqttProtocolVersion.V311)
                .WithCleanSession()
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(30))
                .WithTimeout(BaglanmaSuresi)
                .WithTlsOptions(tls => tls
                    .UseTls()
                    .WithCertificateValidationHandler(e => SertifikaGecerliMi(e.Certificate, a.SeriNo, out sertifikaHatasi)))
                .Build();

            // Yazıcı bağlantıyı reddederse (ör. erişim kodu yanlış) sonuç kodu kopma olayında gelir.
            MqttClientConnectResult? red = null;
            Func<MqttClientDisconnectedEventArgs, Task> izle = e =>
            {
                if (e.ConnectResult is { ResultCode: not MqttClientConnectResultCode.Success } sonuc)
                    red = sonuc;
                return Task.CompletedTask;
            };

            istemci.DisconnectedAsync += izle;
            try
            {
                MqttClientConnectResult sonuc = await istemci.ConnectAsync(secenekler, iptal);
                if (sonuc.ResultCode != MqttClientConnectResultCode.Success)
                    red = sonuc;
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw BaglantiHatasi(ex, red, sertifikaHatasi, a);
            }
            finally
            {
                istemci.DisconnectedAsync -= izle;
            }

            if (red != null)
                throw BaglantiHatasi(null, red, sertifikaHatasi, a);

            await istemci.SubscribeAsync(RaporKonusu(a.SeriNo), MqttQualityOfServiceLevel.AtMostOnce, iptal);
            await istemci.PublishStringAsync(IstekKonusu(a.SeriNo), TamDurumIstegi, MqttQualityOfServiceLevel.AtMostOnce, false, iptal);
        }

        /// <summary>
        /// Ayarları kaydetmeden önce dener: bağlanır, ilk durum raporunu bekler ve bağlantıyı kapatır.
        /// Başarılıysa yazıcının o anki durumunu döner; değilse YaziciBaglantiHatasi fırlatır.
        /// </summary>
        public static async Task<YaziciDurumu> TestEtAsync(YaziciAyarlari ayarlar, TimeSpan raporBekleme, CancellationToken iptal = default)
        {
            YaziciAyarlari a = YaziciAyarService.Duzenle(ayarlar);
            string? hata = YaziciAyarService.DogrulamaHatasi(a);
            if (hata != null || !a.Tamam)
                throw new YaziciBaglantiHatasi(hata ?? "IP adresi, seri numarası ve erişim kodu girilmeli.", kalici: true);

            using IMqttClient istemci = new MqttClientFactory().CreateMqttClient();
            var ham = new JObject();
            var ilkRapor = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            istemci.ApplicationMessageReceivedAsync += e =>
            {
                string metin = e.ApplicationMessage.ConvertPayloadToString();
                lock (ham)
                {
                    if (YaziciRaporu.Isle(ham, metin))
                        ilkRapor.TrySetResult(true);
                }
                return Task.CompletedTask;
            };

            await BaglanAsync(istemci, a, iptal);
            try
            {
                Task bitti = await Task.WhenAny(ilkRapor.Task, Task.Delay(raporBekleme, iptal));
                iptal.ThrowIfCancellationRequested();
                if (bitti != ilkRapor.Task)
                    throw new YaziciBaglantiHatasi(
                        "Yazıcıya bağlanıldı ama durum bilgisi gelmedi. Seri numarasını kontrol et; " +
                        "yazıcı yalnızca kendi seri numarasının konusuna rapor gönderir.", kalici: false);

                lock (ham)
                    return YaziciRaporu.Coz(ham, BaglantiDurumu.Bagli, "Bağlantı başarılı", DateTime.Now);
            }
            finally
            {
                try
                {
                    await istemci.DisconnectAsync(new MqttClientDisconnectOptionsBuilder().Build(), CancellationToken.None);
                }
                catch (Exception)
                {
                    // Test bitti; kapanırken oluşan hata önemsiz.
                }
            }
        }

        public static string RaporKonusu(string seriNo) => $"device/{seriNo}/report";

        public static string IstekKonusu(string seriNo) => $"device/{seriNo}/request";

        /// <summary>
        /// Yazıcının TLS sertifikası Bambu'nun kendi imzaladığı bir sertifikadır (Windows güvenmez) ve
        /// sertifikadaki ad (CN) yazıcının seri numarasıdır. Zincir yerine bu adı denetleriz: başka bir
        /// cihaz yazıcı gibi davranıp erişim kodunu almasın.
        /// </summary>
        public static bool SertifikaGecerliMi(X509Certificate? sertifika, string seriNo, out string? hata)
        {
            if (sertifika == null)
            {
                hata = "Yazıcı TLS sertifikası göndermedi.";
                return false;
            }

            using X509Certificate2 s = X509CertificateLoader.LoadCertificate(sertifika.GetRawCertData());
            string ad = s.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
            if (string.Equals(ad, seriNo, StringComparison.OrdinalIgnoreCase))
            {
                hata = null;
                return true;
            }

            hata = $"Bu IP adresindeki cihazın sertifikası {seriNo} seri numarasına ait değil (sertifikadaki ad: {ad}). " +
                   "IP adresini ve seri numarasını kontrol et.";
            return false;
        }

        private static YaziciBaglantiHatasi BaglantiHatasi(Exception? ex, MqttClientConnectResult? red, string? sertifikaHatasi, YaziciAyarlari a)
        {
            if (red?.ResultCode is MqttClientConnectResultCode.BadUserNameOrPassword or MqttClientConnectResultCode.NotAuthorized)
                return new YaziciBaglantiHatasi("Yazıcı erişim kodunu kabul etmedi. Yazıcı ekranındaki ağ ayarlarında yazan kodu kontrol et.", kalici: true, ex);
            if (sertifikaHatasi != null)
                return new YaziciBaglantiHatasi(sertifikaHatasi, kalici: true, ex);
            if (red != null)
                return new YaziciBaglantiHatasi($"Yazıcı bağlantıyı reddetti ({red.ResultCode}).", kalici: false, ex);

            Exception ic = ex == null ? new InvalidOperationException() : IcHata(ex);
            if (ic is SocketException or TimeoutException or MqttCommunicationTimedOutException || ex is TimeoutException)
                return new YaziciBaglantiHatasi(
                    $"Yazıcıya ulaşılamadı ({a.IpAdresi}:{a.Port}). Yazıcı açık mı, IP adresi doğru mu, bilgisayar aynı ağda mı?",
                    kalici: false, ex);
            if (ic is AuthenticationException)
                return new YaziciBaglantiHatasi("Yazıcıyla güvenli (TLS) bağlantı kurulamadı: " + ic.Message, kalici: false, ex);
            return new YaziciBaglantiHatasi("Yazıcıya bağlanılamadı: " + ic.Message, kalici: false, ex);
        }

        /// <summary>İç içe istisnaların en içtekini (asıl nedeni) bulur.</summary>
        private static Exception IcHata(Exception ex)
        {
            while (ex.InnerException != null)
                ex = ex.InnerException;
            return ex;
        }
    }
}
