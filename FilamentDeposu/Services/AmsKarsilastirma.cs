using FilamentDeposu.Models;

namespace FilamentDeposu.Services
{
    /// <summary>Bir AMS yuvasında yazıcının bildirdiği filament ile uygulamadaki makaranın uyumu.</summary>
    public enum YuvaUyumu
    {
        /// <summary>Aynı tür ve renk (ya da ikisinde de yuva boş).</summary>
        Uyusuyor,
        /// <summary>İkisinde de makara var ama tür ya da renk farklı.</summary>
        Farkli,
        /// <summary>Yazıcıda filament var, uygulamada bu yuvada makara yok.</summary>
        UygulamadaYok,
        /// <summary>Uygulamada makara var, yazıcı bu yuvayı boş bildiriyor.</summary>
        YazicidaBos,
        /// <summary>Uygulamada makara var, yazıcıda böyle bir yuva (AMS ünitesi) yok.</summary>
        YazicidaYok
    }

    /// <summary>Sorunlu yuva için önerilen düzeltme.</summary>
    public enum OneriTuru
    {
        Yok,
        /// <summary>Uygun bir makarayı bu yuvaya taşı (yuvadaki makara rafa alınır).</summary>
        Tasi,
        /// <summary>Bu yuvadaki makarayı rafa al.</summary>
        RafaAl,
        /// <summary>Uygulamada uygun makara yok; bu yuva için yeni makara ekle.</summary>
        MakaraEkle
    }

    /// <summary>Bir AMS yuvasının karşılaştırma sonucu.</summary>
    public sealed class YuvaKarsilastirmasi
    {
        /// <summary>"A1"…"D4".</summary>
        public string Konum { get; init; } = string.Empty;
        /// <summary>Yazıcının bu yuva için bildirdiği; yazıcıda bu yuva yoksa null.</summary>
        public YaziciYuvasi? Yazici { get; init; }
        /// <summary>Uygulamada bu yuvadaki makara; yoksa null.</summary>
        public Spool? Makara { get; init; }
        public YuvaUyumu Uyum { get; init; }
        /// <summary>Kullanıcıya gösterilen açıklama, ör. "Renk farklı: yazıcıda Mavi, uygulamada Kırmızı".</summary>
        public string Aciklama { get; init; } = string.Empty;
        public OneriTuru Oneri { get; init; }
        /// <summary>Oneri = Tasi ise bu yuvaya taşınması önerilen makara.</summary>
        public Spool? OnerilenMakara { get; init; }
        /// <summary>Önerinin kısa metni (düğmede görünür).</summary>
        public string OneriMetni { get; init; } = string.Empty;

        public bool Sorunlu => Uyum != YuvaUyumu.Uyusuyor;

        /// <summary>Öneri tek tıkla uygulanabilir (taşı / rafa al); "makara ekle" kullanıcıdan bilgi ister.</summary>
        public bool OtomatikUygulanabilir => Oneri is OneriTuru.Tasi or OneriTuru.RafaAl;
    }

    /// <summary>
    /// "AMS'den oku": yazıcının AMS yuvalarında bildirdiği tür/renk ile uygulamadaki makara konumlarını
    /// karşılaştırır, farklar için düzeltme önerir ve önerileri uygular. Yalnızca AMS yuvaları (A1–D4)
    /// karşılaştırılır; harici makaraların bilgisi yazıcıda elle girildiği için karşılaştırılmaz.
    /// </summary>
    public static class AmsKarsilastirma
    {
        /// <summary>RGB uzaklığı bu değere kadar olan renkler aynı sayılır (ör. #161616 ile #000000: 38).</summary>
        public const double AyniRenkEsigi = 60;

        /// <summary>Önerilecek makaranın rengi yazıcıdakine en fazla bu kadar uzak olabilir.</summary>
        public const double OneriRenkEsigi = 100;

        /// <summary>Yanlış yuvada görünen makaraya, aynı uyumdaki raf makarasına göre verilen öncelik puanı.</summary>
        private const double YerDegisikligiOnceligi = 5;

