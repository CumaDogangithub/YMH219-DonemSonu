namespace FilamentDeposu.Models
{
    /// <summary>
    /// Makaranın nerede durduğu (Spool.Slot sütununun değerleri):
    ///   ""    → Rafta (yazıcıda değil)
    ///   "EXT" → Harici makara tutucusu
    ///   "A1"…"D4" → AMS yuvası (A–D: AMS ünitesi, 1–4: yuva)
    /// </summary>
    public static class YaziciKonumu
    {
        public const string Raf = "";
        public const string Harici = "EXT";

        /// <summary>AMS üniteleri (en fazla 4) ve her ünitedeki yuva sayısı.</summary>
        public static readonly char[] AmsUniteleri = { 'A', 'B', 'C', 'D' };
        public const int UniteBasinaYuva = 4;

        /// <summary>A1, A2, … D4 — sırayla tüm AMS yuvaları.</summary>
        public static IEnumerable<string> AmsYuvalari =>
            AmsUniteleri.SelectMany(u => Enumerable.Range(1, UniteBasinaYuva).Select(y => $"{u}{y}"));

        /// <summary>Boşlukları atar ve büyük harfe çevirir ("a2 " → "A2").</summary>
        public static string Duzenle(string? konum) => (konum ?? string.Empty).Trim().ToUpperInvariant();

        public static bool AmsMi(string? konum) => AmsYuvalari.Contains(Duzenle(konum));

        public static bool GecerliMi(string? konum)
        {
            string k = Duzenle(konum);
            return k == Raf || k == Harici || AmsMi(k);
        }

        /// <summary>Listede ve kartlarda görünen kısa ad: "Rafta", "Harici", "AMS A2".</summary>
        public static string KisaAd(string? konum)
        {
            string k = Duzenle(konum);
            if (k == Harici) return "Harici";
            if (AmsMi(k)) return "AMS " + k;
            return "Rafta";
        }

        /// <summary>Uzun ad: "Rafta", "Harici makara", "AMS A · yuva 2".</summary>
        public static string UzunAd(string? konum)
        {
            string k = Duzenle(konum);
            if (k == Harici) return "Harici makara";
            if (AmsMi(k)) return $"AMS {k[0]} · yuva {k[1]}";
            return "Rafta";
        }
    }
}
