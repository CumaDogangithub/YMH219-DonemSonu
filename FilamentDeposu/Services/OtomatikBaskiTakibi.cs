using System.Globalization;
using System.IO;
using FilamentDeposu.Models;

namespace FilamentDeposu.Services
{
    /// <summary>Otomatik baskı kaydının kullanıcıya gösterilecek bildirimi.</summary>
    public sealed class BaskiBildirimi
    {
        public string Baslik { get; init; } = string.Empty;
        public string Metin { get; init; } = string.Empty;
        /// <summary>Bir sorun var: kayıt açılamadı, makara yetmedi, baskının sonucu bilinmiyor.</summary>
        public bool Uyari { get; init; }
        /// <summary>Baskı geçmişi ya da makara gramları değişti; liste yenilenmeli.</summary>
        public bool KayitDegisti { get; init; }
        /// <summary>Kullanıcıya gösterilmez (yalnızca liste yenilenir), ör. sonradan gelen iptal koduyla durum düzeltildi.</summary>
        public bool Sessiz { get; init; }
        /// <summary>
        /// Windows bildirimi olarak gösterilir (bildirim merkezinde kalır): baskı başlarken makaradaki filament
        /// yetmeyecek ya da güvenlik payının altında.
        /// </summary>
        public bool WindowsBildirimi { get; init; }
    }

    /// <summary>Otomatik kayıt açılamadığında kullanıcıya gösterilecek açıklamayla fırlatılır.</summary>
    public sealed class OtomatikKayitHatasi : Exception
    {
        public OtomatikKayitHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }

    /// <summary>
    /// Yazıcının durumundan baskının başladığını ve bittiğini anlar.
    ///
    /// Baskı başlayınca (RUNNING) dosyasını yazıcının bildirdiği bulut bağlantısından indirip arşive koyar,
    /// basılan plakanın gramlarını okur, her filamenti beslendiği yuvadaki makarayla eşleştirir, "Basılıyor"
    /// kaydı açar ve gramları hemen makaralardan düşer. Baskı tamamlanırsa öyle kalır; iptal edilir ya da
    /// yarıda kalırsa yalnızca ilerleme yüzdesi kadarı kullanılmış sayılır, kullanılmayan kısım makaralara
    /// geri eklenir.
    ///
    /// Uygulama baskı sürerken ya da bittikten sonra yeniden açılırsa var olan kayıt devam ettirilir.
    /// Yazıcı başka bir baskıya geçmişken hâlâ "Basılıyor" görünen kaydın bitişi görülmemiştir: sonucu
    /// "bilinmiyor" yapılır, başta düşülen gram olduğu gibi kalır. Görmediği baskı için kayıt açmaz.
    /// </summary>
    public sealed class OtomatikBaskiTakibi
    {
        /// <summary>Yazıcının "baskı iptal edildi" hata kodları (0300-400C, 0500-400E).</summary>
        public static readonly IReadOnlySet<long> IptalKodlari = new HashSet<long> { 0x0300400C, 0x0500400E };

        /// <summary>Dosyayı bağlantıdan hedef yola indirir (uygulamada <see cref="BaskiArsivi.IndirAsync"/>).</summary>
        public delegate Task Indirici(string adres, string hedef, CancellationToken iptal);

        private readonly BaskiService _baskilar;
        private readonly SpoolService _makaralar;
        private readonly Indirici _indir;
        private readonly Func<double> _guvenlikPayi;

        // Durumlar sırayla işlenir: indirme sürerken gelen raporlardan yalnızca sonuncusu bekletilir.
        private readonly object _kilit = new();
        private bool _calisiyor;
        private YaziciDurumu? _bekleyen;

        private string _sonGorev = string.Empty;           // en son görülen görev (eski kayıtlar bir kez denetlenir)
        private string _sonBitis = string.Empty;           // işlenen son bitiş raporu (görev + durum)
        private string _kayitsizGorev = string.Empty;      // kaydı olmadığı bilinen görev (hazırlıkta her raporda aranmasın)
        private int? _takipEdilenBaskiId;                  // "Basılıyor" kaydı açık baskı
        private string _takipEdilenGorev = string.Empty;
        private int _enYuksekYuzde;                        // iptal edilirse yazıcı yüzdeyi sıfırlasa da bu kullanılır
        private readonly HashSet<string> _vazgecilenler = new();          // kaydı açılamayan görevler (bir kez bildirilir)
        private readonly HashSet<string> _kullanilanBaglantilar = new();  // önceki baskının bağlantısı yeniden kullanılmasın