        /// <summary>Yazıcıdaki filament ile makara aynı tür ve (renk biliniyorsa) yakın renkte mi.</summary>
        public static bool UyumluMu(YaziciYuvasi yuva, Spool makara) =>
            BaskiService.TurPuani(yuva.Tur, makara.Material) > 0
            && (yuva.RenkKodu.Length == 0 || BaskiService.RenkUzakligi(yuva.RenkKodu, makara.ColorHex) <= AyniRenkEsigi);

        /// <summary>
        /// Yazıcının yuvalarını uygulamadaki makaralarla karşılaştırır. Sonuç AMS sırasıyla (A1, A2…) döner;
        /// yazıcının bildirdiği her AMS yuvası ve uygulamada makarası olan her AMS yuvası listede yer alır.
        /// </summary>
        public static List<YuvaKarsilastirmasi> Karsilastir(IReadOnlyList<YaziciYuvasi> yuvalar, IReadOnlyList<Spool> makaralar)
        {
            Dictionary<string, YaziciYuvasi> yazicidakiler = yuvalar
                .Where(y => !y.Harici && YaziciKonumu.AmsMi(y.Konum))
                .GroupBy(y => y.Konum)
                .ToDictionary(g => g.Key, g => g.First());
            Dictionary<string, Spool> uygulamadakiler = makaralar
                .Where(m => m.IsActive && YaziciKonumu.AmsMi(m.Slot))
                .GroupBy(m => YaziciKonumu.Duzenle(m.Slot))
                .ToDictionary(g => g.Key, g => g.First());

            // 1) Her yuvanın uyumu
            var uyumlar = new List<(string Konum, YaziciYuvasi? Yazici, Spool? Makara, YuvaUyumu Uyum)>();
            foreach (string konum in YaziciKonumu.AmsYuvalari)
            {
                yazicidakiler.TryGetValue(konum, out YaziciYuvasi? yuva);
                uygulamadakiler.TryGetValue(konum, out Spool? makara);
                if (yuva == null && makara == null)
                    continue;

                YuvaUyumu uyum = (yuva, makara) switch
                {
                    (null, _) => YuvaUyumu.YazicidaYok,
                    ({ Bos: true }, null) => YuvaUyumu.Uyusuyor,
                    ({ Bos: true }, _) => YuvaUyumu.YazicidaBos,
                    (_, null) => YuvaUyumu.UygulamadaYok,
                    _ => UyumluMu(yuva!, makara!) ? YuvaUyumu.Uyusuyor : YuvaUyumu.Farkli
                };
                uyumlar.Add((konum, yuva, makara, uyum));
            }

            // 2) Öneriler: filamenti uygulamadakine uymayan yuvalara en uygun makarayı ata.
            //    Adaylar: raftaki / harici makaralar ve uygulamada yanlış yuvada görünen makaralar
            //    (fiziksel olarak başka yuvaya takılmış olabilirler). Her makara en fazla bir yuvaya önerilir.
            HashSet<int> yanlisYuvadakiler = uyumlar
                .Where(u => u.Makara != null && u.Uyum is YuvaUyumu.Farkli or YuvaUyumu.YazicidaBos or YuvaUyumu.YazicidaYok)
                .Select(u => u.Makara!.Id)
                .ToHashSet();
            List<Spool> adaylar = makaralar
                .Where(m => m.IsActive && m.RemainingWeight > 0 && (!YaziciKonumu.AmsMi(m.Slot) || yanlisYuvadakiler.Contains(m.Id)))
                .ToList();

            var eslesmeler = new List<(string Konum, Spool Aday, double Puan)>();
            foreach (var u in uyumlar.Where(u => u.Uyum is YuvaUyumu.UygulamadaYok or YuvaUyumu.Farkli))
            {
                foreach (Spool aday in adaylar)
                {
                    if (aday.Id == u.Makara?.Id || OneriPuani(u.Yazici!, aday) is not double puan)
                        continue;
                    // Uygulamada yanlış yuvada görünen makara büyük olasılıkla fiziksel olarak buraya taşındı:
                    // aynı uyumdaki raf makarasından önce gelsin.
                    if (yanlisYuvadakiler.Contains(aday.Id))
                        puan += YerDegisikligiOnceligi;
                    eslesmeler.Add((u.Konum, aday, puan));
                }
            }

            var atamalar = new Dictionary<string, Spool>();
            var kullanilanlar = new HashSet<int>();
            foreach (var e in eslesmeler.OrderByDescending(e => e.Puan).ThenBy(e => e.Aday.Id))
            {
                if (atamalar.ContainsKey(e.Konum) || kullanilanlar.Contains(e.Aday.Id))
                    continue;
                atamalar[e.Konum] = e.Aday;
                kullanilanlar.Add(e.Aday.Id);
            }

            // 3) Sonuç
            return uyumlar.Select(u => Sonuc(u.Konum, u.Yazici, u.Makara, u.Uyum, atamalar, kullanilanlar)).ToList();
        }

