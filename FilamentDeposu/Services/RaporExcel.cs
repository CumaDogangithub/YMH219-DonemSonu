using System.IO;
using DevExpress.Export.Xl;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Raporu Excel dosyasına yazar (DevExpress Excel Export kütüphanesi). Sayfalar: Özet, Aylık, Malzemeler,
    /// Renkler ve Sonuçlar. Gramlar ve oranlar sayı olarak yazılır; Excel'de toplanıp grafiğe dökülebilir.
    /// </summary>
    public static class RaporExcel
    {
        public const string BosDonem = "Bu dönemde baskı yok.";

        private const string GramBicimi = "#,##0.0";
        private const string OranBicimi = "0.0%";
        private const string AyBicimi = "[$-41F]mmmm yyyy";   // Türkçe ay adı: "Aralık 2026"
        private const string TarihBicimi = "dd.mm.yyyy hh:mm";

        // Uygulamanın renkleri (Tema)
        private static readonly XlColor KoyuYazi = XlColor.FromArgb(31, 41, 55);
        private static readonly XlColor GriYazi = XlColor.FromArgb(107, 114, 128);
        private static readonly XlColor BaslikZemini = XlColor.FromArgb(255, 237, 213);   // açık turuncu
        private static readonly XlColor BaslikCizgisi = XlColor.FromArgb(249, 115, 22);   // turuncu
        private static readonly XlColor ToplamCizgisi = XlColor.FromArgb(156, 163, 175);

        /// <summary>Raporu dosyaya yazar. Dosya önce bellekte hazırlanır, sonra tek seferde kaydedilir.</summary>
        /// <param name="olusturulma">Testler sabit bir tarih verir.</param>
        public static void Kaydet(BaskiRaporu rapor, string dosyaYolu, DateTime? olusturulma = null)
        {
            using var bellek = new MemoryStream();
            IXlExporter aktarici = XlExport.CreateExporter(XlDocumentFormat.Xlsx);
            using (IXlDocument belge = aktarici.CreateDocument(bellek))
            {
                DateTime tarih = olusturulma ?? DateTime.Now;
                belge.Properties.Title = "Baskı raporu";
                belge.Properties.Author = "Filament Deposu";
                belge.Properties.Created = tarih;

                OzetSayfasi(belge, rapor, tarih);
                AylikSayfasi(belge, rapor);
                DagilimSayfasi(belge, "Malzemeler", "Malzeme", rapor.Malzemeler, renkKoduVar: false);
                DagilimSayfasi(belge, "Renkler", "Renk", rapor.Renkler, renkKoduVar: true);
                SonucSayfasi(belge, rapor);
            }
            File.WriteAllBytes(dosyaYolu, bellek.ToArray());
        }

        private static void OzetSayfasi(IXlDocument belge, BaskiRaporu rapor, DateTime olusturulma)
        {
            using IXlSheet sayfa = belge.CreateSheet();
            sayfa.Name = "Özet";
            Sutunlar(sayfa, 34, 34);

            using (IXlRow satir = sayfa.CreateRow())
            {
                satir.HeightInPixels = 30;
                Hucre(satir, "Filament Deposu – Baskı Raporu", Bicim(yazi: Yazi(kalin: true, boyut: 14)));
            }
            Satir(sayfa, ("Dönem", Bicim(yazi: Yazi(renk: GriYazi))), (rapor.DonemMetni, null));
            Satir(sayfa, ("Oluşturulma", Bicim(yazi: Yazi(renk: GriYazi))), (olusturulma, Bicim(TarihBicimi, sola: true)));

            sayfa.SkipRows(1);
            TabloBasligi(sayfa, "Baskılar", "");
            Bilgi(sayfa, "Toplam baskı", rapor.BaskiSayisi);
            Bilgi(sayfa, "Tamamlanan", rapor.TamamlananSayisi);
            Bilgi(sayfa, "Başarısız", rapor.BasarisizSayisi);
            Bilgi(sayfa, "İptal edilen", rapor.IptalSayisi);
            Bilgi(sayfa, "Süren (henüz bitmemiş)", rapor.SurenSayisi);

            sayfa.SkipRows(1);
            TabloBasligi(sayfa, "Filament", "");
            Bilgi(sayfa, "Harcanan filament (g)", rapor.ToplamGram, GramBicimi);
            Bilgi(sayfa, "Boşa giden filament (g)", rapor.BosaGidenGram, GramBicimi);

            sayfa.SkipRows(1);
            TabloBasligi(sayfa, "Oranlar", "");
            Oran(sayfa, "Başarısız baskı oranı", rapor.BasarisizOrani);
            Oran(sayfa, "İptal oranı", rapor.IptalOrani);

            sayfa.SkipRows(1);
            XlCellFormatting not = Bicim(yazi: Yazi(renk: GriYazi, italik: true));
            Satir(sayfa, ("Harcanan gram, baskıda kullanılan filamenttir; yarıda kalan baskıda yalnızca kullanılan kadarı sayılır.", not));
            Satir(sayfa, ("Boşa giden filament, başarısız ve iptal edilen baskılarda harcanandır.", not));
            Satir(sayfa, ("Oranlar sonucu belli baskılara (tamamlanan + başarısız + iptal) göredir; süren baskılar sayılmaz.", not));
        }

        private static void AylikSayfasi(IXlDocument belge, BaskiRaporu rapor)
        {
            using IXlSheet sayfa = belge.CreateSheet();
            sayfa.Name = "Aylık";
            Sutunlar(sayfa, 20, 14, 16);
            sayfa.SplitPosition = new XlCellPosition(0, 1);   // kaydırınca başlık satırı yerinde kalsın

            TabloBasligi(sayfa, "Ay", "Baskı sayısı", "Harcanan (g)");
            foreach (AylikHarcama ay in rapor.Aylik)
                Satir(sayfa, (ay.Ay, Bicim(AyBicimi, sola: true)), (ay.BaskiSayisi, null), (ay.Gram, Bicim(GramBicimi)));
            ToplamSatiri(sayfa, (rapor.Aylik.Sum(a => a.BaskiSayisi), null), (Yuvarla(rapor.Aylik.Sum(a => a.Gram)), GramBicimi));
        }

        /// <summary>Malzeme ya da renk dağılımı: ad, (renk kodu,) harcanan gram ve toplam içindeki oranı.</summary>
        private static void DagilimSayfasi(IXlDocument belge, string sayfaAdi, string adBasligi,
                                           IReadOnlyList<Dilim> dilimler, bool renkKoduVar)
        {
            using IXlSheet sayfa = belge.CreateSheet();
            sayfa.Name = sayfaAdi;
            if (renkKoduVar)
                Sutunlar(sayfa, 26, 12, 16, 10);
            else
                Sutunlar(sayfa, 26, 16, 10);
            sayfa.SplitPosition = new XlCellPosition(0, 1);

            if (renkKoduVar)
                TabloBasligi(sayfa, ortaliSutun: 1, adBasligi, "Renk kodu", "Harcanan (g)", "Oran");
            else
                TabloBasligi(sayfa, adBasligi, "Harcanan (g)", "Oran");

            if (dilimler.Count == 0)
            {
                Satir(sayfa, (BosDonem, Bicim(yazi: Yazi(renk: GriYazi, italik: true))));
                return;
            }

            double toplam = Yuvarla(dilimler.Sum(d => d.Gram));
            foreach (Dilim dilim in dilimler)
            {
                using IXlRow satir = sayfa.CreateRow();
                Hucre(satir, dilim.Ad);
                if (renkKoduVar)
                    Hucre(satir, dilim.RenkKodu, RenkHucresi(dilim.RenkKodu));
                Hucre(satir, dilim.Gram, Bicim(GramBicimi));
                Hucre(satir, toplam > 0 ? dilim.Gram / toplam : 0, Bicim(OranBicimi));
            }

            if (renkKoduVar)
                ToplamSatiri(sayfa, ("", null), (toplam, GramBicimi), (1, OranBicimi));
            else
                ToplamSatiri(sayfa, (toplam, GramBicimi), (1, OranBicimi));
        }

        /// <summary>Bitmiş baskıların sonuçları: kaç baskı, harcanan gram ve baskıların içindeki oranı.</summary>
        private static void SonucSayfasi(IXlDocument belge, BaskiRaporu rapor)
        {
            using IXlSheet sayfa = belge.CreateSheet();
            sayfa.Name = "Sonuçlar";
            Sutunlar(sayfa, 22, 14, 16, 10);
            sayfa.SplitPosition = new XlCellPosition(0, 1);

            TabloBasligi(sayfa, "Sonuç", "Baskı sayısı", "Harcanan (g)", "Oran");
            if (rapor.Sonuclar.Count == 0)
            {
                Satir(sayfa, (BosDonem, Bicim(yazi: Yazi(renk: GriYazi, italik: true))));
                return;
            }

            int adet = rapor.Sonuclar.Sum(s => s.Adet);
            foreach (SonucDilimi sonuc in rapor.Sonuclar)
                Satir(sayfa, (sonuc.Ad, null), (sonuc.Adet, null), (sonuc.Gram, Bicim(GramBicimi)),
                      ((double)sonuc.Adet / adet, Bicim(OranBicimi)));
            ToplamSatiri(sayfa, (adet, null), (Yuvarla(rapor.Sonuclar.Sum(s => s.Gram)), GramBicimi), (1, OranBicimi));
        }

        // ---- Yardımcılar ----

        /// <summary>Toplamlarda kayan nokta artığı kalmasın (144,53999… yerine 144,54).</summary>
        private static double Yuvarla(double gram) => Math.Round(gram, 2, MidpointRounding.AwayFromZero);

        private static void Sutunlar(IXlSheet sayfa, params int[] karakterGenislikleri)
        {
            foreach (int genislik in karakterGenislikleri)
            {
                using IXlColumn sutun = sayfa.CreateColumn();
                sutun.WidthInCharacters = genislik;
            }
        }

        private static void Hucre(IXlRow satir, XlVariantValue deger, XlCellFormatting? bicim = null)
        {
            using IXlCell hucre = satir.CreateCell();
            hucre.Value = deger;
            if (bicim != null)
                hucre.ApplyFormatting(bicim);
        }

        private static void Satir(IXlSheet sayfa, params (XlVariantValue Deger, XlCellFormatting? Bicim)[] hucreler)
        {
            using IXlRow satir = sayfa.CreateRow();
            foreach (var (deger, bicim) in hucreler)
                Hucre(satir, deger, bicim);
        }

        /// <summary>Özet sayfasında "ad | değer" satırı.</summary>
        private static void Bilgi(IXlSheet sayfa, string ad, double deger, string? sayiBicimi = null) =>
            Satir(sayfa, (ad, null), (deger, sayiBicimi != null ? Bicim(sayiBicimi) : null));

        /// <summary>Oran % olarak gelir (40 = %40); hesaplanamadıysa "—" yazılır.</summary>
        private static void Oran(IXlSheet sayfa, string ad, double? yuzde)
        {
            if (yuzde is double y)
                Satir(sayfa, (ad, null), (y / 100, Bicim(OranBicimi)));
            else
                Satir(sayfa, (ad, null), ("—", Bicim(saga: true)));
        }

        private static void TabloBasligi(IXlSheet sayfa, params string[] basliklar) => TabloBasligi(sayfa, -1, basliklar);

        /// <summary>Tablonun başlık satırı: ilk sütun sola, <paramref name="ortaliSutun"/> ortaya, gerisi (sayılar) sağa yaslı.</summary>
        private static void TabloBasligi(IXlSheet sayfa, int ortaliSutun, params string[] basliklar)
        {
            var bicim = Bicim(yazi: Yazi(kalin: true));
            bicim.Fill = XlFill.SolidFill(BaslikZemini);
            bicim.Border = new XlBorder { BottomColor = BaslikCizgisi, BottomLineStyle = XlBorderLineStyle.Thin };

            using IXlRow satir = sayfa.CreateRow();
            satir.HeightInPixels = 24;
            for (int i = 0; i < basliklar.Length; i++)
            {
                XlCellFormatting hucreBicimi = bicim.Clone();
                XlHorizontalAlignment hiza = i == 0 ? XlHorizontalAlignment.Left
                    : i == ortaliSutun ? XlHorizontalAlignment.Center
                    : XlHorizontalAlignment.Right;
                hucreBicimi.Alignment = XlCellAlignment.FromHV(hiza, XlVerticalAlignment.Center);
                Hucre(satir, basliklar[i], hucreBicimi);
            }
        }

        /// <summary>"Toplam" satırı: kalın, üstünde çizgi.</summary>
        private static void ToplamSatiri(IXlSheet sayfa, params (XlVariantValue Deger, string? SayiBicimi)[] degerler)
        {
            using IXlRow satir = sayfa.CreateRow();
            Hucre(satir, "Toplam", ToplamBicimi(null));
            foreach (var (deger, sayiBicimi) in degerler)
                Hucre(satir, deger, ToplamBicimi(sayiBicimi));
        }

        private static XlCellFormatting ToplamBicimi(string? sayiBicimi)
        {
            XlCellFormatting bicim = Bicim(sayiBicimi, yazi: Yazi(kalin: true));
            bicim.Border = new XlBorder { TopColor = ToplamCizgisi, TopLineStyle = XlBorderLineStyle.Thin };
            return bicim;
        }

        /// <summary>Renk kodu hücresi o renkle boyanır; koyu renkte yazı beyaz olur.</summary>
        private static XlCellFormatting? RenkHucresi(string renkKodu)
        {
            if (!SpoolService.RenkKoduGecerliMi(renkKodu))
                return null;
            int rgb = Convert.ToInt32(renkKodu[1..], 16);
            byte r = (byte)(rgb >> 16), g = (byte)(rgb >> 8), b = (byte)rgb;
            bool koyu = 0.299 * r + 0.587 * g + 0.114 * b < 140;
            XlCellFormatting bicim = Bicim(yazi: Yazi(renk: koyu ? XlColor.FromArgb(255, 255, 255) : KoyuYazi));
            bicim.Fill = XlFill.SolidFill(XlColor.FromArgb(r, g, b));
            bicim.Alignment = XlCellAlignment.FromHV(XlHorizontalAlignment.Center, XlVerticalAlignment.Bottom);
            return bicim;
        }

        private static XlCellFormatting Bicim(string? sayiBicimi = null, XlFont? yazi = null, bool sola = false, bool saga = false)
        {
            var bicim = new XlCellFormatting { Font = yazi ?? Yazi() };
            if (sayiBicimi != null)
                bicim.NumberFormat = sayiBicimi;
            if (sola || saga)
                bicim.Alignment = XlCellAlignment.FromHV(sola ? XlHorizontalAlignment.Left : XlHorizontalAlignment.Right,
                                                         XlVerticalAlignment.Bottom);
            return bicim;
        }

        private static XlFont Yazi(bool kalin = false, double boyut = 11, XlColor? renk = null, bool italik = false)
        {
            XlFont yazi = XlFont.BodyFont();
            yazi.Bold = kalin;
            yazi.Italic = italik;
            yazi.Size = boyut;
            yazi.Color = renk ?? KoyuYazi;
            return yazi;
        }
    }
}