        /// <param name="guvenlikPayi">"Yetecek mi?" güvenlik payı (%); verilmezse ayarlardan okunur.</param>
        public OtomatikBaskiTakibi(BaskiService baskilar, SpoolService makaralar, Indirici indir, Func<double>? guvenlikPayi = null)
        {
            _baskilar = baskilar;
            _makaralar = makaralar;
            _indir = indir;
            _guvenlikPayi = guvenlikPayi ?? (() => new AyarService().GuvenlikPayi());
        }

        /// <summary>Kayıt açıldığında, baskı bittiğinde ya da bir sorun olduğunda tetiklenir.</summary>
        public event EventHandler<BaskiBildirimi>? Bildirim;

        /// <summary>Şeritte görünen kısa kayıt durumu: "48,18 g düşüldü", "28,91 g geri eklendi"…; yoksa boş.</summary>
        public string KayitNotu { get; private set; } = string.Empty;

        /// <summary>Kayıt durumunun ayrıntısı (şeritte ipucu): makaralar ya da kaydın neden açılamadığı.</summary>
        public string KayitAyrintisi { get; private set; } = string.Empty;

        /// <summary>
        /// Veritabanı değişti (yedek geri yüklendi): hafızadaki takip durumu unutulur. Sonraki raporda kayıtlar,
        /// uygulama yeni açılmış gibi, veritabanından yeniden bulunur.
        /// </summary>
        public void Sifirla()
        {
            _sonGorev = _sonBitis = _kayitsizGorev = string.Empty;
            Birak();
            _vazgecilenler.Clear();
            _kullanilanBaglantilar.Clear();
            KayitNotu = KayitAyrintisi = string.Empty;
        }

        /// <summary>
        /// Yazıcının yeni durumunu işler. Uygulamada her raporda arayüz iş parçacığından çağrılır;
        /// önceki çağrı (dosya indirme) sürerken gelen durum, o bitince işlenir.
        /// </summary>
        public async Task IsleAsync(YaziciDurumu durum)
        {
            lock (_kilit)
            {
                if (_calisiyor)
                {
                    _bekleyen = durum;
                    return;
                }
                _calisiyor = true;
            }

            YaziciDurumu? siradaki = durum;
            try
            {
                while (siradaki != null)
                {
                    await TekDurumIsleAsync(siradaki);
                    lock (_kilit)
                    {
                        siradaki = _bekleyen;
                        _bekleyen = null;
                    }
                }
            }
            finally
            {
                lock (_kilit)
                    _calisiyor = false;
            }
        }

        private async Task TekDurumIsleAsync(YaziciDurumu durum)
        {
            if (durum.Baglanti != BaglantiDurumu.Bagli || !durum.VeriVar)
                return;
            string gorev = durum.GorevNo;
            if (gorev.Length == 0)
                return;

            try
            {
                if (gorev != _sonGorev)
                {
                    _sonGorev = gorev;
                    KayitNotu = KayitAyrintisi = string.Empty;
                    BitisiGorulmeyenleriKapat(gorev);
                }

                if (durum.BaskiSuruyor)
                    await SurenBaskiAsync(durum);
                else if (durum.BaskiDurumu is "FINISH" or "FAILED")
                    BitenBaski(durum);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                // Veritabanı vb. beklenmeyen hata: aynı görev için tekrar tekrar denenmesin.
                _vazgecilenler.Add(gorev);
                KayitNotu = "Kayıt hatası";
                KayitAyrintisi = IcHata(ex).Message;
                Bildir("Baskı kaydında hata", $"\"{BaskiAdi(durum)}\" baskısı işlenirken hata oluştu: {IcHata(ex).Message}", uyari: true);
            }
        }

        // ===============================================================
        // Baskı sürüyor: kaydı aç ya da devam ettir
        // ===============================================================

