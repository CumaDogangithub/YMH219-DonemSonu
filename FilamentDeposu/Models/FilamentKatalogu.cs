namespace FilamentDeposu.Models
{
    /// <summary>
    /// "+ Filament Ekle" penceresindeki hazır marka / malzeme / renk listeleri.
    /// Listede olmayan bir marka veya malzeme kutuya elle yazılabilir;
    /// yeni bir markayı kalıcı olarak listeye eklemek için buraya bir satır eklemen yeterli.
    /// </summary>
    public static class FilamentKatalogu
    {
        private static readonly Dictionary<string, string[]> _markaMalzemeleri = new()
        {
            ["Generic"] = new[] { "PLA", "PLA High Speed", "PLA Matte", "PLA Silk", "PLA-CF", "PETG", "PETG-CF", "ABS", "ASA", "TPU", "PA", "PC", "PVA" },
            ["Bambu Lab"] = new[] { "PLA Basic", "PLA Matte", "PLA Silk+", "PLA Tough+", "PLA-CF", "PETG HF", "PETG Translucent", "PETG-CF", "ABS", "ASA", "TPU 95A HF", "PA6-CF", "PC" },
            ["eSUN"] = new[] { "PLA+", "PLA Matte", "PLA Silk", "ePLA-HS", "PETG", "ABS+", "ASA", "TPU-95A" },
            ["Polymaker"] = new[] { "PolyTerra PLA", "PolyLite PLA", "PolyLite PLA Pro", "PolyLite PETG", "PolyLite ABS", "PolyLite ASA" },
            ["Sunlu"] = new[] { "PLA", "PLA+", "PLA Matte", "Silk PLA", "High Speed PLA", "PETG", "ABS", "TPU" },
            ["Elegoo"] = new[] { "PLA", "PLA+", "Rapid PLA+", "PLA Matte", "PETG", "Rapid PETG", "ABS" },
            ["Porima"] = new[] { "PLA", "PLA Pro", "PETG", "ABS", "TPU" },
            ["Microzey"] = new[] { "PLA Pro", "PLA Matte", "PLA Silk", "PETG", "ABS" },
        };

        /// <summary>Renk seçicide hazır gelen renkler (ad, kod).</summary>
        public static readonly IReadOnlyList<(string Ad, string Kod)> Renkler = new List<(string, string)>
        {
            ("Beyaz", "#FFFFFF"),
            ("Siyah", "#000000"),
            ("Gri", "#8E9089"),
            ("Açık Gri", "#C1C1C1"),
            ("Kırmızı", "#F72323"),
            ("Turuncu", "#FF6A13"),
            ("Sarı", "#F4EE2A"),
            ("Yeşil", "#00AE42"),
            ("Açık Mavi", "#46A8F9"),
            ("Mavi", "#2850E0"),
            ("Lacivert", "#0A2989"),
            ("Mor", "#8E44AD"),
            ("Pembe", "#F55A74"),
            ("Kahverengi", "#7D6556"),
        };

        public static IEnumerable<string> Markalar => _markaMalzemeleri.Keys;

        /// <summary>Markanın malzemeleri; katalogda olmayan markada tüm malzemeler önerilir.</summary>
        public static IEnumerable<string> Malzemeler(string? marka)
        {
            if (marka != null)
            {
                var eslesen = _markaMalzemeleri.FirstOrDefault(
                    m => string.Equals(m.Key, marka.Trim(), StringComparison.OrdinalIgnoreCase));
                if (eslesen.Value != null)
                    return eslesen.Value;
            }
            return _markaMalzemeleri.Values.SelectMany(m => m).Distinct().OrderBy(m => m);
        }

        public static string? RenkKodunuBul(string? renkAdi)
        {
            if (string.IsNullOrWhiteSpace(renkAdi)) return null;
            foreach (var renk in Renkler)
                if (string.Equals(renk.Ad, renkAdi.Trim(), StringComparison.CurrentCultureIgnoreCase))
                    return renk.Kod;
            return null;
        }

        public static string RenkAdiniBul(string? renkKodu)
        {
            foreach (var renk in Renkler)
                if (string.Equals(renk.Kod, renkKodu, StringComparison.OrdinalIgnoreCase))
                    return renk.Ad;
            return string.Empty;
        }
    }
}
