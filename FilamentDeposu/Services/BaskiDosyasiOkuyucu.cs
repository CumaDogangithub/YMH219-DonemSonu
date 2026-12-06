using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;

namespace FilamentDeposu.Services
{
    /// <summary>Dosyadaki bir filament: Bambu Studio'nun dilimleme sonucu.</summary>
    public class DosyaFilamenti
    {
        public int No { get; set; }                         // 1'den başlar (Bambu Studio'daki filament sırası)
        public string Tur { get; set; } = string.Empty;     // PLA, PETG…
        public string RenkKodu { get; set; } = "#FFFFFF";   // #RRGGBB
        public double Gram { get; set; }
        public double Metre { get; set; }
    }

    /// <summary>Dosyadaki bir plaka.</summary>
    public class DosyaPlakasi
    {
        public int No { get; set; }
        public int TahminiSaniye { get; set; }
        public double ToplamGram { get; set; }
        public List<DosyaFilamenti> Filamentler { get; set; } = new();

        public override string ToString() => $"Plaka {No}";
    }

    /// <summary>Okunan baskı dosyası.</summary>
    public class BaskiDosyasi
    {
        public string Yol { get; set; } = string.Empty;          // dosyanın tam yolu
        public string DosyaAdi { get; set; } = string.Empty;
        public string ModelAdi { get; set; } = string.Empty;
        public List<DosyaPlakasi> Plakalar { get; set; } = new();
    }

    /// <summary>Dosya okunamadığında kullanıcıya gösterilecek açıklamayla fırlatılır.</summary>
    public class BaskiDosyasiHatasi : Exception
    {
        public BaskiDosyasiHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
    }

    /// <summary>
    /// Bambu Studio'nun dilimlenmiş dosyasını (.gcode.3mf) okur.
    /// Dosya bir ZIP arşividir; filament gramları Metadata/slice_info.config içindedir:
    /// &lt;plate&gt; → &lt;metadata key="index|prediction|weight"&gt; ve &lt;filament id type color used_m used_g&gt;.
    /// </summary>
    public static class BaskiDosyasiOkuyucu
    {
        public const string DilimBilgisiYolu = "Metadata/slice_info.config";

        private const string DilimlenmemisMesaji =
            "Bu dosyada dilimleme bilgisi yok.\n\n" +
            "Bambu Studio'da modeli dilimle, sonra Dosya → Dışa Aktar → " +
            "\"Baskı tablasının dilimlenmiş dosyasını dışa aktar\" (Ctrl+G) ile .gcode.3mf olarak kaydet ve o dosyayı seç.\n\n" +
            "İngilizce arayüzde: File → Export → \"Export plate sliced file\".";

        public static BaskiDosyasi Oku(string yol)
        {
            try
            {
                using ZipArchive arsiv = ZipFile.OpenRead(yol);
                ZipArchiveEntry? giris = arsiv.Entries.FirstOrDefault(
                    g => string.Equals(g.FullName.Replace('\\', '/'), DilimBilgisiYolu, StringComparison.OrdinalIgnoreCase));
                if (giris == null)
                    throw new BaskiDosyasiHatasi(DilimlenmemisMesaji);

                using Stream akis = giris.Open();
                BaskiDosyasi dosya = Coz(XDocument.Load(akis));
                dosya.Yol = Path.GetFullPath(yol);
                dosya.DosyaAdi = Path.GetFileName(yol);
                dosya.ModelAdi = ModelAdi(yol);
                return dosya;
            }
            catch (BaskiDosyasiHatasi)
            {
                throw;
            }
            catch (InvalidDataException ex)
            {
                throw new BaskiDosyasiHatasi("Dosya bir 3MF (ZIP) arşivi değil ya da bozuk.", ex);
            }
            catch (System.Xml.XmlException ex)
            {
                throw new BaskiDosyasiHatasi("Dosyadaki dilimleme bilgisi okunamadı (bozuk XML).", ex);
            }
            catch (IOException ex)
            {
                throw new BaskiDosyasiHatasi("Dosya açılamadı: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new BaskiDosyasiHatasi("Dosyayı okuma izni yok.", ex);
            }
        }

        /// <summary>slice_info.config içeriğini çözer (testlerde doğrudan XML ile çağrılır).</summary>
        public static BaskiDosyasi Coz(XDocument xml)
        {
            var dosya = new BaskiDosyasi();
            foreach (XElement plaka in xml.Root?.Elements("plate") ?? Enumerable.Empty<XElement>())
            {
                var p = new DosyaPlakasi
                {
                    No = (int)Sayi(Ust(plaka, "index")),
                    TahminiSaniye = (int)Math.Round(Sayi(Ust(plaka, "prediction"))),
                    ToplamGram = Sayi(Ust(plaka, "weight"))
                };

                foreach (XElement f in plaka.Elements("filament"))
                {
                    p.Filamentler.Add(new DosyaFilamenti
                    {
                        No = (int)Sayi((string?)f.Attribute("id")),
                        Tur = ((string?)f.Attribute("type") ?? string.Empty).Trim(),
                        RenkKodu = RenkKodu((string?)f.Attribute("color")),
                        Gram = Math.Round(Sayi((string?)f.Attribute("used_g")), 2),
                        Metre = Math.Round(Sayi((string?)f.Attribute("used_m")), 2)
                    });
                }

                // Dilimlenmemiş plakalarda filament satırı yoktur; onları atla.
                if (p.Filamentler.Count == 0)
                    continue;
                if (p.ToplamGram <= 0)
                    p.ToplamGram = Math.Round(p.Filamentler.Sum(f => f.Gram), 2);
                if (p.No <= 0)
                    p.No = dosya.Plakalar.Count + 1;
                dosya.Plakalar.Add(p);
            }

            if (dosya.Plakalar.Count == 0)
                throw new BaskiDosyasiHatasi(DilimlenmemisMesaji);
            return dosya;
        }

        /// <summary>"benchy.gcode.3mf" → "benchy".</summary>
        public static string ModelAdi(string yol)
        {
            string ad = yol[(yol.LastIndexOfAny(new[] { '/', '\\' }) + 1)..];
            foreach (string uzanti in new[] { ".gcode.3mf", ".3mf" })
            {
                if (ad.EndsWith(uzanti, StringComparison.OrdinalIgnoreCase))
                    return ad[..^uzanti.Length];
            }
            return Path.GetFileNameWithoutExtension(ad);
        }

        private static string? Ust(XElement plaka, string anahtar) =>
            plaka.Elements("metadata")
                .FirstOrDefault(m => (string?)m.Attribute("key") == anahtar)?
                .Attribute("value")?.Value;

        private static double Sayi(string? yazi) =>
            double.TryParse(yazi, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) && double.IsFinite(d) ? Math.Max(0, d) : 0;

        /// <summary>"#ff0000", "#FF0000FF" (alfa ile) ya da "FF0000" → "#FF0000".</summary>
        private static string RenkKodu(string? yazi)
        {
            string kod = (yazi ?? string.Empty).Trim().TrimStart('#');
            if (kod.Length == 8)
                kod = kod[..6];
            return kod.Length == 6 && int.TryParse(kod, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out _)
                ? "#" + kod.ToUpperInvariant()
                : "#FFFFFF";
        }
    }
}
