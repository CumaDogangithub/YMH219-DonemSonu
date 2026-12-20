using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu.Forms
{
    /// <summary>
    /// "Yetecek mi?" ve baskı kaydı penceresi:
    /// dosyadan (.gcode.3mf) ya da elle filament satırları → makara seçimi → yeter/yetmez → istenirse baskıyı kaydet.
    /// Kaydedilince harcanan gramlar makaralardan düşülür ve pencere OK ile kapanır.
    /// </summary>
    public partial class BaskiForm : XtraForm
    {
        private static readonly Font BosFont = new("Segoe UI", 10F);

        private readonly SpoolService _makaraServisi;
        private readonly BaskiService _baskiServisi;
        private readonly AyarService _ayarlar = new();
        private readonly BindingList<BaskiFormSatiri> _satirlar = new();

        private Dictionary<int, Spool> _makaralar = new();
        private BaskiDosyasi? _dosya;
        private DosyaPlakasi? _plaka;
        private double _pay = AyarService.VarsayilanGuvenlikPayi;
        private string _otomatikModelAdi = string.Empty;

        public BaskiForm(SpoolService makaraServisi, BaskiService baskiServisi)
        {
            InitializeComponent();
            _makaraServisi = makaraServisi;
            _baskiServisi = baskiServisi;

            btnDosyaSec.ImageOptions.Image = Tema.Simge(Tema.SimgeDosya, Tema.GriYazi, S(16));
            btnSatirEkle.ImageOptions.Image = Tema.Simge(Tema.SimgeEkle, Tema.GriYazi, S(14));
            btnSatirSil.ImageOptions.Image = Tema.Simge(Tema.SimgeSil, Tema.GriYazi, S(14));
            btnKaydet.ImageOptions.Image = Tema.Simge(Tema.SimgeOnay, Color.White, S(16));
            btnOneri.ImageOptions.Image = Tema.Simge(Tema.SimgeAsistan, Tema.VurguKoyu, S(16));
            gridViewFilamentler.Appearance.FocusedRow.BackColor = Tema.SatirSecili;
            gridViewFilamentler.Appearance.FocusedRow.Options.UseBackColor = true;
            gridViewFilamentler.Appearance.HideSelectionRow.BackColor = Tema.SatirSecili;
            gridViewFilamentler.Appearance.HideSelectionRow.Options.UseBackColor = true;

            gridFilamentler.DataSource = _satirlar;
            cmbDurum.SelectedIndex = 0;
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private void BaskiForm_Load(object? sender, EventArgs e)
        {
            try
            {
                _makaralar = _makaraServisi.AktifMakaralariGetir().ToDictionary(m => m.Id);
                _pay = _ayarlar.GuvenlikPayi();
            }
            catch (Exception ex)
            {
                HataGoster("Makaralar okunamadı", ex);
            }
            MakaraListesiniDoldur();
            Hesapla();
        }

        // ---------------------------------------------------------------
        // Makara seçim listesi
        // ---------------------------------------------------------------

        /// <summary>Satırlardaki makara seçim kutusu: renk karesi + "Marka Malzeme · Renk · 640 g · AMS A2".</summary>
        private void MakaraListesiniDoldur()
        {
            var resimler = new ImageCollection { ImageSize = new Size(S(14), S(14)) };
            repoMakara.Items.BeginUpdate();
            try
            {
                repoMakara.Items.Clear();
                foreach (Spool m in _makaralar.Values
                             .OrderByDescending(m => m.IsLoaded)
                             .ThenBy(m => m.Slot)
                             .ThenBy(m => m.DisplayName)
                             .ThenBy(m => m.Id))
                {
                    resimler.AddImage(Tema.RenkKaresi(Tema.RenkCevir(m.ColorHex), S(14)));
                    string konum = m.IsLoaded ? "  ·  " + m.KonumKisa : string.Empty;
                    string yazi = $"{m.DisplayName}  ·  {m.ColorLabel}  ·  {m.RemainingWeight:0.#} g{konum}";
                    repoMakara.Items.Add(new ImageComboBoxItem(yazi, m.Id, resimler.Images.Count - 1));
                }
            }
            finally
            {
                repoMakara.Items.EndUpdate();
            }
            repoMakara.SmallImages = resimler;
        }

        // ---------------------------------------------------------------
        // Dosya
        // ---------------------------------------------------------------

        private void btnDosyaSec_Click(object? sender, EventArgs e)
        {
            using var sec = new OpenFileDialog
            {
                Title = "Bambu Studio dosyası seç",
                Filter = "Bambu Studio dosyası (*.3mf)|*.3mf|Tüm dosyalar (*.*)|*.*"
            };
            if (sec.ShowDialog(this) != DialogResult.OK)
                return;

            BaskiDosyasi dosya;
            try
            {
                dosya = BaskiDosyasiOkuyucu.Oku(sec.FileName);
            }
            catch (BaskiDosyasiHatasi ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Dosya okunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dosya = dosya;
            lblDosyaAdi.Text = dosya.DosyaAdi;
            lblDosyaAdi.ToolTip = sec.FileName;

            // Model adı boşsa ya da önceki dosyadan geldiyse dosya adından doldur.
            string mevcut = txtModel.Text.Trim();
            if (mevcut.Length == 0 || mevcut == _otomatikModelAdi)
                txtModel.EditValue = dosya.ModelAdi;
            _otomatikModelAdi = dosya.ModelAdi;

            cmbPlaka.Properties.Items.BeginUpdate();
            try
            {
                cmbPlaka.Properties.Items.Clear();
                foreach (DosyaPlakasi p in dosya.Plakalar)
                    cmbPlaka.Properties.Items.Add(p);
            }
            finally
            {
                cmbPlaka.Properties.Items.EndUpdate();
            }
            cmbPlaka.Enabled = dosya.Plakalar.Count > 1;
            cmbPlaka.SelectedIndex = -1;
            cmbPlaka.SelectedIndex = 0;   // PlakayiYukle'yi tetikler
        }

        private void cmbPlaka_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbPlaka.SelectedItem is DosyaPlakasi plaka)
                PlakayiYukle(plaka);
        }

        /// <summary>Plakadaki filamentleri satır olarak yazar ve her birine uygun makarayı önerir.</summary>
        private void PlakayiYukle(DosyaPlakasi plaka)
        {
            _plaka = plaka;
            _satirlar.RaiseListChangedEvents = false;
            try
            {
                _satirlar.Clear();
                foreach (DosyaFilamenti f in plaka.Filamentler)
                {
                    _satirlar.Add(new BaskiFormSatiri
                    {
                        FilamentNo = f.No,
                        Tur = f.Tur,
                        RenkKodu = f.RenkKodu,
                        Gram = f.Gram,
                        MakaraId = BaskiService.EnUygunMakara(f.Tur, f.RenkKodu, f.Gram, _makaralar.Values)
                    });
                }
            }
            finally
            {
                _satirlar.RaiseListChangedEvents = true;
                _satirlar.ResetBindings();
            }

            string sure = plaka.TahminiSaniye > 0 ? "Tahmini süre " + SureYazisi(plaka.TahminiSaniye) + "  ·  " : string.Empty;
            int eslesmeyen = _satirlar.Count(s => s.MakaraId == null);
            string eslesme = eslesmeyen == 0
                ? "makaralar renk ve türe göre önerildi, değiştirebilirsin"
                : $"{eslesmeyen} filament için uygun makara yok, tablodan seç";
            lblDosyaBilgisi.Text = $"{sure}dosyada toplam {plaka.ToplamGram:0.##} g  ·  {eslesme}";
            Hesapla();
        }

        private static string SureYazisi(int saniye)
        {
            var t = TimeSpan.FromSeconds(saniye);
            if (t.TotalHours >= 1)
                return $"{(int)t.TotalHours} sa {t.Minutes} dk";
            return $"{Math.Max(1, t.Minutes)} dk";
        }

        // ---------------------------------------------------------------
        // Satırlar
        // ---------------------------------------------------------------

        private void btnSatirEkle_Click(object? sender, EventArgs e)
        {
            _satirlar.Add(new BaskiFormSatiri());
            gridFilamentler.Focus();
            gridViewFilamentler.FocusedRowHandle = gridViewFilamentler.GetRowHandle(_satirlar.Count - 1);
            gridViewFilamentler.FocusedColumn = colMakara;
            gridViewFilamentler.ShowEditor();
            Hesapla();
        }

        private void btnSatirSil_Click(object? sender, EventArgs e)
        {
            if (gridViewFilamentler.GetFocusedRow() is BaskiFormSatiri satir)
            {
                gridViewFilamentler.CloseEditor();
                _satirlar.Remove(satir);
                Hesapla();
            }
        }

        /// <summary>Makara seçilince satırı hemen yaz ki sonuç anında güncellensin.</summary>
        private void repoMakara_EditValueChanged(object? sender, EventArgs e)
        {
            gridViewFilamentler.PostEditor();
        }

        private void gridViewFilamentler_CellValueChanged(object? sender, CellValueChangedEventArgs e)
        {
            if (e.Column == colGram && gridViewFilamentler.GetRow(e.RowHandle) is BaskiFormSatiri satir)
                satir.Gram = Math.Clamp(Math.Round(satir.Gram, 2), 0, BaskiService.EnFazlaGram);
            Hesapla();
        }

        // ---------------------------------------------------------------
        // Hesap
        // ---------------------------------------------------------------

        /// <summary>Her satırın yeter/yetmez sonucunu, alttaki sonuç bandını ve Kaydet düğmesini günceller.</summary>
        private void Hesapla()
        {
            var kalanlar = _makaralar.ToDictionary(k => k.Key, k => k.Value.RemainingWeight);
            Dictionary<int, MakaraYeterliligi> sonuclar = BaskiService.Yeterlilik(
                _satirlar.Select(s => (s.MakaraId, s.Gram)), kalanlar, _pay);

            foreach (BaskiFormSatiri s in _satirlar)
            {
                if (s.MakaraId is int id && sonuclar.TryGetValue(id, out MakaraYeterliligi? y))
                {
                    s.Kalan = y.Kalan;
                    s.Durum = y.Durum;
                    s.Eksik = y.Eksik;
                }
                else
                {
                    s.Kalan = null;
                    s.Durum = YeterlilikDurumu.MakaraSecilmedi;
                    s.Eksik = 0;
                }
            }
            gridViewFilamentler.LayoutChanged();

            SonucBandiniYaz(sonuclar);
            KaydetDurumunuGuncelle();
        }

        private void SonucBandiniYaz(Dictionary<int, MakaraYeterliligi> sonuclar)
        {
            double toplam = _satirlar.Sum(s => s.Gram);
            string pay = $"güvenlik payı %{_pay:0.#}";
            YeterlilikDurumu genel = BaskiService.GenelDurum(_satirlar.Select(s => s.Durum));

            string baslik, ayrinti;
            Color zemin, yazi;
            if (_satirlar.Count == 0)
            {
                baslik = "Dosya seç ya da filament ekle";
                ayrinti = $"Sonuç burada görünecek ({pay}).";
                zemin = Tema.AcikZemin;
                yazi = Tema.KoyuYazi;
            }
            else if (genel == YeterlilikDurumu.Yetmez)
            {
                var yetmeyenler = sonuclar.Values.Where(y => y.Durum == YeterlilikDurumu.Yetmez).ToList();
                baslik = yetmeyenler.Count == 1 ? "Yetmez: 1 makarada filament eksik" : $"Yetmez: {yetmeyenler.Count} makarada filament eksik";
                ayrinti = string.Join("   ", yetmeyenler.Select(y => $"{MakaraAdi(y.MakaraId)}: {y.Eksik:0.#} g eksik"));
                zemin = Tema.UyariAcik;
                yazi = Tema.Uyari;
            }
            else if (genel == YeterlilikDurumu.MakaraSecilmedi)
            {
                int secilmeyen = _satirlar.Count(s => s.MakaraId == null);
                baslik = "Makara seç";
                ayrinti = $"{secilmeyen} filament için makara seçilmedi. Tabloda \"Makara\" hücresine tıkla.";
                zemin = Tema.VurguAcik;
                yazi = Tema.VurguKoyu;
            }
            else if (genel == YeterlilikDurumu.Sinirda)
            {
                var sinirdakiler = sonuclar.Values.Where(y => y.Durum == YeterlilikDurumu.Sinirda).ToList();
                baslik = "Sınırda: filament yetiyor ama güvenlik payı kalmıyor";
                ayrinti = string.Join("   ", sinirdakiler.Select(y => $"{MakaraAdi(y.MakaraId)}: {y.Kalan:0.#} g var, payla {y.PayliGereken:0.#} g isteniyor"));
                zemin = Tema.SinirdaAcik;
                yazi = Tema.Sinirda;
            }
            else
            {
                baslik = "Yeter: makaralarda yeterli filament var";
                ayrinti = $"Toplam {toplam:0.##} g gerekiyor, {pay} dahil her makarada yeterince var.";
                zemin = Tema.BasariAcik;
                yazi = Tema.BasariKoyu;
            }

            pnlSonuc.Appearance.BackColor = zemin;
            lblSonucBaslik.Text = baslik;
            lblSonucBaslik.Appearance.ForeColor = yazi;
            lblSonucBaslik.Appearance.Options.UseForeColor = true;
            lblSonucAyrinti.Text = ayrinti;
            lblSonucAyrinti.ToolTip = ayrinti;
            lnkPayAyari.Text = $"Güvenlik payı %{_pay:0.#} · değiştir";
        }

        private string MakaraAdi(int id) =>
            _makaralar.TryGetValue(id, out Spool? m) ? $"{m.DisplayName} ({m.ColorLabel})" : "#" + id;

        private void lnkPayAyari_Click(object? sender, EventArgs e)
        {
            using var pencere = new AyarlarForm(_ayarlar);
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;
            _pay = _ayarlar.GuvenlikPayi();
            Hesapla();
        }

        // ---------------------------------------------------------------
        // Kaydet
        // ---------------------------------------------------------------

        private string SeciliDurum() => cmbDurum.SelectedIndex switch
        {
            1 => PrintJob.Basarisiz,
            2 => PrintJob.IptalEdildi,
            _ => PrintJob.Tamamlandi
        };

        private void cmbDurum_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool tamamlandi = cmbDurum.SelectedIndex <= 0;
            spnOran.Enabled = !tamamlandi;
            if (tamamlandi)
                spnOran.Value = 100;
            KaydetDurumunuGuncelle();
        }

        /// <summary>
        /// Yapay zekadan makara önerisi: listedeki filamentler (tür, renk, gram), seçili makaralar, güvenlik payı
        /// ve tüm makaralar gönderilir; öneri ayrı pencerede gösterilir. Seçimi değiştirmez, kullanıcı karar verir.
        /// </summary>
        private void btnOneri_Click(object? sender, EventArgs e)
        {
            gridViewFilamentler.CloseEditor();
            List<OneriFilamenti> filamentler = _satirlar
                .Where(s => s.Gram > 0)
                .Select((s, i) => new OneriFilamenti(s.FilamentNo > 0 ? s.FilamentNo : i + 1, s.Tur, s.RenkKodu, s.Gram, s.MakaraId))
                .ToList();
            if (filamentler.Count == 0)
            {
                XtraMessageBox.Show(this, "Öneri için önce bir baskı dosyası seç ya da gramını yazdığın bir filament satırı ekle.",
                    "Makara önerisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var gorev = new MakaraOnerisiGorevi(txtModel.Text, filamentler, _makaralar.Values, _pay);
            using var pencere = new YapayZekaYanitForm(gorev, () => new YapayZekaAyarService().SaglayiciOlustur());
            pencere.ShowDialog(this);
        }

        private void spnOran_EditValueChanged(object? sender, EventArgs e) => KaydetDurumunuGuncelle();

        private void txtModel_EditValueChanged(object? sender, EventArgs e) => KaydetDurumunuGuncelle();

        private YeniBaski FormdakiKayit()
        {
            double oran = cmbDurum.SelectedIndex <= 0 ? 1 : (double)spnOran.Value / 100.0;
            return new YeniBaski
            {
                ModelAdi = txtModel.Text.Trim(),
                DosyaAdi = _dosya?.DosyaAdi ?? string.Empty,
                DosyaYolu = _dosya?.Yol ?? string.Empty,
                PlakaNo = _plaka?.No ?? 0,
                TahminiSaniye = _plaka?.TahminiSaniye ?? 0,
                Durum = SeciliDurum(),
                Filamentler = _satirlar.Select(s => new BaskiFilamentGirdisi
                {
                    MakaraId = s.MakaraId ?? 0,
                    FilamentNo = s.FilamentNo,
                    Tur = s.Tur,
                    RenkKodu = s.RenkKodu,
                    TahminiGram = s.Gram,
                    KullanilanGram = Math.Round(s.Gram * oran, 2, MidpointRounding.AwayFromZero)
                }).ToList()
            };
        }

        private void KaydetDurumunuGuncelle()
        {
            string? hata = BaskiService.KayitHatasi(FormdakiKayit());
            btnKaydet.Enabled = hata == null;
            if (hata == null)
            {
                lblKayitMesaji.Text = "Kaydedince harcanan gramlar makaralardan düşülür; kaydı silersen geri eklenir.";
                lblKayitMesaji.Appearance.ForeColor = Tema.GriYazi;
            }
            else
            {
                lblKayitMesaji.Text = "Kaydetmek için: " + hata;
                lblKayitMesaji.Appearance.ForeColor = Tema.VurguKoyu;
            }
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            gridViewFilamentler.CloseEditor();
            gridViewFilamentler.UpdateCurrentRow();

            YeniBaski kayit = FormdakiKayit();
            string? hata = BaskiService.KayitHatasi(kayit);
            if (hata != null)
            {
                XtraMessageBox.Show(this, hata, "Kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double dusulecek = kayit.Filamentler.Sum(f => f.KullanilanGram);
            string soru = $"\"{kayit.ModelAdi}\" baskısı \"{cmbDurum.Text}\" olarak kaydedilsin mi?\n\n" +
                          $"Makaralardan toplam {dusulecek:0.##} g düşülecek.";
            if (XtraMessageBox.Show(this, soru, "Baskıyı kaydet", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            BaskiKayitSonucu sonuc;
            try
            {
                sonuc = _baskiServisi.BaskiKaydet(kayit);
            }
            catch (Exception ex)
            {
                HataGoster("Baskı kaydedilemedi", ex);
                return;
            }

            var notlar = new List<string>();
            if (sonuc.Yetmeyenler.Count > 0)
                notlar.Add("Harcanan gram bu makaralarda kalandan fazlaydı, 0 g'a indi:\n• " + string.Join("\n• ", sonuc.Yetmeyenler));
            if (sonuc.AzKalanlar.Count > 0)
                notlar.Add($"Bu makaralar {Spool.AzKalanSiniriGram:0} g'ın altına indi:\n• " + string.Join("\n• ", sonuc.AzKalanlar));
            if (notlar.Count > 0)
                XtraMessageBox.Show(this, "Baskı kaydedildi.\n\n" + string.Join("\n\n", notlar), "Baskı kaydedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        // ---------------------------------------------------------------
        // Çizim
        // ---------------------------------------------------------------

        private void gridViewFilamentler_CalcRowHeight(object? sender, RowHeightEventArgs e) => e.RowHeight = S(36);

        private void gridViewFilamentler_CustomDrawCell(object? sender, RowCellCustomDrawEventArgs e)
        {
            if (e.Column != colRenk && e.Column != colSonuc)
                return;
            if (gridViewFilamentler.GetRow(e.RowHandle) is not BaskiFormSatiri s)
                return;

            e.Appearance.FillRectangle(e.Cache, e.Bounds);
            Rectangle b = e.Bounds;

            if (e.Column == colRenk)
            {
                // Dosyadaki renk; elle eklenen satırda seçilen makaranın rengi.
                string kod = s.RenkKodu.Length > 0 ? s.RenkKodu
                    : s.MakaraId is int id && _makaralar.TryGetValue(id, out Spool? m) ? m.ColorHex
                    : string.Empty;
                int d = S(16);
                var nokta = new Rectangle(b.X + (b.Width - d) / 2, b.Y + (b.Height - d) / 2, d, d);
                if (kod.Length == 0)
                {
                    e.Cache.DrawEllipse(e.Cache.GetPen(Tema.Kenar), nokta);
                }
                else
                {
                    Color renk = Tema.RenkCevir(kod);
                    e.Cache.FillEllipse(renk, nokta);
                    if (Tema.AcikRenkMi(renk))
                        e.Cache.DrawEllipse(e.Cache.GetPen(Tema.Kenar), nokta);
                }
            }
            else
            {
                (string metin, Color yazi, Color zemin) = s.Durum switch
                {
                    YeterlilikDurumu.Yeter => ("Yeter", Tema.BasariKoyu, Tema.BasariAcik),
                    YeterlilikDurumu.Sinirda => ("Sınırda", Tema.Sinirda, Tema.SinirdaAcik),
                    YeterlilikDurumu.Yetmez => ($"{s.Eksik:0.#} g eksik", Tema.Uyari, Tema.UyariAcik),
                    _ => ("Makara seç", Tema.GriYazi, Tema.CubukZemini)
                };
                int w = (int)Math.Ceiling(e.Cache.CalcTextSize(metin, Tema.Kucuk).Width) + S(18);
                int h = S(22);
                var etiket = new Rectangle(b.X + S(4), b.Y + (b.Height - h) / 2, Math.Min(w, b.Width - S(8)), h);
                e.Cache.FillRoundedRectangle(zemin, etiket, new CornerRadius(h / 2));
                e.Cache.DrawString(metin, Tema.Kucuk, yazi, etiket, Tema.Ortali);
            }
            e.Handled = true;
        }

        private void gridViewFilamentler_CustomDrawEmptyForeground(object? sender, CustomDrawEventArgs e)
        {
            if (gridViewFilamentler.RowCount > 0)
                return;
            e.Cache.DrawString(
                "Henüz filament yok.\nYukarıdan .gcode.3mf dosyası seç ya da \"Filament ekle\" ile elle ekle.",
                BosFont, Tema.GriYazi, e.Bounds, Tema.Ortali);
        }

        private void HataGoster(string baslik, Exception ex)
        {
            string ayrinti = ex.InnerException?.Message ?? ex.Message;
            XtraMessageBox.Show(this, $"{baslik}.\n\n{ayrinti}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>"Yetecek mi?" penceresinde bir satır: dosyadaki (ya da elle eklenen) bir filament.</summary>
    public class BaskiFormSatiri
    {
        public int FilamentNo { get; set; }                 // dosyadaki sıra; elle eklenende 0
        public string Tur { get; set; } = string.Empty;
        public string RenkKodu { get; set; } = string.Empty; // dosyadaki renk; elle eklenende boş
        public int? MakaraId { get; set; }
        public double Gram { get; set; }                     // gereken (slicer tahmini)

        // Hesaplananlar
        public double? Kalan { get; set; }
        public YeterlilikDurumu Durum { get; set; } = YeterlilikDurumu.MakaraSecilmedi;
        public double Eksik { get; set; }

        public string DosyaEtiketi => FilamentNo > 0 ? $"{FilamentNo} · {Tur}" : "Elle eklendi";
    }
}