        /// <summary>Makara bu yuvaya ne kadar uygun: tür uymuyorsa ya da renk çok uzaksa null.</summary>
        private static double? OneriPuani(YaziciYuvasi yuva, Spool makara)
        {
            int tur = BaskiService.TurPuani(yuva.Tur, makara.Material);
            if (tur == 0)
                return null;
            if (yuva.RenkKodu.Length == 0)
                return tur;
            double uzaklik = BaskiService.RenkUzakligi(yuva.RenkKodu, makara.ColorHex);
            if (uzaklik > OneriRenkEsigi)
                return null;
            return tur + (OneriRenkEsigi - uzaklik);
        }

        private static YuvaKarsilastirmasi Sonuc(string konum, YaziciYuvasi? yuva, Spool? makara, YuvaUyumu uyum,
                                                 Dictionary<string, Spool> atamalar, HashSet<int> tasinacaklar)
        {
            OneriTuru oneri = OneriTuru.Yok;
            Spool? onerilen = null;
            string oneriMetni = string.Empty;

            if (uyum is YuvaUyumu.UygulamadaYok or YuvaUyumu.Farkli)
            {
                if (atamalar.TryGetValue(konum, out Spool? aday))
                {
                    oneri = OneriTuru.Tasi;
                    onerilen = aday;
                    oneriMetni = $"{MakaraAdi(aday)} makarasını {konum} yuvasına koy";
                }
                else if (uyum == YuvaUyumu.Farkli && BaskiService.TurPuani(yuva!.Tur, makara!.Material) > 0)
                {
                    // Yalnızca renk farklı: RFID'siz makarada AMS rengi yazıcıda elle seçilir, makara büyük
                    // olasılıkla doğrudur. Uygulamada bir şey değiştirilmez, kullanıcı yazıcıyı düzeltir.
                    oneriMetni = $"Makara gerçekten buradaysa yazıcıda {konum} yuvasının rengini düzelt";
                }
                else
                {
                    oneri = OneriTuru.MakaraEkle;
                    oneriMetni = $"Uygun makara yok; {konum} yuvası için makara ekle";
                }
            }
            else if ((uyum is YuvaUyumu.YazicidaBos or YuvaUyumu.YazicidaYok) && makara != null)
            {
                if (tasinacaklar.Contains(makara.Id))
                {
                    string hedef = atamalar.First(a => a.Value.Id == makara.Id).Key;
                    oneriMetni = $"Bu makara {hedef} yuvasına taşınacak";
                }
                else
                {
                    oneri = OneriTuru.RafaAl;
                    oneriMetni = $"{MakaraAdi(makara)} makarasını rafa al";
                }
            }

            return new YuvaKarsilastirmasi
            {
                Konum = konum,
                Yazici = yuva,
                Makara = makara,
                Uyum = uyum,
                Aciklama = Aciklama(konum, yuva, makara, uyum),
                Oneri = oneri,
                OnerilenMakara = onerilen,
                OneriMetni = oneriMetni
            };
        }

