using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// Yeni makara / makarayı düzenle / aynısından ekle penceresi.
    /// Sağdaki önizleme kartı yazdıkça güncellenir.
    /// Pencere veritabanına yazmaz; OK dönünce sonucu <see cref="Sonuc"/> içinde verir.
    /// </summary>
    public partial class FilamentEkleForm : XtraForm
    {
        private const int SikRenkSayisi = 12;

        // Önizleme kartı kodla oluşturulur (Visual Studio tasarımcısı özel kontrolleri silebiliyor).
        private readonly MakaraOnizleme onizleme = new() { BosMetin = string.Empty, Dock = DockStyle.Fill };

        private readonly SpoolService _servis;
        private readonly KatalogService _katalog = new();
        private readonly Spool? _kaynak;
        private readonly bool _duzenleme;

        private decimal _oncekiToplam;
        private string _otomatikRenkAdi = string.Empty;
        private bool _yukleniyor = true;
        private bool _kaydiriciEsitleniyor;

        /// <summary>Kaydet/Ekle'ye basılınca doldurulan makara bilgisi.</summary>
        public Spool Sonuc { get; private set; } = new();

        /// <summary>Kaç adet eklenecek (düzenlemede her zaman 1).</summary>
        public int RuloSayisi => _duzenleme ? 1 : (int)spnAdet.Value;

        /// <param name="kaynak">Doluysa alanlar bu makaradan doldurulur.</param>
        /// <param name="duzenleme">true: var olan makarayı düzenle; false: yeni makara ekle.</param>
        public FilamentEkleForm(SpoolService servis, Spool? kaynak, bool duzenleme)
        {
            InitializeComponent();
            _servis = servis;
            _kaynak = kaynak;
            _duzenleme = duzenleme && kaynak != null;

            pnlOnizlemeYeri.Controls.Add(onizleme);
            txtNot.Properties.MaxLength = SpoolService.NotUzunlugu;
            spnAdet.Properties.MaxValue = SpoolService.EnFazlaRulo;

            // Seçim kutularının sağına "+" düğmesi: listede yoksa yeni marka / malzeme eklenir.
            ArtiDugmesiEkle(cmbMarka, "Listede yoksa yeni marka ekle");
            ArtiDugmesiEkle(cmbMalzeme, "Listede yoksa yeni malzeme ekle");
            btnKaydet.ImageOptions.Image = Tema.Simge(Tema.SimgeOnay, Color.White, (int)Math.Round(16 * DeviceDpi / 96f));
            MarkalariDoldur();

            if (kaynak != null)
            {
                cmbMarka.EditValue = kaynak.Brand;
                MalzemeleriDoldur();
                cmbMalzeme.EditValue = kaynak.Material;

                if (SpoolService.RenkKoduGecerliMi(kaynak.ColorHex))
                    clrRenk.EditValue = Tema.RenkCevir(kaynak.ColorHex);
                txtRenkAdi.EditValue = kaynak.Color;
                _otomatikRenkAdi = FilamentKatalogu.RenkAdiniBul(kaynak.ColorHex);

                spnToplam.Value = Sinirla(kaynak.InitialWeight);
                // "Aynısından ekle"de yeni makara dolu gelir; düzenlemede mevcut gram korunur.
                spnKalan.Value = _duzenleme ? Sinirla(kaynak.RemainingWeight) : spnToplam.Value;

                if (_duzenleme)
                {
                    txtNot.EditValue = kaynak.Note;
                    tglYazicida.IsOn = kaynak.IsLoaded;
                }
            }
            else
            {
                MalzemeleriDoldur();
            }

            _oncekiToplam = spnToplam.Value;
            KaydiriciyiEsitle();

            if (_duzenleme)
            {
                Text = "Makarayı Düzenle";
                lblBaslik.Text = $"Makarayı düzenle  #{kaynak!.Id}";
                btnKaydet.Text = "Kaydet";
                lblAdet.Visible = false;
                spnAdet.Visible = false;
            }
            else if (kaynak != null)
            {
                Text = "Aynısından Ekle";
                lblBaslik.Text = "Aynısından yeni makara";
            }

            _yukleniyor = false;
            SikRenkleriDoldur();
            Yenile();
        }

        private static decimal Sinirla(double gram) => (decimal)Math.Clamp(Math.Round(gram, 1), 0, 10000);

        /// <summary>Önizlemeyi, Kaydet düğmesini ve alttaki "eksik / hazır" yazısını günceller.</summary>
        private void Yenile()
        {
            if (_yukleniyor) return;
            onizleme.Makara = FormdakiMakara();

            string? hata = Hata();
            btnKaydet.Enabled = hata == null;
            lblDurumMesaji.Text = hata == null ? "Kaydetmeye hazır." : "Eksik: " + hata;
            lblDurumMesaji.ImageOptions.Image = Tema.Simge(hata == null ? Tema.SimgeOnay : Tema.SimgeUyari,
                hata == null ? Tema.Basari : Tema.GriYazi, (int)Math.Round(14 * DeviceDpi / 96f));
            lblDurumMesaji.Appearance.ForeColor = hata == null ? Tema.Basari : Tema.GriYazi;
            lblDurumMesaji.Appearance.Options.UseForeColor = true;
        }

        private void alan_DegerDegisti(object? sender, EventArgs e) => Yenile();

        // ---------------------------------------------------------------
        // Marka → Malzeme
        // ---------------------------------------------------------------

        private void cmbMarka_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            MalzemeleriDoldur();
            SikRenkleriDoldur();
            Yenile();
        }

        private void cmbMalzeme_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            SikRenkleriDoldur();
            Yenile();
        }

        // ---------------------------------------------------------------
        // Listede olmayan marka / malzemeyi ekleme ("+" düğmeleri)
        // ---------------------------------------------------------------

        private static void ArtiDugmesiEkle(ComboBoxEdit kutu, string ipucu)
        {
            kutu.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Plus) { ToolTip = ipucu });
        }

        private void cmbMarka_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind != ButtonPredefines.Plus)
                return;

            string? ad = XtraInputBox.Show(this, "Listede olmayan markanın adını yaz:", "Yeni marka", string.Empty);
            if (string.IsNullOrWhiteSpace(ad))
                return;

            string? hata = KatalogService.AdHatasi(ad, "Marka");
            if (hata != null)
            {
                XtraMessageBox.Show(this, hata, "Yeni marka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string eklenen = _katalog.MarkaEkle(ad);
                MarkalariDoldur();
                cmbMarka.EditValue = eklenen; // malzeme listesi kendiliğinden yenilenir
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Marka eklenemedi.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Yeni marka", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbMalzeme_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind != ButtonPredefines.Plus)
                return;

            string marka = cmbMarka.Text.Trim();
            if (marka.Length == 0)
                return;

            string? ad = XtraInputBox.Show(this, $"{marka} için listede olmayan malzemenin adını yaz:", "Yeni malzeme", string.Empty);
            if (string.IsNullOrWhiteSpace(ad))
                return;

            string? hata = KatalogService.AdHatasi(ad, "Malzeme");
            if (hata != null)
            {
                XtraMessageBox.Show(this, hata, "Yeni malzeme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string eklenen = _katalog.MalzemeEkle(marka, ad);
                MalzemeleriDoldur();
                cmbMalzeme.EditValue = eklenen;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, "Malzeme eklenemedi.\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Yeni malzeme", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Marka listesi: hazır katalog + senin eklediklerin + daha önce kullanılanlar.</summary>
        private void MarkalariDoldur()
        {
            List<string> markalar;
            try
            {
                markalar = _katalog.Markalar();
            }
            catch
            {
                markalar = FilamentKatalogu.Markalar.ToList();
            }

            cmbMarka.Properties.Items.BeginUpdate();
            try
            {
                cmbMarka.Properties.Items.Clear();
                cmbMarka.Properties.Items.AddRange(markalar.ToArray<object>());
            }
            finally
            {
                cmbMarka.Properties.Items.EndUpdate();
            }
        }

        /// <summary>Seçilen markanın malzemelerini listeler; marka seçilmeden malzeme kutusu kapalıdır.</summary>
        private void MalzemeleriDoldur()
        {
            string marka = cmbMarka.Text.Trim();
            bool markaVar = marka.Length > 0;
            string oncekiMalzeme = cmbMalzeme.Text;

            string[] malzemeler;
            try
            {
                malzemeler = markaVar ? _katalog.Malzemeler(marka).ToArray() : Array.Empty<string>();
            }
            catch
            {
                malzemeler = markaVar ? FilamentKatalogu.Malzemeler(marka).ToArray() : Array.Empty<string>();
            }
            cmbMalzeme.Properties.Items.BeginUpdate();
            try
            {
                cmbMalzeme.Properties.Items.Clear();
                cmbMalzeme.Properties.Items.AddRange(malzemeler.ToArray<object>());
            }
            finally
            {
                cmbMalzeme.Properties.Items.EndUpdate();
            }

            if (!malzemeler.Contains(oncekiMalzeme, StringComparer.OrdinalIgnoreCase))
                cmbMalzeme.EditValue = null;

            cmbMalzeme.Enabled = markaVar;
            cmbMalzeme.Properties.NullValuePrompt = markaVar ? "Malzeme seç" : "Önce marka seç";
        }

        // ---------------------------------------------------------------
        // Renk
        // ---------------------------------------------------------------

        private string? SeciliRenkKodu() =>
            clrRenk.EditValue is Color renk && !renk.IsEmpty && renk.A > 0 ? Tema.RenkKodu(renk) : null;

        private void clrRenk_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;

            // Renk adı boşsa ya da önceki renkten otomatik geldiyse, yeni rengin adını yaz.
            string? kod = SeciliRenkKodu();
            string yeniAd = kod == null ? string.Empty : FilamentKatalogu.RenkAdiniBul(kod);
            string mevcutAd = txtRenkAdi.Text.Trim();
            if (mevcutAd.Length == 0 || mevcutAd == _otomatikRenkAdi)
                txtRenkAdi.EditValue = yeniAd;
            _otomatikRenkAdi = yeniAd;

            foreach (RenkKutusu nokta in flpSikRenkler.Controls.OfType<RenkKutusu>())
                nokta.Secili = nokta.Kod == kod;

            Yenile();
        }

        /// <summary>Kutuda rengin kodu yazsın (#46A8F9).</summary>
        private void clrRenk_CustomDisplayText(object sender, CustomDisplayTextEventArgs e)
        {
            if (e.Value is Color renk && !renk.IsEmpty && renk.A > 0)
                e.DisplayText = Tema.RenkKodu(renk);
        }

        /// <summary>
        /// "Sık kullanılanlar" satırı: önce bu marka + malzemeyle daha önce kullandığın renkler,
        /// kalan yer hazır renklerle dolar.
        /// </summary>
        private void SikRenkleriDoldur()
        {
            var renkler = new List<(string Kod, string Ad)>();

            string marka = cmbMarka.Text.Trim();
            string malzeme = cmbMalzeme.Text.Trim();
            if (marka.Length > 0 && malzeme.Length > 0)
            {
                try
                {
                    foreach (string kod in _servis.KullanilanRenkKodlari(marka, malzeme))
                        renkler.Add((kod, FilamentKatalogu.RenkAdiniBul(kod)));
                }
                catch
                {
                    // Önceki renkler okunamazsa yalnızca hazır renkler gösterilir.
                }
            }
            foreach (var renk in FilamentKatalogu.Renkler)
                renkler.Add((renk.Kod.ToUpperInvariant(), renk.Ad));

            string? secili = SeciliRenkKodu();
            var gosterilecek = renkler
                .GroupBy(r => r.Kod, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(SikRenkSayisi)
                .ToList();

            flpSikRenkler.SuspendLayout();
            try
            {
                foreach (RenkKutusu eski in flpSikRenkler.Controls.OfType<RenkKutusu>().ToList())
                {
                    flpSikRenkler.Controls.Remove(eski);
                    eski.Dispose();
                }

                int boyut = Math.Max(16, flpSikRenkler.ClientSize.Height - 2);
                foreach (var (kod, ad) in gosterilecek)
                {
                    var nokta = new RenkKutusu(kod, ad, boyut) { Secili = kod == secili };
                    nokta.Click += SikRenk_Click;
                    ToolTipController.DefaultController.SetToolTip(nokta, string.IsNullOrEmpty(ad) ? kod : $"{ad}  {kod}");
                    flpSikRenkler.Controls.Add(nokta);
                }
            }
            finally
            {
                flpSikRenkler.ResumeLayout();
            }
        }

        private void SikRenk_Click(object? sender, EventArgs e)
        {
            if (sender is RenkKutusu nokta)
                clrRenk.EditValue = Tema.RenkCevir(nokta.Kod);
        }

        // ---------------------------------------------------------------
        // Ağırlık: hazır boyutlar, kalan gram ve kaydırıcı
        // ---------------------------------------------------------------

        private void btnBoyut_Click(object? sender, EventArgs e)
        {
            if (sender is SimpleButton { Tag: string gramMetni } && decimal.TryParse(gramMetni, out decimal gram))
                spnToplam.Value = gram;
        }

        private void spnToplam_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;

            // Yeni makarada kalan = toplam; kalan ayrıca değiştirilmediyse birlikte güncellenir.
            if (spnKalan.Value == _oncekiToplam || spnKalan.Value > spnToplam.Value)
                spnKalan.Value = spnToplam.Value;
            _oncekiToplam = spnToplam.Value;
            KaydiriciyiEsitle();
            Yenile();
        }

        private void spnKalan_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            KaydiriciyiEsitle();
            Yenile();
        }

        private void trkKalan_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor || _kaydiriciEsitleniyor) return;
            spnKalan.Value = Math.Min(trkKalan.Value, spnToplam.Value);
        }

        private void KaydiriciyiEsitle()
        {
            _kaydiriciEsitleniyor = true;
            try
            {
                trkKalan.Properties.Maximum = Math.Max(1, (int)Math.Ceiling(spnToplam.Value));
                trkKalan.Value = (int)Math.Round(Math.Min(spnKalan.Value, spnToplam.Value));
            }
            finally
            {
                _kaydiriciEsitleniyor = false;
            }
        }

        // ---------------------------------------------------------------
        // Doğrulama ve kaydet
        // ---------------------------------------------------------------

        /// <summary>Formdaki değerlerden (henüz kaydedilmemiş) bir makara nesnesi kurar.</summary>
        private Spool FormdakiMakara() => new()
        {
            Id = _duzenleme ? _kaynak!.Id : 0,
            Brand = cmbMarka.Text.Trim(),
            Material = cmbMalzeme.Text.Trim(),
            Color = txtRenkAdi.Text.Trim(),
            ColorHex = SeciliRenkKodu() ?? string.Empty,
            Diameter = _kaynak?.Diameter ?? 1.75,
            InitialWeight = (double)spnToplam.Value,
            RemainingWeight = (double)spnKalan.Value,
            Note = txtNot.Text.Trim(),
            IsLoaded = tglYazicida.IsOn,
            IsActive = true,
            CreatedAt = _duzenleme ? _kaynak!.CreatedAt : DateTime.Now
        };

        private string? Hata() => SpoolService.DogrulamaHatasi(FormdakiMakara());

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string? hata = Hata();
            if (hata != null)
            {
                XtraMessageBox.Show(this, hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Sonuc = FormdakiMakara();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