        private async Task SurenBaskiAsync(YaziciDurumu durum)
        {
            string gorev = durum.GorevNo;
            int yuzde = Math.Clamp(durum.Yuzde ?? 0, 0, 100);
            if (gorev == _takipEdilenGorev)
            {
                _enYuksekYuzde = Math.Max(_enYuksekYuzde, yuzde);
                return;
            }
            if (_vazgecilenler.Contains(gorev))
                return;

            // Uygulama baskı sürerken yeniden açıldıysa kayıt zaten var.
            if (gorev != _kayitsizGorev)
            {
                PrintJob? kayit = _baskilar.YazicidakiBaskiyiBul(gorev);
                if (kayit != null)
                {
                    if (kayit.Status == PrintJob.Basiliyor)
                        TakibeAl(kayit, yuzde);
                    else
                        _vazgecilenler.Add(gorev);   // bu görevin kaydı zaten kapanmış; yeniden açılmaz
                    return;
                }
                _kayitsizGorev = gorev;   // kayıtları yalnızca bu sınıf açar; bir daha aramaya gerek yok
            }

            // Kayıt, baskı gerçekten başlayınca açılır: hazırlık sırasında (PREPARE) yazıcının raporunda
            // önceki baskının alanları henüz değişmemiş olabilir. İndirme bağlantısı ~1 saat geçerli.
            if (durum.BaskiDurumu is not ("RUNNING" or "PAUSE"))
                return;

            KayitNotu = "Kaydediliyor…";
            KayitAyrintisi = "Baskı dosyası indiriliyor.";
            try
            {
                (YeniBaski yeni, BaskiKayitSonucu sonuc, List<string> eslesmeyenler, List<string> sorunlar, bool yetmeyenVar) =
                    await KayitAcAsync(durum);
                _takipEdilenBaskiId = sonuc.BaskiId;
                _takipEdilenGorev = gorev;
                _enYuksekYuzde = yuzde;

                List<string> satirlar = SatirMetinleri(yeni.Filamentler);
                KayitNotu = $"{Gram(sonuc.DusulenGram)} düşüldü";
                KayitAyrintisi = string.Join(Environment.NewLine, satirlar);

                if (sorunlar.Count > 0)
                {
                    // Filament yetmeyecek ya da sınırda: Windows bildirimi olarak gösterilir, kullanıcı bilgisayarın
                    // başında olmasa da bildirim merkezinde kalır. Gramlar yine de düşülmüştür.
                    KayitNotu += yetmeyenVar ? " · filament yetmeyecek" : " · filament sınırda";
                    KayitAyrintisi = string.Join(Environment.NewLine, satirlar.Concat(sorunlar));
                    string uyari = $"{yeni.ModelAdi} başladı.{Environment.NewLine}" + string.Join(Environment.NewLine, sorunlar);
                    if (eslesmeyenler.Count > 0)
                        uyari += Environment.NewLine + "Makarası bulunamayan: " + string.Join("; ", eslesmeyenler);
                    Bildirim?.Invoke(this, new BaskiBildirimi
                    {
                        Baslik = yetmeyenVar ? "Filament yetmeyecek" : "Filament sınırda",
                        Metin = uyari,
                        Uyari = true,
                        KayitDegisti = true,
                        WindowsBildirimi = true
                    });
                    return;
                }

                string metin = $"{yeni.ModelAdi}: makaralardan {Gram(sonuc.DusulenGram)} düşüldü. " +
                               $"Baskı iptal edilir ya da yarıda kalırsa kullanılmayan kısım geri eklenir.{Environment.NewLine}" +
                               string.Join(Environment.NewLine, satirlar.Select(s => "• " + s));
                if (sonuc.AzKalanlar.Count > 0)
                    metin += Environment.NewLine + "Az kaldı: " + string.Join(", ", sonuc.AzKalanlar);
                if (sonuc.Yetmeyenler.Count > 0)
                    metin += Environment.NewLine + "Gramı yetmedi (0 g'a indi): " + string.Join(", ", sonuc.Yetmeyenler);
                if (eslesmeyenler.Count > 0)
                    metin += Environment.NewLine + "Makarası bulunamayan: " + string.Join("; ", eslesmeyenler);
                Bildir("Baskı başladı", metin, uyari: eslesmeyenler.Count > 0 || sonuc.Yetmeyenler.Count > 0, kayitDegisti: true);
            }
            catch (Exception ex) when (ex is OtomatikKayitHatasi or BaskiIndirmeHatasi or BaskiDosyasiHatasi)
            {
                _vazgecilenler.Add(gorev);
                KayitNotu = "Kaydedilemedi";
                KayitAyrintisi = ex.Message;
                Bildir("Baskı kaydedilemedi", $"\"{BaskiAdi(durum)}\": {ex.Message}", uyari: true);
            }
        }

