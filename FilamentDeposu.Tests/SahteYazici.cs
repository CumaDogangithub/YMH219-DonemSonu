using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// Testler için sahte Bambu Lab yazıcısı: bilgisayarın içinde (127.0.0.1) çalışan, TLS'li, çok küçük bir
    /// MQTT 3.1.1 sunucusu. Gerçek yazıcı gibi kullanıcı "bblp" + erişim kodu ister, sertifikasındaki ad
    /// seri numarasıdır ve "pushall" isteğine tam durumu gönderir.
    /// </summary>
    internal sealed class SahteYazici : IDisposable
    {
        public const string Seri = "20P6TEST0000001";
        public const string Kod = "12345678";

        private readonly TcpListener _dinleyici;
        private readonly X509Certificate2 _sertifika;
        private readonly CancellationTokenSource _iptal = new();
        private readonly List<Istemci> _istemciler = new();
        private readonly object _kilit = new();

        /// <summary>"pushall" isteğine gönderilecek rapor (JSON).</summary>
        public string TamDurum { get; set; } = YaziciRaporuTestleri.TekNozulTamDurum;

        /// <summary>true ise "pushall" isteğine cevap vermez.</summary>
        public bool Sessiz { get; set; }

        public int Port { get; }

        /// <summary>Erişim kodu kabul edilen bağlantı sayısı.</summary>
        public int BaglantiSayisi { get; private set; }

        /// <summary>İstemcinin request konusuna gönderdiği mesajlar.</summary>
        public List<string> GelenIstekler { get; } = new();

        public SahteYazici(string sertifikaAdi = Seri)
        {
            _sertifika = SertifikaOlustur(sertifikaAdi);
            _dinleyici = new TcpListener(IPAddress.Loopback, 0);
            _dinleyici.Start();
            Port = ((IPEndPoint)_dinleyici.LocalEndpoint).Port;
            _ = KabulEtAsync();
        }

        /// <summary>Kendinden imzalı, adı (CN) verilen sertifika. Windows'ta anahtarın TLS'de kullanılabilmesi için PFX'ten yüklenir.</summary>
        public static X509Certificate2 SertifikaOlustur(string ad)
        {
            using RSA anahtar = RSA.Create(2048);
            var istek = new CertificateRequest($"CN={ad}", anahtar, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            using X509Certificate2 gecici = istek.CreateSelfSigned(DateTimeOffset.Now.AddDays(-1), DateTimeOffset.Now.AddDays(30));
            return X509CertificateLoader.LoadPkcs12(gecici.Export(X509ContentType.Pfx), null);
        }

        private sealed class Istemci
        {
            public required SslStream Akis { get; init; }
            public required TcpClient Tcp { get; init; }
            public SemaphoreSlim YazmaKilidi { get; } = new(1, 1);
        }

        private async Task KabulEtAsync()
        {
            while (!_iptal.IsCancellationRequested)
            {
                TcpClient tcp;
                try
                {
                    tcp = await _dinleyici.AcceptTcpClientAsync(_iptal.Token);
                }
                catch (Exception)
                {
                    return;
                }
                _ = IstemciyiYonetAsync(tcp);
            }
        }

        private async Task IstemciyiYonetAsync(TcpClient tcp)
        {
            var akis = new SslStream(tcp.GetStream(), leaveInnerStreamOpen: false);
            var istemci = new Istemci { Akis = akis, Tcp = tcp };
            try
            {
                await akis.AuthenticateAsServerAsync(_sertifika, clientCertificateRequired: false, checkCertificateRevocation: false);
                lock (_kilit)
                    _istemciler.Add(istemci);

                while (!_iptal.IsCancellationRequested)
                {
                    (int tur, byte[] govde) = await PaketOkuAsync(akis);
                    switch (tur)
                    {
                        case 1: // CONNECT
                            byte kod = BaglanmaKodu(govde);
                            await YazAsync(istemci, new byte[] { 0x20, 0x02, 0x00, kod });
                            if (kod != 0)
                                return;
                            lock (_kilit)
                                BaglantiSayisi++;
                            break;
                        case 8: // SUBSCRIBE → SUBACK (hepsi QoS 0)
                            int konuSayisi = KonuSayisi(govde);
                            var suback = new List<byte> { 0x90, (byte)(2 + konuSayisi), govde[0], govde[1] };
                            suback.AddRange(Enumerable.Repeat((byte)0, konuSayisi));
                            await YazAsync(istemci, suback.ToArray());
                            break;
                        case 3: // PUBLISH (QoS 0)
                            int konuUzunlugu = (govde[0] << 8) | govde[1];
                            string konu = Encoding.UTF8.GetString(govde, 2, konuUzunlugu);
                            string yuk = Encoding.UTF8.GetString(govde, 2 + konuUzunlugu, govde.Length - 2 - konuUzunlugu);
                            if (konu == $"device/{Seri}/request")
                            {
                                lock (_kilit)
                                    GelenIstekler.Add(yuk);
                                if (yuk.Contains("pushall") && !Sessiz)
                                    await YayinlaAsync(istemci, TamDurum);
                            }
                            break;
                        case 12: // PINGREQ → PINGRESP
                            await YazAsync(istemci, new byte[] { 0xD0, 0x00 });
                            break;
                        case 14: // DISCONNECT
                            return;
                    }
                }
            }
            catch (Exception)
            {
                // İstemci bağlantıyı kapattı ya da test bağlantıyı kopardı.
            }
            finally
            {
                lock (_kilit)
                    _istemciler.Remove(istemci);
                akis.Dispose();
                tcp.Dispose();
            }
        }

        /// <summary>CONNECT paketindeki kullanıcı adı ve parolayı denetler: 0 kabul, 4 hatalı kullanıcı/parola.</summary>
        private static byte BaglanmaKodu(byte[] govde)
        {
            int i = 0;
            string Metin()
            {
                int uzunluk = (govde[i] << 8) | govde[i + 1];
                string s = Encoding.UTF8.GetString(govde, i + 2, uzunluk);
                i += 2 + uzunluk;
                return s;
            }

            Metin();                       // protokol adı ("MQTT")
            i++;                           // sürüm (4)
            byte bayraklar = govde[i++];
            i += 2;                        // keep alive
            Metin();                       // istemci kimliği
            string kullanici = (bayraklar & 0x80) != 0 ? Metin() : string.Empty;
            string parola = (bayraklar & 0x40) != 0 ? Metin() : string.Empty;
            return kullanici == "bblp" && parola == Kod ? (byte)0 : (byte)4;
        }

        private static int KonuSayisi(byte[] govde)
        {
            int i = 2, sayi = 0;
            while (i < govde.Length)
            {
                int uzunluk = (govde[i] << 8) | govde[i + 1];
                i += 2 + uzunluk + 1;
                sayi++;
            }
            return sayi;
        }

        private static async Task<(int Tur, byte[] Govde)> PaketOkuAsync(Stream akis)
        {
            int ilk = await BaytOkuAsync(akis);
            int uzunluk = 0, carpan = 1;
            int bayt;
            do
            {
                bayt = await BaytOkuAsync(akis);
                uzunluk += (bayt & 0x7F) * carpan;
                carpan *= 128;
            } while ((bayt & 0x80) != 0);

            byte[] govde = new byte[uzunluk];
            await akis.ReadExactlyAsync(govde);
            return (ilk >> 4, govde);
        }

        private static async Task<int> BaytOkuAsync(Stream akis)
        {
            byte[] tek = new byte[1];
            await akis.ReadExactlyAsync(tek);
            return tek[0];
        }

        private async Task YayinlaAsync(Istemci istemci, string json)
        {
            byte[] konu = Encoding.UTF8.GetBytes($"device/{Seri}/report");
            byte[] yuk = Encoding.UTF8.GetBytes(json);
            int kalan = 2 + konu.Length + yuk.Length;

            var paket = new List<byte> { 0x30 };
            do
            {
                byte b = (byte)(kalan % 128);
                kalan /= 128;
                if (kalan > 0)
                    b |= 0x80;
                paket.Add(b);
            } while (kalan > 0);
            paket.Add((byte)(konu.Length >> 8));
            paket.Add((byte)(konu.Length & 0xFF));
            paket.AddRange(konu);
            paket.AddRange(yuk);
            await YazAsync(istemci, paket.ToArray());
        }

        private static async Task YazAsync(Istemci istemci, byte[] veri)
        {
            await istemci.YazmaKilidi.WaitAsync();
            try
            {
                await istemci.Akis.WriteAsync(veri);
                await istemci.Akis.FlushAsync();
            }
            finally
            {
                istemci.YazmaKilidi.Release();
            }
        }

        /// <summary>Bağlı tüm istemcilere rapor gönderir (yazıcının kendiliğinden gönderdiği değişiklikler gibi).</summary>
        public async Task RaporGonderAsync(string json)
        {
            List<Istemci> hepsi;
            lock (_kilit)
                hepsi = _istemciler.ToList();
            foreach (Istemci istemci in hepsi)
            {
                try
                {
                    await YayinlaAsync(istemci, json);
                }
                catch (Exception)
                {
                    // Bu arada bağlantısı kapanan istemci; gerçek yazıcı da ona gönderemezdi.
                }
            }
        }

        /// <summary>Tüm bağlantıları aniden keser (yazıcı kapanmış ya da ağ kopmuş gibi).</summary>
        public void BaglantilariKopar()
        {
            lock (_kilit)
            {
                foreach (Istemci istemci in _istemciler)
                    istemci.Tcp.Client.Close();
            }
        }

        public void Dispose()
        {
            _iptal.Cancel();
            _dinleyici.Stop();
            BaglantilariKopar();
            _sertifika.Dispose();
        }
    }
}
