using FilamentDeposu.Models;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Yazıcıya takılı olup uygulamada karşılığı olmayan filamenti makaralara kendiliğinden ekler.
    /// Yalnızca şu durumda ekler: AMS yuvasında (A1–D4) filament var, uygulamada o yuvada makara yok ve rafta ya da
    /// başka bir yuvada ona uyan makara da yok ("AMS'den oku"nun "makara ekle" dediği durum). Var olan makaralara
    /// dokunmaz; yeri değişmiş ya da türü farklı görünen makaralar "AMS'den oku" penceresinde kullanıcıya sorulur.
    /// </summary>
    public sealed class OtomatikMakaraEkleme
    {
        public const string EklemeNotu = "Yazıcıdan eklendi";

        private readonly SpoolService _makaralar;
        private readonly Func<DateTime> _saat;

        // Yuva → görülen filament ve ilk görülme zamanı. Bilgi Bekleme süresince aynı kalınca makara eklenir.
        private readonly Dictionary<string, (string Imza, DateTime Ilk)> _bekleyenler = new();

        // Bu oturumda eklenen yuva + filamentler: kullanıcı eklenen makarayı silerse yeniden eklenmez.
        private readonly HashSet<string> _eklenenler = new();

        /// <param name="saat">Testler sabit bir saat verir.</param>
        public OtomatikMakaraEkleme(SpoolService makaralar, Func<DateTime>? saat = null)
        {
            _makaralar = makaralar;
            _saat = saat ?? (() => DateTime.Now);
        }

        /// <summary>
        /// Yuvadaki bilgi bu süre boyunca değişmezse makara eklenir (filament takılırken ya da ayarı yazıcıda
        /// değiştirilirken gelen ara bilgilerle yanlış makara eklenmesin).
        /// </summary>
        public TimeSpan Bekleme { get; init; } = TimeSpan.FromSeconds(10);

        /// <summary>Süresi dolmamış aday var; çağıran biraz sonra <see cref="Isle"/>'yi yeniden çağırmalı.</summary>
        public bool BekleyenVar => _bekleyenler.Count > 0;

        /// <summary>Yazıcıda olup uygulamada karşılığı (o yuvada makara ya da uygun aday) olmayan yuvalar.</summary>
        public static List<YaziciYuvasi> Eksikler(IReadOnlyList<YaziciYuvasi> yuvalar, IReadOnlyList<Spool> makaralar) =>
            AmsKarsilastirma.Karsilastir(yuvalar, makaralar)
                .Where(k => k.Uyum == YuvaUyumu.UygulamadaYok && k.Oneri == OneriTuru.MakaraEkle)
                .Select(k => k.Yazici)
                .OfType<YaziciYuvasi>()
                .Where(y => !y.Bos && y.Tur.Length > 0 && SpoolService.RenkKoduGecerliMi(y.RenkKodu))
                .ToList();

        /// <summary>Yuvadaki filament için eklenecek makara: tür ve renk yazıcıdan, ağırlık 1000 g varsayılır.</summary>
        public static Spool Sablon(YaziciYuvasi yuva)
        {
            Spool makara = AmsKarsilastirma.YeniMakaraSablonu(yuva);
            makara.Slot = yuva.Konum;
            makara.Note = EklemeNotu;
            if (makara.Color.Length == 0)
                makara.Color = YakinRenkAdi(makara.ColorHex);
            // RFID'li Bambu makarasında AMS kalan yüzdeyi bildirir.
            if (yuva.AltTur.Length > 0 && yuva.KalanYuzde is int yuzde)
                makara.RemainingWeight = Math.Round(makara.InitialWeight * yuzde / 100.0, 1);
            return makara;
        }

        /// <summary>Hazır renklerden koda yeterince yakın olanın adı; yoksa boş.</summary>
        private static string YakinRenkAdi(string renkKodu)
        {
            var enYakin = FilamentKatalogu.Renkler
                .Select(r => (r.Ad, Uzaklik: BaskiService.RenkUzakligi(renkKodu, r.Kod)))
                .OrderBy(r => r.Uzaklik)
                .First();
            return enYakin.Uzaklik <= AmsKarsilastirma.AyniRenkEsigi ? enYakin.Ad : string.Empty;
        }

        /// <summary>
        /// Yazıcının son durumunu işler ve eklenen makaraları döner (çoğu çağrıda liste boştur).
        /// Yazıcıdan her rapor geldiğinde ve bekleyen aday varken aralıklarla çağrılır.
        /// </summary>
        public List<Spool> Isle(YaziciDurumu durum, IReadOnlyList<Spool> makaralar)
        {
            var eklenenler = new List<Spool>();
            if (durum.Baglanti != BaglantiDurumu.Bagli || !durum.VeriVar)
            {
                _bekleyenler.Clear();
                return eklenenler;
            }

            DateTime simdi = _saat();
            var gorulenler = new HashSet<string>();
            foreach (YaziciYuvasi yuva in Eksikler(durum.Yuvalar, makaralar))
            {
                string imza = $"{yuva.Tur}|{yuva.AltTur}|{yuva.RenkKodu}".ToUpperInvariant();
                gorulenler.Add(yuva.Konum);
                if (_eklenenler.Contains($"{yuva.Konum}|{imza}"))
                    continue;
                if (!_bekleyenler.TryGetValue(yuva.Konum, out var bekleyen) || bekleyen.Imza != imza)
                {
                    _bekleyenler[yuva.Konum] = (imza, simdi);
                    continue;
                }
                if (simdi - bekleyen.Ilk < Bekleme)
                    continue;

                _bekleyenler.Remove(yuva.Konum);
                _eklenenler.Add($"{yuva.Konum}|{imza}");
                eklenenler.AddRange(_makaralar.Ekle(Sablon(yuva)));
            }

            // Artık eksik olmayan (filament çıkarıldı, makara elle eklendi) yuvalar beklemeden düşer.
            foreach (string konum in _bekleyenler.Keys.Where(k => !gorulenler.Contains(k)).ToList())
                _bekleyenler.Remove(konum);
            return eklenenler;
        }

        /// <summary>Veritabanı değişti (yedek geri yüklendi): hatırlananlar unutulur.</summary>
        public void Sifirla()
        {
            _bekleyenler.Clear();
            _eklenenler.Clear();
        }
    }
}
