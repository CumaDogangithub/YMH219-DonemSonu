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
        private const int HazirRenkSayisi = 20;

        // Özel çizimli kontroller kodla oluşturulur (Visual Studio tasarımcısı bunları silebiliyor).
        private readonly MakaraOnizleme onizleme = new() { BosMetin = string.Empty, Dock = DockStyle.Fill };
        private readonly HexRenkSecici renkSecici = new() { Dock = DockStyle.Fill };

        private string? _seciliRenk;                                   // #RRGGBB ya da null
        private Dictionary<string, Spool> _amsDolulugu = new();         // dolu AMS yuvaları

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
        /// <param name="konum">Yeni makarada başlangıçta seçili konum (ör. "AMS'den oku"dan gelince "A2").</param>
        public FilamentEkleForm(SpoolService servis, Spool? kaynak, bool duzenleme, string? konum = null)
        {
            InitializeComponent();
            _servis = servis;
            _kaynak = kaynak;
            _duzenleme = duzenleme && kaynak != null;

            pnlOnizlemeYeri.Controls.Add(onizleme);
            popRenkPaneli.Controls.Add(renkSecici);
            renkSecici.RenkDegisti += (_, _) => RenkAyarla(renkSecici.RenkKodu);
            // Seçici kapandıktan sonra renk kutusunu güncelle (kapanış tamamlansın diye BeginInvoke).
            popRenk.Closed += (_, _) => BeginInvoke(RenkKutusunuGuncelle);
            txtNot.Properties.MaxLength = SpoolService.NotUzunlugu;
            spnAdet.Properties.MaxValue = SpoolService.EnFazlaRulo;

            // Seçim kutularının sağına "+" düğmesi: listede yoksa yeni marka / malzeme eklenir.
            ArtiDugmesiEkle(cmbMarka, "Listede yoksa yeni marka ekle");
            ArtiDugmesiEkle(cmbMalzeme, "Listede yoksa yeni malzeme ekle");
            btnKaydet.ImageOptions.Image = Tema.Simge(Tema.SimgeOnay, Color.White, S(16));
            MarkalariDoldur();
            AmsYuvalariniDoldur();

            if (kaynak != null)
            {
                cmbMarka.EditValue = kaynak.Brand;
                MalzemeleriDoldur();
                cmbMalzeme.EditValue = kaynak.Material;

                if (SpoolService.RenkKoduGecerliMi(kaynak.ColorHex))
                    RenkAyarla(kaynak.ColorHex);
                txtRenkAdi.EditValue = kaynak.Color;
                _otomatikRenkAdi = FilamentKatalogu.RenkAdiniBul(kaynak.ColorHex);

                spnToplam.Value = Sinirla(kaynak.InitialWeight);
                // "Aynısından ekle"de yeni makara dolu gelir; düzenlemede mevcut gram korunur.
                spnKalan.Value = _duzenleme ? Sinirla(kaynak.RemainingWeight) : spnToplam.Value;

                if (_duzenleme)
                {
                    txtNot.EditValue = kaynak.Note;
                    KonumuGoster(kaynak.Slot);
                }
            }
            else
            {
                MalzemeleriDoldur();
            }

            if (!_duzenleme && konum != null)
                KonumuGoster(konum);

            _oncekiToplam = spnToplam.Value;
            KaydiriciyiEsitle();

            if (_duzenleme)
            {
                Text = "Makarayı Düzenle";
                lblBaslik.Text = $"Makarayı düzenle  #{kaynak!.Id}";
                btnKaydet.Text = "Kaydet";
                lblAdet.Visible = false;
                spnAdet.Visible = false;
                // Adet gizlenince Not alanı satırın tamamını kullansın.
                txtNot.Width = txtNot.Right - spnAdet.Left;
                txtNot.Left = spnAdet.Left;
                lblNot.Left = lblAdet.Left;
            }
            else if (konum != null && YaziciKonumu.AmsMi(konum))
            {
                Text = "Yuvaya Makara Ekle";
                lblBaslik.Text = $"{YaziciKonumu.KisaAd(konum)} yuvası için yeni makara";
            }
            else if (kaynak != null)
            {
                Text = "Aynısından Ekle";
                lblBaslik.Text = "Aynısından yeni makara";
            }

            _yukleniyor = false;
            Yenile();
        }

        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private static decimal Sinirla(double gram) => (decimal)Math.Clamp(Math.Round(gram, 1), 0, 10000);

        /// <summary>Önizlemeyi, Kaydet düğmesini ve alttaki "eksik / hazır" yazısını günceller.</summary>
        private void Yenile()
        {
            if (_yukleniyor) return;
            onizleme.Makara = FormdakiMakara();

            string? hata = Hata();
            btnKaydet.Enabled = hata == null;
            string hazir = "Kaydetmeye hazır.";
            if (hata == null && YuvadakiBaskaMakara() is Spool yuvadaki)
                hazir += $"  {YaziciKonumu.KisaAd(yuvadaki.Slot)} yuvasındaki {yuvadaki.DisplayName} ({yuvadaki.ColorLabel}) rafa alınacak.";
            lblDurumMesaji.Text = hata == null ? hazir : "Eksik: " + hata;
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
            Yenile();
        }

        private void cmbMalzeme_EditValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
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

        private string? SeciliRenkKodu() => _seciliRenk;

        /// <summary>
        /// Seçili rengi ayarlar: renk kutusundaki kare + kod, otomatik renk adı ve önizleme.
        /// Hex seçicide renk değiştikçe çağrılır.
        /// </summary>
        private void RenkAyarla(string? kod)
        {
            kod = SpoolService.RenkKoduGecerliMi(kod) ? kod!.ToUpperInvariant() : null;
            if (kod == _seciliRenk)
                return;
            _seciliRenk = kod;

            // DevExpress, açılır pencere açıkken renk kutusunun bir özelliği (Properties) değişirse
            // pencereyi hemen kapatır. Bu yüzden seçici açıkken kutuya dokunulmaz; kutudaki kare
            // ve kod, pencere kapanınca (popRenk.Closed) güncellenir.
            if (!popRenk.IsPopupOpen)
                RenkKutusunuGuncelle();

            // Renk adı boşsa ya da önceki renkten otomatik geldiyse, yeni rengin adını yaz.
            string yeniAd = kod == null ? string.Empty : FilamentKatalogu.RenkAdiniBul(kod);
            string mevcutAd = txtRenkAdi.Text.Trim();
            if (mevcutAd.Length == 0 || mevcutAd == _otomatikRenkAdi)
                txtRenkAdi.EditValue = yeniAd;
            _otomatikRenkAdi = yeniAd;

            Yenile();
        }

        /// <summary>Renk kutusundaki kodu ve renk karesini seçili renge göre yazar.</summary>
        private void RenkKutusunuGuncelle()
        {
            popRenk.EditValue = _seciliRenk;
            popRenk.Properties.ContextImageOptions.Image =
                _seciliRenk == null ? null : Tema.RenkKaresi(Tema.RenkCevir(_seciliRenk), S(16));
        }

        /// <summary>Renk kutusuna tıklanınca: seçiciyi mevcut renk ve hazır renklerle hazırla.</summary>
        private void popRenk_QueryPopUp(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            renkSecici.HazirRenkleriAyarla(HazirRenkler());
            renkSecici.RenkKodu = _seciliRenk;
        }

        private void popRenk_QueryDisplayText(object sender, QueryDisplayTextEventArgs e)
        {
            e.DisplayText = _seciliRenk ?? string.Empty;
        }

        private void popRenk_QueryResultValue(object sender, QueryResultValueEventArgs e)
        {
            e.Value = _seciliRenk;
        }

        /// <summary>Önce bu marka + malzemeyle daha önce kullandığın renkler, sonra hazır renkler.</summary>
        private List<(string Kod, string Ad)> HazirRenkler()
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

            return renkler
                .GroupBy(r => r.Kod, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .Take(HazirRenkSayisi)
                .ToList();
        }

        // ---------------------------------------------------------------
        // Konum: Rafta / Harici / AMS yuvası
        // ---------------------------------------------------------------

        /// <summary>AMS yuvaları listesi: "A2 · Sunlu PETG (Açık Mavi)" gibi doluluğu da gösterir.</summary>
        private void AmsYuvalariniDoldur()
        {
            try
            {
                _amsDolulugu = _servis.AmsDolulugu();
            }
            catch
            {
                _amsDolulugu = new Dictionary<string, Spool>();
            }

            cmbAmsYuvasi.Properties.Items.BeginUpdate();
            try
            {
                cmbAmsYuvasi.Properties.Items.Clear();
                foreach (string yuva in YaziciKonumu.AmsYuvalari)
                {
                    string aciklama = yuva + "  ·  boş";
                    if (_amsDolulugu.TryGetValue(yuva, out Spool? dolu))
                        aciklama = _duzenleme && dolu.Id == _kaynak!.Id
                            ? yuva + "  ·  bu makara"
                            : $"{yuva}  ·  {dolu.DisplayName} ({dolu.ColorLabel})";
                    cmbAmsYuvasi.Properties.Items.Add(new ImageComboBoxItem(aciklama, yuva));
                }
            }
            finally
            {
                cmbAmsYuvasi.Properties.Items.EndUpdate();
            }
        }

        private void KonumuGoster(string? konum)
        {
            konum = YaziciKonumu.Duzenle(konum);
            if (YaziciKonumu.AmsMi(konum))
            {
                btnKonumAms.Checked = true;
                cmbAmsYuvasi.EditValue = konum;
            }
            else if (konum == YaziciKonumu.Harici)
            {
                btnKonumHarici.Checked = true;
            }
            else
            {
                btnKonumRaf.Checked = true;
            }
            cmbAmsYuvasi.Enabled = btnKonumAms.Checked;
        }

        private void konum_CheckedChanged(object? sender, EventArgs e)
        {
            // Grup düğmelerinde biri seçilince diğeri de "seçimi kalktı" diye tetiklenir; yalnız seçileni işle.
            if (sender is CheckButton { Checked: false })
                return;

            cmbAmsYuvasi.Enabled = btnKonumAms.Checked;
            if (btnKonumAms.Checked && cmbAmsYuvasi.EditValue == null)
            {
                // İlk boş yuvayı öner.
                string? bos = YaziciKonumu.AmsYuvalari.FirstOrDefault(y => !_amsDolulugu.ContainsKey(y));
                cmbAmsYuvasi.EditValue = bos ?? YaziciKonumu.AmsYuvalari.First();
            }
            Yenile();
        }

        private string SeciliKonum()
        {
            if (btnKonumHarici.Checked) return YaziciKonumu.Harici;
            if (btnKonumAms.Checked) return cmbAmsYuvasi.EditValue as string ?? "?";
            return YaziciKonumu.Raf;
        }

        /// <summary>Seçilen AMS yuvasında başka bir makara varsa o makara (kaydedince rafa alınacak).</summary>
        private Spool? YuvadakiBaskaMakara()
        {
            string konum = SeciliKonum();
            if (!YaziciKonumu.AmsMi(konum) || !_amsDolulugu.TryGetValue(konum, out Spool? dolu))
                return null;
            return _duzenleme && dolu.Id == _kaynak!.Id ? null : dolu;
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
            Slot = SeciliKonum(),
            IsLoaded = SeciliKonum() != YaziciKonumu.Raf,
            IsActive = true,
            CreatedAt = _duzenleme ? _kaynak!.CreatedAt : DateTime.Now
        };

        private string? Hata()
        {
            if (btnKonumAms.Checked && cmbAmsYuvasi.EditValue == null)
                return "AMS yuvası seçilmedi.";
            return SpoolService.DogrulamaHatasi(FormdakiMakara());
        }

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