        private void TakibeAl(PrintJob kayit, int yuzde)
        {
            _takipEdilenBaskiId = kayit.Id;
            _takipEdilenGorev = kayit.PrinterTaskId;
            _enYuksekYuzde = yuzde;
            KayitNotu = $"{Gram(kayit.ActualUsedGrams)} düşüldü";
            KayitAyrintisi = string.Empty;
        }

        private void Birak()
        {
            _takipEdilenBaskiId = null;
            _takipEdilenGorev = string.Empty;
            _enYuksekYuzde = 0;
        }

        /// <summary>
        /// Dosyayı indirir, gramları okur, makaraları bulur, makaradaki filamentin yetip yetmeyeceğine bakar
        /// ("Yetecek mi?" hesabı, güvenlik payıyla), "Basılıyor" kaydını açar ve gramları düşer.
        /// </summary>
        private async Task<(YeniBaski Yeni, BaskiKayitSonucu Sonuc, List<string> Eslesmeyenler, List<string> Sorunlar, bool YetmeyenVar)>
            KayitAcAsync(YaziciDurumu durum)
        {
            string adres = durum.DosyaBaglantisi.Trim();
            if (!adres.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                throw new OtomatikKayitHatasi(
                    "Yazıcı bu baskının dosya bağlantısını göndermedi. Yalnızca Bambu Studio ya da Bambu Handy'den bulut üzerinden " +
                    "gönderilen baskılar kendiliğinden kaydedilir; bu baskıyı \"Yetecek mi?\" penceresinden elle kaydedebilirsin.");
            if (_kullanilanBaglantilar.Contains(adres))
                throw new OtomatikKayitHatasi(
                    "Yazıcının bildirdiği dosya bağlantısı önceki baskıya ait. Bu baskıyı \"Yetecek mi?\" penceresinden elle kaydedebilirsin.");

            string hedef = BaskiArsivi.DosyaYolu(durum.BaskiAdi, durum.GorevNo);
            if (!File.Exists(hedef))
                await _indir(adres, hedef, CancellationToken.None);
            _kullanilanBaglantilar.Add(adres);

            try
            {
                BaskiDosyasi dosya = BaskiDosyasiOkuyucu.Oku(hedef);
                DosyaPlakasi plaka = PlakaSec(dosya, durum.PlakaNo);

                List<Spool> makaralar = _makaralar.AktifMakaralariGetir();
                var satirlar = new List<BaskiFilamentGirdisi>();
                var eslesmeyenler = new List<string>();
                foreach (DosyaFilamenti f in plaka.Filamentler.Where(f => f.Gram > 0).OrderBy(f => f.No))
                {
                    string yuva = f.No >= 1 && f.No <= durum.FilamentYuvalari.Count ? durum.FilamentYuvalari[f.No - 1] : string.Empty;
                    if (MakaraBul(yuva, f, makaralar) is int makaraId)
                    {
                        satirlar.Add(new BaskiFilamentGirdisi
                        {
                            MakaraId = makaraId,
                            FilamentNo = f.No,
                            Tur = f.Tur,
                            RenkKodu = f.RenkKodu,
                            TahminiGram = f.Gram,
                            KullanilanGram = f.Gram   // baskı başlarken düşülür; yarıda kalırsa kullanılmayan geri eklenir
                        });
                    }
                    else
                    {
                        eslesmeyenler.Add(FilamentTanimi(f, yuva));
                    }
                }

                if (satirlar.Count == 0)
                    throw new OtomatikKayitHatasi(
                        "Dosyadaki filamentlere uyan makara bulunamadı (" + string.Join("; ", eslesmeyenler) + "). " +
                        "Makarayı ekleyip baskıyı \"Yetecek mi?\" penceresinden elle kaydedebilirsin.");

                string ad = BaskiAdi(durum);
                if (ad.Length == 0)
                    ad = dosya.ModelAdi;
                if (ad.Length > BaskiService.ModelAdiUzunlugu)
                    ad = ad[..BaskiService.ModelAdiUzunlugu].Trim();

                // Baskı başında: makaralarda yeterince filament var mı (gramlar düşülmeden önceki kalanla)?
                double pay = _guvenlikPayi();
                List<MakaraYeterliligi> yetersizler = BaskiService
                    .Yeterlilik(satirlar.Select(s => ((int?)s.MakaraId, s.TahminiGram)),
                                makaralar.ToDictionary(m => m.Id, m => m.RemainingWeight), pay)
                    .Values
                    .Where(y => y.Durum is YeterlilikDurumu.Yetmez or YeterlilikDurumu.Sinirda)
                    .OrderBy(y => y.Durum == YeterlilikDurumu.Yetmez ? 0 : 1)
                    .ToList();
                List<string> sorunlar = yetersizler.Select(y => YeterlilikMetni(y, makaralar, pay)).ToList();
                bool yetmeyenVar = yetersizler.Any(y => y.Durum == YeterlilikDurumu.Yetmez);

                var yeni = new YeniBaski
                {
                    ModelAdi = ad,
                    DosyaAdi = Path.GetFileName(hedef),
                    DosyaYolu = hedef,
                    PlakaNo = plaka.No,
                    TahminiSaniye = plaka.TahminiSaniye,
                    Durum = PrintJob.Basiliyor,
                    Not = eslesmeyenler.Count > 0 ? "Makarası bulunamayan: " + string.Join("; ", eslesmeyenler) : string.Empty,
                    YaziciGorevNo = durum.GorevNo,
                    Filamentler = satirlar
                };
                BaskiKayitSonucu sonuc = _baskilar.BaskiKaydet(yeni);
                return (yeni, sonuc, eslesmeyenler, sorunlar, yetmeyenVar);
            }
            catch
            {
                // Kayıt açılamadıysa indirilen dosya arşivde sahipsiz kalmasın.
                BaskiArsivi.Sil(hedef);
                throw;
            }
        }

        private static DosyaPlakasi PlakaSec(BaskiDosyasi dosya, int? plakaNo)
        {
            if (plakaNo is int no && dosya.Plakalar.FirstOrDefault(p => p.No == no) is { } plaka)
                return plaka;
            if (dosya.Plakalar.Count == 1)
                return dosya.Plakalar[0];
            throw new OtomatikKayitHatasi($"Baskı dosyasında basılan plaka ({plakaNo}) bulunamadı.");
        }

        /// <summary>
        /// Filamentin harcanacağı makara: önce beslendiği AMS yuvasındaki makara (türü uyuyorsa), harici
        /// makaradan besleniyorsa harici konumdaki makaralar; bulunamazsa tür + renge en uygun makara
        /// ("Yetecek mi?" eşleştirmesi, yazıcıdaki makara öne çıkar).
        /// </summary>
        public static int? MakaraBul(string yuva, DosyaFilamenti f, IReadOnlyList<Spool> makaralar)
        {
            if (YaziciKonumu.AmsMi(yuva))
            {
                Spool? yuvadaki = makaralar.FirstOrDefault(m => m.IsActive && YaziciKonumu.Duzenle(m.Slot) == yuva);
                if (yuvadaki != null && BaskiService.TurPuani(f.Tur, yuvadaki.Material) > 0)
                    return yuvadaki.Id;
            }
            else if (yuva is YaziciKonumu.Harici or "EXT2")
            {
                IEnumerable<Spool> hariciler = makaralar.Where(m => m.IsActive && YaziciKonumu.Duzenle(m.Slot) == YaziciKonumu.Harici);
                if (BaskiService.EnUygunMakara(f.Tur, f.RenkKodu, f.Gram, hariciler) is int harici)
                    return harici;
            }
            return BaskiService.EnUygunMakara(f.Tur, f.RenkKodu, f.Gram, makaralar.Where(m => m.IsActive));
        }

        // ===============================================================
        // Baskı bitti: gramları düş
        // ===============================================================

        private void BitenBaski(YaziciDurumu durum)
        {
            string gorev = durum.GorevNo;
            string anahtar = $"{gorev}|{durum.BaskiDurumu}|{durum.HataKodu}";
            if (anahtar == _sonBitis)
                return;   // yazıcı bitişten sonra da aynı durumu bildirmeye devam eder
            _sonBitis = anahtar;

            PrintJob? kayit = _baskilar.YazicidakiBaskiyiBul(gorev);
            if (kayit == null)
            {
                // Uygulama bu baskının başladığını görmedi: kayıt açılmaz.
                if (gorev == _takipEdilenGorev)
                    Birak();
                return;
            }
            if (kayit.Status != PrintJob.Basiliyor)
            {
                // Yazıcı iptal kodunu "FAILED" durumundan biraz sonra gönderebiliyor: kod gelmeden "Başarısız"
                // kapatılan baskı aslında iptal edilmişse yalnızca durumu düzeltilir (gram hesabı ikisinde aynı).
                if (kayit.Status == PrintJob.Basarisiz && durum.BaskiDurumu == "FAILED" && IptalKodlari.Contains(durum.HataKodu))
                {
                    _baskilar.DurumuDuzelt(kayit.Id, PrintJob.IptalEdildi);
                    kayit.Status = PrintJob.IptalEdildi;
                    Bildirim?.Invoke(this, new BaskiBildirimi { KayitDegisti = true, Sessiz = true });
                }

                // Zaten kapatılmış (ör. uygulama bitişten sonra yeniden açıldı).
                KayitNotu = kayit.Status switch
                {
                    PrintJob.Bilinmiyor => "Sonucu bilinmiyor",
                    PrintJob.Tamamlandi => $"Tamamlandı · {Gram(kayit.ActualUsedGrams)}",
                    _ => $"{Gram(kayit.ActualUsedGrams)} kullanıldı"
                };
                return;
            }

            string sonuc;
            double yuzde;
            if (durum.BaskiDurumu == "FINISH")
            {
                sonuc = PrintJob.Tamamlandi;
                yuzde = 100;
            }
            else
            {
                sonuc = IptalKodlari.Contains(durum.HataKodu) ? PrintJob.IptalEdildi : PrintJob.Basarisiz;
                int rapor = Math.Clamp(durum.Yuzde ?? 0, 0, 100);
                yuzde = gorev == _takipEdilenGorev ? Math.Max(_enYuksekYuzde, rapor) : rapor;
            }

            BaskiKayitSonucu bitis = _baskilar.BaskiyiBitir(kayit.Id, sonuc, yuzde);
            Birak();
            KayitAyrintisi = string.Empty;

            if (sonuc == PrintJob.Tamamlandi)
            {
                KayitNotu = $"Tamamlandı · {Gram(bitis.DusulenGram)}";
                Bildir("Baskı bitti", $"{kayit.ModelName} tamamlandı ({Gram(bitis.DusulenGram)}).", kayitDegisti: true);
                return;
            }

            KayitNotu = $"{Gram(bitis.IadeEdilenGram)} geri eklendi";
            string metin = $"{kayit.ModelName} durdu (ilerleme %{yuzde.ToString("0", CultureInfo.CurrentCulture)}): " +
                           $"kullanılmayan {Gram(bitis.IadeEdilenGram)} makaralara geri eklendi, kullanılan {Gram(bitis.DusulenGram)}.";
            string baslik = sonuc == PrintJob.IptalEdildi ? "Baskı iptal edildi"
                          : durum.HataKodu == 0 ? "Baskı durdu"   // iptal kodu sonradan gelebilir
                          : "Baskı yarıda kaldı";
            Bildir(baslik, metin, kayitDegisti: true);
        }

        /// <summary>
        /// Yazıcı başka bir göreve geçmişken "Basılıyor" kalan otomatik kayıtların bitişi görülmemiştir
        /// (uygulama kapalıydı): sonucu bilinmiyor yapılır, başta düşülen gram olduğu gibi kalır.
        /// </summary>
        private void BitisiGorulmeyenleriKapat(string gorev)
        {
            foreach (PrintJob eski in _baskilar.AcikYaziciBaskilari().Where(b => b.PrinterTaskId != gorev))
            {
                BaskiKayitSonucu bitis = _baskilar.BaskiyiBitir(eski.Id, PrintJob.Bilinmiyor, 100);
                if (eski.Id == _takipEdilenBaskiId)
                    Birak();
                Bildir("Baskının sonucu bilinmiyor",
                    $"\"{eski.ModelName}\" baskısının nasıl bittiği görülemedi (uygulama o sırada kapalıydı); başta düşülen " +
                    $"{Gram(bitis.DusulenGram)} olduğu gibi kaldı. Baskı iptal edildiyse Baskı Geçmişi'nden silip " +
                    "\"Yetecek mi?\" penceresinden elle kaydedebilirsin.",
                    uyari: true, kayitDegisti: true);
            }
        }

        // ===============================================================
        // Yardımcı
        // ===============================================================

        private void Bildir(string baslik, string metin, bool uyari = false, bool kayitDegisti = false) =>
            Bildirim?.Invoke(this, new BaskiBildirimi { Baslik = baslik, Metin = metin, Uyari = uyari, KayitDegisti = kayitDegisti });

        private static string BaskiAdi(YaziciDurumu durum) => durum.BaskiAdi.Trim();

        private static string Gram(double gram) => gram.ToString("0.##", CultureInfo.CurrentCulture) + " g";

        /// <summary>"eSUN PLA+ (Kırmızı) · 46,01 g" — makara adlarıyla satırlar.</summary>
        private List<string> SatirMetinleri(IEnumerable<BaskiFilamentGirdisi> satirlar)
        {
            Dictionary<int, Spool> makaralar = _makaralar.AktifMakaralariGetir().ToDictionary(m => m.Id);
            return satirlar
                .Select(s => makaralar.TryGetValue(s.MakaraId, out Spool? m)
                    ? $"{m.DisplayName} ({m.ColorLabel}) · {Gram(s.TahminiGram)}"
                    : $"{s.Tur} · {Gram(s.TahminiGram)}")
                .ToList();
        }

        /// <summary>
        /// "eSUN PLA+ (Kırmızı): 271,31 g gerekiyor, makarada 120 g var." — sınırdaysa güvenlik paylı gram da yazılır.
        /// </summary>
        private static string YeterlilikMetni(MakaraYeterliligi y, IReadOnlyList<Spool> makaralar, double pay)
        {
            Spool? m = makaralar.FirstOrDefault(x => x.Id == y.MakaraId);
            string ad = m != null ? $"{m.DisplayName} ({m.ColorLabel})" : "Makara";
            string metin = $"{ad}: {Gram(y.Gereken)} gerekiyor, makarada {Gram(y.Kalan)} var";
            return y.Durum == YeterlilikDurumu.Sinirda
                ? $"{metin} (%{pay.ToString("0.#", CultureInfo.CurrentCulture)} güvenlik payıyla {Gram(y.PayliGereken)} gerekir)."
                : metin + ".";
        }

        /// <summary>"2. filament: PLA Beyaz 2,17 g (harici 2)".</summary>
        private static string FilamentTanimi(DosyaFilamenti f, string yuva)
        {
            string renk = FilamentKatalogu.RenkAdiniBul(f.RenkKodu);
            string metin = $"{f.No}. filament: {f.Tur} {(renk.Length > 0 ? renk : f.RenkKodu)} {Gram(f.Gram)}";
            string yer = yuva switch
            {
                "" => string.Empty,
                YaziciKonumu.Harici => "harici",
                "EXT2" => "harici 2",
                _ => "AMS " + yuva
            };
            return yer.Length > 0 ? $"{metin} ({yer})" : metin;
        }

        private static Exception IcHata(Exception ex)
        {
            while (ex.InnerException != null)
                ex = ex.InnerException;
            return ex;
        }
    }
}
