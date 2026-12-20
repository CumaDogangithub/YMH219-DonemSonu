using System.IO;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Raporu tek sayfalık PDF dosyasına yazar (DevExpress XtraPrinting): başlık, dönem, özet kutuları ve dört grafik.
    /// Üst sırada aylık grafik (geniş) ile baskı sonuçları (dar), alt sırada malzeme ve renk dağılımı yan yanadır.
    /// Grafikler sayfaya resim (piksel) olarak değil çizim (vektör) olarak konur; yazıları yakınlaştırınca da net kalır.
    /// Ölçüler 96 dpi pikseldir (A4'te kenar boşlukları dışında yaklaşık 679 piksel genişlik kalır).
    /// </summary>
    internal static class RaporPdf
    {
        // Sayfadaki yerleşim (piksel)
        private const float GrafikUst = 196;        // grafik kutularının başladığı yer (başlık, özet kutuları ve nottan sonra)
        private const float KutuYuksekligi = 236;
        private const float KutuAraligi = 12;
        private const float DarKutu = 212;          // üst sıradaki "baskı sonuçları" kutusunun genişliği

        private static readonly DXFont BaslikYazisi = new("Segoe UI Semibold", 18f);
        private static readonly DXFont NormalYazi = new("Segoe UI", 9f);
        private static readonly DXFont KucukYazi = new("Segoe UI", 8f);
        private static readonly DXFont DegerYazisi = new("Segoe UI Semibold", 16f);
        private static readonly DXFont KutuBasligi = new("Segoe UI Semibold", 8f);

        /// <param name="kartlar">Penceredeki özet kartları; PDF'teki kutular aynı yazıları gösterir.</param>
        /// <param name="grafikler">Sırayla aylık harcama, baskı sonuçları, malzeme ve renk dağılımı (başlıklarıyla).
        /// Boyutlarını bu sınıf sayfadaki kutularına göre ayarlar.</param>
        /// <param name="ekranOlcegi">Ekran ölçeği (%100'de 1, %150'de 1,5): grafik ekran pikseliyle çizilir,
        /// kağıtta hep aynı büyüklükte görünsün diye bu oranla küçültülür.</param>
        public static void Kaydet(string dosyaYolu, string donem, IReadOnlyList<OzetKarti> kartlar, string not,
                                  IReadOnlyList<(string Baslik, ChartControl Grafik)> grafikler, float ekranOlcegi)
        {
            using var sistem = new PrintingSystem();
            sistem.ShowMarginsWarning = false;
            sistem.ShowPrintStatusDialog = false;

            using var belge = new Link(sistem);
            belge.PaperKind = DXPaperKind.A4;
            belge.Margins = new System.Drawing.Printing.Margins(60, 60, 50, 50);   // yüzde bir inç (≈15 / 13 mm)
            belge.PageHeaderFooter = new PageHeaderFooter(null, new PageFooterArea(
                new[] { "Filament Deposu – Baskı Raporu", string.Empty, "Sayfa [Page #] / [Pages #]" },
                KucukYazi, BrickAlignment.Near));
            belge.CreateDetailArea += (_, e) =>
            {
                UstKismiCiz(e.Graph, donem, DateTime.Now, kartlar, not);
                GrafikleriCiz(e.Graph, grafikler, ekranOlcegi);
            };

            belge.CreateDocument();
            var secenekler = new PdfExportOptions();
            secenekler.DocumentOptions.Title = "Baskı Raporu";
            secenekler.DocumentOptions.Author = "Filament Deposu";
            secenekler.RasterizeImages = false;   // grafik çizimleri piksele çevrilmesin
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

        /// <summary>Dört grafik kutusu: üstte geniş + dar, altta iki eşit kutu.</summary>
        private static void GrafikleriCiz(BrickGraphics g, IReadOnlyList<(string Baslik, ChartControl Grafik)> grafikler,
                                          float ekranOlcegi)
        {
            float genislik = g.ClientPageSize.Width;
            float yari = (genislik - KutuAraligi) / 2;
            float altSira = GrafikUst + KutuYuksekligi + KutuAraligi;
            RectangleF[] kutular =
            {
                new(0, GrafikUst, genislik - KutuAraligi - DarKutu, KutuYuksekligi),   // aylık harcama
                new(genislik - DarKutu, GrafikUst, DarKutu, KutuYuksekligi),          // baskı sonuçları
                new(0, altSira, yari, KutuYuksekligi),                                // malzeme dağılımı
                new(yari + KutuAraligi, altSira, yari, KutuYuksekligi)                // renk dağılımı
            };

            for (int i = 0; i < kutular.Length && i < grafikler.Count; i++)
                GrafikKutusu(g, kutular[i], grafikler[i].Baslik, grafikler[i].Grafik, ekranOlcegi);
        }

        /// <summary>Çerçeveli kutu: üstte başlık, altında grafiğin çizimi.</summary>
        private static void GrafikKutusu(BrickGraphics g, RectangleF kutu, string baslik, ChartControl grafik, float ekranOlcegi)
        {
            g.DrawRect(kutu, BorderSide.All, Color.White, Tema.Kenar);
            Yaz(g, baslik, KutuBasligi, Tema.VurguKoyu, new RectangleF(kutu.X + 12, kutu.Y + 8, kutu.Width - 24, 16));

            var alan = new RectangleF(kutu.X + 6, kutu.Y + 28, kutu.Width - 12, kutu.Height - 34);
            grafik.Size = new Size((int)Math.Round(alan.Width * ekranOlcegi), (int)Math.Round(alan.Height * ekranOlcegi));

            var resim = new ImageBrick
            {
                ImageSource = new ImageSource(Cizim(grafik)),
                SizeMode = ImageSizeMode.StretchImage,   // çizim kutudaki alanına tam otursun
                Sides = BorderSide.None,
                BackColor = Color.Transparent,
                DisposeImage = true
            };
            g.DrawBrick(resim, alan);
        }

        /// <summary>
        /// Grafiğin vektör çizimi (EMF). Bitmap'ten farkı: PDF'e çizgi ve yazı olarak girer, pikselleşmez.
        /// </summary>
        private static DXImage Cizim(ChartControl grafik)
        {
            var bellek = new MemoryStream();   // resim yaşadıkça açık kalmalı; kapatılmaz
            grafik.ExportToImage(bellek, DXImageFormat.Emf);
            bellek.Position = 0;
            return DXImage.FromStream(bellek);
        }

        private static void Yaz(BrickGraphics g, string metin, DXFont yazi, Color renk, RectangleF alan)
        {
            g.Font = yazi;
            g.DrawString(metin, renk, alan, BorderSide.None);
        }
    }
}
