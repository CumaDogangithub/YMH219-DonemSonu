using DevExpress.XtraEditors;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// "AMS'den oku": yazıcının AMS yuvalarını uygulamadaki makara konumlarıyla karşılaştırır, farkları
    /// listeler ve önerileri (makarayı yuvaya koy / rafa al / yeni makara ekle) uygular.
    /// </summary>
    public partial class AmsOkuForm : XtraForm
    {
        private readonly SpoolService _makaralar;
        private readonly Func<YaziciDurumu> _yaziciDurumu;
        private List<YuvaKarsilastirmasi> _sonuclar = new();

        /// <param name="yaziciDurumu">Yazıcının güncel durumunu verir; pencere açıkken gelen raporlar da kullanılsın diye.</param>
        public AmsOkuForm(SpoolService makaralar, Func<YaziciDurumu> yaziciDurumu)
        {
            InitializeComponent();
            _makaralar = makaralar;
            _yaziciDurumu = yaziciDurumu;
            btnTumunuUygula.ImageOptions.Image = Tema.Simge(Tema.SimgeOnay, Color.White, S(16));
            pnlSutunlar.Paint += (_, e) =>
                AmsYuvaSatiri.SutunBasliklariniCiz(e.Graphics, pnlSutunlar.ClientRectangle, pnlSutunlar.DeviceDpi);

            // "Kendiliğinden ekle" ayarı işaretlenir işaretlenmez kaydedilir (bkz. OtomatikMakaraEkleme).
            var ayarlar = new AyarService();
            try
            {
                chkOtomatikEkle.Checked = ayarlar.OtomatikMakaraEkle();
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                chkOtomatikEkle.Enabled = false;
            }
            chkOtomatikEkle.CheckedChanged += (_, _) =>
            {
                try
                {
                    ayarlar.OtomatikMakaraEkleKaydet(chkOtomatikEkle.Checked);
                }
                catch (Exception ex) when (ex is not OutOfMemoryException)
                {
                    Hata("Ayar kaydedilemedi", ex);
                }
            };
            Yenile();
        }

        /// <summary>Pencere açıkken makaralarda değişiklik yapıldı (ana pencere listeyi yenilemeli).</summary>
        public bool DegisiklikYapildi { get; private set; }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        /// <summary>Karşılaştırmayı yazıcının son durumu ve güncel makara listesiyle yeniden yapar.</summary>
        private void Yenile(string? bilgi = null)
        {
            YaziciDurumu durum = _yaziciDurumu();
            try
            {
                _sonuclar = AmsKarsilastirma.Karsilastir(durum.Yuvalar, _makaralar.AktifMakaralariGetir());
            }
            catch (Exception ex)
            {
                _sonuclar = new List<YuvaKarsilastirmasi>();
                bilgi = "Makaralar okunamadı: " + (ex.InnerException?.Message ?? ex.Message);
            }

            pnlSatirlar.SuspendLayout();
            foreach (Control eski in pnlSatirlar.Controls.Cast<Control>().ToList())
                eski.Dispose();
            // Dock=Top'ta son eklenen en üste yerleşir: A1 üstte olsun diye sondan başla.
            for (int i = _sonuclar.Count - 1; i >= 0; i--)
            {
                var satir = new AmsYuvaSatiri
                {
                    Dock = DockStyle.Top,
                    Height = S(AmsYuvaSatiri.SatirYuksekligi),
                    Karsilastirma = _sonuclar[i]
                };
                satir.IslemIstendi += Satir_IslemIstendi;
                pnlSatirlar.Controls.Add(satir);
            }
            pnlSatirlar.ResumeLayout(true);

            btnTumunuUygula.Enabled = _sonuclar.Any(k => k.OtomatikUygulanabilir);
            lblOzet.Text = bilgi ?? Ozet(durum);
        }

        private string Ozet(YaziciDurumu durum)
        {
            if (!durum.VeriVar)
                return "Yazıcıdan henüz AMS bilgisi gelmedi. Yazıcı bağlı mı?";
            if (_sonuclar.Count == 0)
                return "Yazıcı AMS bildirmiyor ve uygulamada AMS yuvasında makara yok.";

            int sorunlu = _sonuclar.Count(k => k.Sorunlu);
            if (sorunlu == 0)
                return $"{_sonuclar.Count} yuvanın hepsi uygulamayla uyuşuyor.";
            int otomatik = _sonuclar.Count(k => k.OtomatikUygulanabilir);
            string ek = otomatik > 0 ? $" \"Önerileri uygula\" {otomatik} tanesini düzeltir." : string.Empty;
            return $"{_sonuclar.Count} yuvadan {sorunlu} tanesi uygulamayla uyuşmuyor.{ek}";
        }

        private void Satir_IslemIstendi(object? sender, EventArgs e)
        {
            if (sender is not AmsYuvaSatiri { Karsilastirma: YuvaKarsilastirmasi k })
                return;

            if (k.Oneri == OneriTuru.MakaraEkle)
            {
                MakaraEkle(k);
                return;
            }

            try
            {
                string? yapilan = AmsKarsilastirma.Uygula(_makaralar, k);
                DegisiklikYapildi = true;
                Yenile(yapilan != null ? "Yapıldı: " + yapilan : null);
            }
            catch (Exception ex)
            {
                Hata("Değişiklik yapılamadı", ex);
            }
        }

        private void MakaraEkle(YuvaKarsilastirmasi k)
        {
            if (k.Yazici == null || k.Yazici.Bos)
                return;

            Spool sablon = AmsKarsilastirma.YeniMakaraSablonu(k.Yazici);
            using var pencere = new FilamentEkleForm(_makaralar, sablon, duzenleme: false, konum: k.Konum);
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _makaralar.Ekle(pencere.Sonuc, pencere.RuloSayisi);
                DegisiklikYapildi = true;
                Yenile($"Yapıldı: {AmsKarsilastirma.MakaraAdi(pencere.Sonuc)} eklendi");
            }
            catch (Exception ex)
            {
                Hata("Makara eklenemedi", ex);
            }
        }

        private void btnTumunuUygula_Click(object? sender, EventArgs e)
        {
            try
            {
                List<string> yapilanlar = AmsKarsilastirma.TumunuUygula(_makaralar, _sonuclar);
                if (yapilanlar.Count > 0)
                    DegisiklikYapildi = true;
                Yenile(yapilanlar.Count > 0 ? "Yapıldı: " + string.Join(", ", yapilanlar) : null);
            }
            catch (Exception ex)
            {
                DegisiklikYapildi = true;
                Hata("Öneriler uygulanırken hata oluştu", ex);
                Yenile();
            }
        }

        private void Hata(string baslik, Exception ex) =>
            XtraMessageBox.Show(this, baslik + ".\n\n" + (ex.InnerException?.Message ?? ex.Message),
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