        private static string Aciklama(string konum, YaziciYuvasi? yuva, Spool? makara, YuvaUyumu uyum)
        {
            switch (uyum)
            {
                case YuvaUyumu.Uyusuyor:
                    return makara == null ? "Yuva boş" : "Uyuşuyor";
                case YuvaUyumu.UygulamadaYok:
                    return $"Yazıcıda {FilamentAdi(yuva!)} var, uygulamada bu yuvada makara yok";
                case YuvaUyumu.YazicidaBos:
                    return $"Yazıcı bu yuvayı boş bildiriyor; uygulamada {MakaraAdi(makara!)} burada";
                case YuvaUyumu.YazicidaYok:
                    return $"Yazıcıda AMS {konum[0]} ünitesi yok; uygulamada {MakaraAdi(makara!)} burada";
                default:
                    var farklar = new List<string>();
                    if (BaskiService.TurPuani(yuva!.Tur, makara!.Material) == 0)
                        farklar.Add($"tür farklı (yazıcıda {yuva.Tur}, uygulamada {makara.Material})");
                    if (yuva.RenkKodu.Length > 0 && BaskiService.RenkUzakligi(yuva.RenkKodu, makara.ColorHex) > AyniRenkEsigi)
                        farklar.Add($"renk farklı (yazıcıda {RenkAdi(yuva.RenkKodu)}, uygulamada {makara.ColorLabel})");
                    string metin = string.Join(", ", farklar);
                    return char.ToUpper(metin[0], System.Globalization.CultureInfo.GetCultureInfo("tr-TR")) + metin[1..];
            }
        }

        /// <summary>"Generic PLA (Mavi)".</summary>
        public static string MakaraAdi(Spool makara) => $"{makara.DisplayName} ({makara.ColorLabel})";

        /// <summary>"PLA (Mavi)" ya da "PLA (#2850E0)".</summary>
        public static string FilamentAdi(YaziciYuvasi yuva) =>
            yuva.RenkKodu.Length > 0 ? $"{yuva.Tur} ({RenkAdi(yuva.RenkKodu)})" : yuva.Tur;

        /// <summary>
        /// Yazıcının yuvasındaki filamente göre yeni makara için başlangıç değerleri ("makara ekle").
        /// RFID'li Bambu makarasında tam malzeme adı gelir (ör. "PLA Basic"); diğerlerinde yalnızca tür bilinir.
        /// </summary>
        public static Spool YeniMakaraSablonu(YaziciYuvasi yuva)
        {
            bool bambu = yuva.AltTur.Length > 0;
            string renk = yuva.RenkKodu.Length > 0 ? yuva.RenkKodu : "#FFFFFF";
            return new Spool
            {
                Brand = bambu ? "Bambu Lab" : "Generic",
                Material = bambu ? yuva.AltTur : yuva.Tur,
                ColorHex = renk,
                Color = FilamentKatalogu.RenkAdiniBul(renk),
                InitialWeight = 1000,
                RemainingWeight = 1000
            };
        }

        private static string RenkAdi(string renkKodu)
        {
            string ad = FilamentKatalogu.RenkAdiniBul(renkKodu);
            return ad.Length > 0 ? ad : renkKodu;
        }

        /// <summary>
        /// Tek tıkla uygulanabilen öneriyi uygular (makarayı taşır ya da rafa alır).
        /// Yapılanı anlatan metni döner; uygulanamazsa null.
        /// </summary>
        public static string? Uygula(SpoolService servis, YuvaKarsilastirmasi k)
        {
            switch (k.Oneri)
            {
                case OneriTuru.Tasi when k.OnerilenMakara != null:
                    servis.KonumDegistir(k.OnerilenMakara.Id, k.Konum);
                    return $"{MakaraAdi(k.OnerilenMakara)} → {k.Konum}";
                case OneriTuru.RafaAl when k.Makara != null:
                    servis.KonumDegistir(k.Makara.Id, YaziciKonumu.Raf);
                    return $"{MakaraAdi(k.Makara)} → raf";
                default:
                    return null;
            }
        }

        /// <summary>Tüm tek tıklık önerileri uygular: önce taşımalar, sonra rafa almalar. Yapılanları döner.</summary>
        public static List<string> TumunuUygula(SpoolService servis, IEnumerable<YuvaKarsilastirmasi> karsilastirmalar)
        {
            var yapilanlar = new List<string>();
            foreach (YuvaKarsilastirmasi k in karsilastirmalar.Where(k => k.Oneri == OneriTuru.Tasi)
                                                             .Concat(karsilastirmalar.Where(k => k.Oneri == OneriTuru.RafaAl)))
            {
                if (Uygula(servis, k) is string yapilan)
                    yapilanlar.Add(yapilan);
            }
            return yapilanlar;
        }
    }
}
