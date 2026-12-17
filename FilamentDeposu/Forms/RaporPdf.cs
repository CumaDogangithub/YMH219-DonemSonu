using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Raporu PDF dosyasına yazar (DevExpress XtraPrinting). İlk sayfada başlık, dönem, özet kutuları ve iki grafik;
    /// ikinci sayfada kalan grafikler. Her parça bir "link"tir; CompositeLink hepsini sırayla sayfalara dizer.
    /// Ölçüler 96 dpi pikseldir (A4'te kenar boşlukları dışında yaklaşık 679 piksel genişlik kalır).
    /// </summary>
    internal static class RaporPdf
    {
        /// <summary>İlk sayfaya özetle birlikte bu kadar grafik sığar; sonrakiler yeni sayfadan başlar.</summary>
        private const int IlkSayfadakiGrafik = 2;

        private static readonly DXFont BaslikYazisi = new("Segoe UI Semibold", 18f);
        private static readonly DXFont NormalYazi = new("Segoe UI", 9f);
        private static readonly DXFont KucukYazi = new("Segoe UI", 8f);
        private static readonly DXFont DegerYazisi = new("Segoe UI Semibold", 16f);

        /// <param name="kartlar">Penceredeki özet kartları; PDF'teki kutular aynı yazıları gösterir.</param>
        /// <param name="grafikler">Basılacak grafikler (başlıklarıyla); boyutlarını çağıran verir.</param>
        public static void Kaydet(string dosyaYolu, string donem, IReadOnlyList<OzetKarti> kartlar, string not,
                                  IReadOnlyList<(string Baslik, ChartControl Grafik)> grafikler)
        {
            using var sistem = new PrintingSystem();
            sistem.ShowMarginsWarning = false;
            sistem.ShowPrintStatusDialog = false;

            using var belge = new CompositeLink(sistem);
            belge.PaperKind = DXPaperKind.A4;
            belge.Margins = new System.Drawing.Printing.Margins(60, 60, 50, 50);   // yüzde bir inç (≈15 / 13 mm)
            belge.BreakSpace = 14;                                                  // parçalar arası boşluk
            belge.PageHeaderFooter = new PageHeaderFooter(null, new PageFooterArea(
                new[] { "Filament Deposu – Baskı Raporu", string.Empty, "Sayfa [Page #] / [Pages #]" },
                KucukYazi, BrickAlignment.Near));

            var ust = new Link(sistem);
            ust.CreateDetailArea += (_, e) => UstKismiCiz(e.Graph, donem, DateTime.Now, kartlar, not);
            belge.Links.Add(ust);

            for (int i = 0; i < grafikler.Count; i++)
            {
                if (i == IlkSayfadakiGrafik)
                    belge.Links.Add(SayfaSonu(sistem));
                belge.Links.Add(GrafikParcasi(sistem, grafikler[i].Baslik, grafikler[i].Grafik));
            }

            belge.CreateDocument();
            var secenekler = new PdfExportOptions();
            secenekler.DocumentOptions.Title = "Baskı Raporu";
            secenekler.DocumentOptions.Author = "Filament Deposu";
            belge.ExportToPdf(dosyaYolu, secenekler);
        }

        /// <summary>Başlık, dönem, pencerenin üstündeki kartlar gibi dört özet kutusu ve açıklama notu.</summary>
        private static void UstKismiCiz(BrickGraphics g, string donem, DateTime olusturulma,
                                        IReadOnlyList<OzetKarti> kartlar, string not)
        {
            float genislik = g.ClientPageSize.Width;
            g.BackColor = Color.Transparent;
            g.StringFormat = BrickStringFormat.Create(TextAlignment.MiddleLeft, false);

            Yaz(g, "Baskı Raporu", BaslikYazisi, Tema.KoyuYazi, new RectangleF(0, 0, genislik, 34));
            Yaz(g, $"{donem}   ·   Oluşturulma: {olusturulma:dd.MM.yyyy HH:mm}", NormalYazi, Tema.GriYazi,
                new RectangleF(0, 36, genislik, 20));

            const float ust = 70, yukseklik = 86, aralik = 10;
            float kutuGenisligi = (genislik - aralik * (kartlar.Count - 1)) / kartlar.Count;
            for (int i = 0; i < kartlar.Count; i++)
            {
                OzetKarti kart = kartlar[i];
                float x = i * (kutuGenisligi + aralik);
                g.DrawRect(new RectangleF(x, ust, kutuGenisligi, yukseklik), BorderSide.All, Color.White, Tema.Kenar);
                Yaz(g, kart.Baslik, NormalYazi, Tema.GriYazi, new RectangleF(x + 14, ust + 10, kutuGenisligi - 20, 18));
                Yaz(g, kart.Deger, DegerYazisi, kart.Uyari ? Tema.Uyari : Tema.KoyuYazi,
                    new RectangleF(x + 14, ust + 30, kutuGenisligi - 20, 30));
                Yaz(g, kart.Aciklama, KucukYazi, Tema.GriYazi, new RectangleF(x + 14, ust + 62, kutuGenisligi - 20, 16));
            }

            Yaz(g, not, KucukYazi, Tema.GriYazi, new RectangleF(0, ust + yukseklik + 8, genislik, 18));
        }

        private static void Yaz(BrickGraphics g, string metin, DXFont yazi, Color renk, RectangleF alan)
        {
            g.Font = yazi;
            g.DrawString(metin, renk, alan, BorderSide.None);
        }

        /// <summary>Grafik, başlığı içinde ve çerçeveli basılır (başlık sayfa sonunda grafiğinden ayrı kalmasın).</summary>
        private static PrintableComponentLink GrafikParcasi(PrintingSystem sistem, string baslik, ChartControl grafik)
        {
            grafik.Titles.Clear();
            grafik.Titles.Add(new ChartTitle
            {
                Text = baslik,
                Alignment = StringAlignment.Near,
                Dock = ChartTitleDockStyle.Top,
                Font = new Font("Segoe UI Semibold", 9F),
                TextColor = Tema.VurguKoyu,
                Indent = 10
            });
            grafik.BorderOptions.Visibility = DefaultBoolean.True;
            grafik.BorderOptions.Color = Tema.Kenar;
            grafik.OptionsPrint.SizeMode = PrintSizeMode.None;   // kendi boyutunda (Zoom sayfaya göre büyütüp kenardan taşırıyor)
            return new PrintableComponentLink(sistem) { Component = grafik };
        }

        /// <summary>Kendisinden sonraki parçaları yeni sayfaya geçiren boş parça.</summary>
        private static Link SayfaSonu(PrintingSystem sistem)
        {
            var link = new Link(sistem);
            link.CreateDetailArea += (_, e) => e.Graph.PrintingSystem.InsertPageBreak(0);
            return link;
        }
    }
}
