using System.Diagnostics;
using System.IO;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Menu;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using FilamentDeposu.Data;
using FilamentDeposu.Forms;
using FilamentDeposu.Models;
using FilamentDeposu.Services;

namespace FilamentDeposu
{
    /// <summary>
    /// Ana ekran: üstte özet kartları, ortada makara listesi, sağda seçili makaranın detayı.
    /// </summary>
    public partial class Form1 : XtraForm
    {
        private enum ListeSuzgeci { Tumu, AzKalan, Yazicida }

        private const string TumMalzemeler = "Tüm malzemeler";

        // Özel çizimli kontroller kodla oluşturulur; Visual Studio tasarımcısı bunları
        // tanımadığı için Designer dosyasına konursa siliyor.
        private readonly OzetKarti kartMakaralar = new() { Baslik = "Makaralar", Simge = Tema.SimgeKutuphane };
        private readonly OzetKarti kartToplam = new() { Baslik = "Toplam filament", Simge = "kg", Secilebilir = false, Cursor = Cursors.Default };
        private readonly OzetKarti kartAzKalan = new() { Baslik = "Az kalan", Simge = Tema.SimgeUyari };
        private readonly OzetKarti kartYazicida = new() { Baslik = "Yazıcıda", Simge = Tema.SimgeYazici };
        private readonly MakaraOnizleme onizleme = new() { Cerceve = false };
        private readonly YaziciSeridi seritYazici = new();

        // Excel'e aktarırken "Konum" sütunu (ekranda gizli; Designer'a dokunmamak için kodla eklenir).
        private readonly GridColumn colXKonum = new() { Caption = "Konum", FieldName = "KonumKisa", Name = "colXKonum" };

        private readonly SpoolService _makaraServisi = new();
        private readonly BaskiService _baskiServisi = new();
        private readonly YaziciAyarService _yaziciAyarlari = new();
        private readonly YaziciBaglantisi _yazici = new();
        private readonly OtomatikBaskiTakibi _otomatikKayit;
        private readonly OtomatikMakaraEkleme _otomatikEkleme;
        // Eklenmeyi bekleyen filament varken aralıklarla yeniden bakılır (yazıcı o sırada rapor göndermeyebilir).
        private readonly System.Windows.Forms.Timer _eklemeSaati = new() { Interval = 3000 };
        private bool _otomatikEklemeAcik = true;
        private readonly AlertControl _bildirim = new() { AutoFormDelay = 10000, AutoHeight = true };
        private Image? _bildirimLogosu;
        // Sistem tepsisi: pencere kapatılınca uygulama burada çalışmaya devam eder; Windows bildirimleri de buradan çıkar.
        private readonly NotifyIcon _tepsiSimgesi = new() { Text = "Filament Deposu" };
        private readonly ContextMenuStrip _tepsiMenusu = new();
        private Icon? _tepsiLogosu;
        private bool _tepsideBasla;   // Windows açılınca: ilk gösterimde pencere açılmaz
        private bool _hazirlandi;     // veritabanı ve yazıcı bağlantısı bir kez hazırlanır
        private bool _cikiliyor;      // tepsideki "Çıkış": pencere kapanınca uygulama da kapanır
        private YaziciDurumu _yaziciDurumu = YaziciDurumu.Ayarlanmadi();
        private List<Spool> _tumMakaralar = new();
        private ListeSuzgeci _suzgec = ListeSuzgeci.Tumu;
        private bool _malzemelerDolduruluyor;

        public Form1() : this(tepsideBasla: false)
        {
        }

        /// <param name="tepsideBasla">Windows açılınca: pencere açılmadan sistem tepsisinde başla.</param>
        public Form1(bool tepsideBasla)
        {
            InitializeComponent();
            _tepsideBasla = tepsideBasla;
            _otomatikKayit = new OtomatikBaskiTakibi(_baskiServisi, _makaraServisi, BaskiArsivi.IndirAsync);
            _otomatikKayit.Bildirim += (_, bildirim) => BaskiBildirimiGoster(bildirim);
            _otomatikEkleme = new OtomatikMakaraEkleme(_makaraServisi);
            _eklemeSaati.Tick += (_, _) => EksikMakaralariEkle();
            OzelKontrolleriEkle();
            GorunumuAyarla();
            TepsiSimgesiniHazirla();
        }

        private void OzelKontrolleriEkle()
        {
            OzetKarti[] kartlar = { kartMakaralar, kartToplam, kartAzKalan, kartYazicida };
            for (int i = 0; i < kartlar.Length; i++)
            {
                kartlar[i].Dock = DockStyle.Fill;
                kartlar[i].Margin = new Padding(0, 0, i < kartlar.Length - 1 ? S(12) : 0, 0);
                tlpOzet.Controls.Add(kartlar[i], i, 0);
            }
            kartMakaralar.Click += ozetKarti_Click;
            kartAzKalan.Click += ozetKarti_Click;
            kartYazicida.Click += ozetKarti_Click;

            onizleme.Dock = DockStyle.Fill;
            pnlOnizlemeYeri.Controls.Add(onizleme);

            seritYazici.Dock = DockStyle.Fill;
            pnlYaziciYeri.Controls.Add(seritYazici);
            seritYazici.Click += (_, _) => AyarlariAc();
            seritYazici.AmsTiklandi += (_, _) => AmsOku();
            _yazici.DurumDegisti += (_, durum) =>
            {
                if (IsDisposed)
                    return;
                _yaziciDurumu = durum;
                seritYazici.Durum = durum;
                AmsFarklariniGoster();
                EksikMakaralariEkle();   // baskı takibinden önce: yeni takılan makara baskıyla eşleşebilsin
                BaskiyiTakipEt(durum);
            };

            colXKonum.OptionsColumn.ShowInCustomizationForm = false;
            gridViewMakaralar.Columns.Add(colXKonum);
        }

        private void GorunumuAyarla()
        {
            // Logo ve pencere simgesi
            lblUygulama.ImageOptions.Image = Tema.Logo(S(34));
            IconOptions.Image = Tema.Logo(32);

            // Düğme simgeleri
            DugmeSimgesi(btnYeniMakara, Tema.SimgeEkle, Color.White);
            DugmeSimgesi(btnYenile, Tema.SimgeYenile, Tema.GriYazi);
            DugmeSimgesi(btnDisaAktar, Tema.SimgeIndir, Tema.GriYazi);
            DugmeSimgesi(btnGecmis, Tema.SimgeGecmis, Tema.GriYazi);
            DugmeSimgesi(btnRaporlar, Tema.SimgeGrafik, Tema.GriYazi);
            DugmeSimgesi(btnAsistan, Tema.SimgeAsistan, Tema.VurguKoyu);
            DugmeSimgesi(btnYetecekMi, Tema.SimgeHesap, Tema.VurguKoyu);
            DugmeSimgesi(btnAyarlar, Tema.SimgeAyarlar, Tema.GriYazi);
            DugmeSimgesi(btnDuzenle, Tema.SimgeDuzenle, Tema.KoyuYazi);
            DugmeSimgesi(btnYaziciDegistir, Tema.SimgeYazici, Tema.KoyuYazi);
            DugmeSimgesi(btnAyniEkle, Tema.SimgeKopyala, Tema.KoyuYazi);
            DugmeSimgesi(btnSil, Tema.SimgeSil, Tema.Uyari);

            // Listeler: başlıklar gri, fareyle üstüne gelinen ve seçili satır açık turuncu
            foreach (GridView liste in new[] { gridViewMakaralar, gridViewSonBaskilar })
            {
                liste.OptionsDetail.EnableMasterViewMode = false;   // satır başında "+" (alt tablo) çıkmasın
                liste.Appearance.HeaderPanel.Font = Tema.BolumBasligi;
                liste.Appearance.HeaderPanel.ForeColor = Tema.GriYazi;
                liste.Appearance.HeaderPanel.Options.UseFont = true;
                liste.Appearance.HeaderPanel.Options.UseForeColor = true;
                liste.Appearance.HorzLine.BackColor = Tema.Kenar;
                liste.Appearance.HorzLine.Options.UseBackColor = true;

                liste.OptionsSelection.EnableAppearanceHotTrackedRow = DevExpress.Utils.DefaultBoolean.True;
                liste.Appearance.HotTrackedRow.BackColor = Tema.SatirUstunde;
                liste.Appearance.HotTrackedRow.Options.UseBackColor = true;

                foreach (var gorunum in new[] { liste.Appearance.FocusedRow, liste.Appearance.SelectedRow, liste.Appearance.HideSelectionRow })
                {
                    gorunum.BackColor = Tema.SatirSecili;
                    gorunum.ForeColor = Tema.KoyuYazi;
                    gorunum.Options.UseBackColor = true;
                    gorunum.Options.UseForeColor = true;
                }
            }
        }

        private void DugmeSimgesi(SimpleButton dugme, string simge, Color renk)
        {
            dugme.ImageOptions.Image = Tema.Simge(simge, renk, S(16));
        }

        private void Form1_Load(object sender, EventArgs e) => Hazirla();

        /// <summary>Veritabanını açar, makaraları yükler ve yazıcıya bağlanır (bir kez).</summary>
        private void Hazirla()
        {
            if (_hazirlandi)
                return;
            _hazirlandi = true;
            try
            {
                _makaraServisi.VeritabaniniHazirla();
                MakaralariYukle();
                OtomatikEklemeAyariniOku();
            }
            catch (Exception ex)
            {
                HataGoster("Veritabanı açılamadı", ex);
                return;
            }
            YaziciyaBaglan();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _eklemeSaati.Dispose();
            _yazici.Dispose();
            _bildirim.Dispose();
            _tepsiSimgesi.Dispose();   // simge tepsiden kalkar
            _tepsiMenusu.Dispose();
            _tepsiLogosu?.Dispose();
            base.OnFormClosed(e);
        }

        // ===============================================================
        // Sistem tepsisi: kapatınca tepside çalışma, Windows açılınca başlama
        // ===============================================================

        private void TepsiSimgesiniHazirla()
        {
            _tepsiLogosu = Tema.LogoSimgesi(32);
            _tepsiSimgesi.Icon = _tepsiLogosu;

            var ac = new ToolStripMenuItem("Filament Deposu'yu aç", null, (_, _) => PencereyiGoster());
            ac.Font = new Font(ac.Font, FontStyle.Bold);
            _tepsiMenusu.Items.Add(ac);
            _tepsiMenusu.Items.Add(new ToolStripSeparator());
            _tepsiMenusu.Items.Add("Çıkış", null, (_, _) => UygulamadanCik());
            _tepsiSimgesi.ContextMenuStrip = _tepsiMenusu;

            _tepsiSimgesi.MouseClick += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    PencereyiGoster();
            };
            _tepsiSimgesi.BalloonTipClicked += (_, _) => PencereyiGoster();
            _tepsiSimgesi.Visible = true;
        }

        /// <summary>
        /// Windows açılınca (--tepside) ilk gösterimde pencere açılmaz: veritabanı ve yazıcı bağlantısı hazırlanır,
        /// uygulama tepside çalışır. Tepsiden açılınca pencere normal gösterilir.
        /// </summary>
        protected override void SetVisibleCore(bool value)
        {
            if (value && _tepsideBasla)
            {
                _tepsideBasla = false;
                if (!IsHandleCreated)
                    CreateHandle();   // bildirimler ve yazıcı durumu pencere tutamacı üzerinden gelir
                Hazirla();
                value = false;
            }
            base.SetVisibleCore(value);
        }

        /// <summary>Kapat düğmesi uygulamayı kapatmaz: pencere gizlenir, uygulama tepside yazıcıyı izlemeye devam eder.</summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && e.CloseReason == CloseReason.UserClosing && !_cikiliyor)
            {
                e.Cancel = true;
                TepsiyeIndir();
            }
        }

        private void TepsiyeIndir()
        {
            Hide();

            // "Tepside çalışıyor" bilgisi yalnızca ilk seferde gösterilir.
            bool goster = true;
            try
            {
                var ayarlar = new AyarService();
                goster = !ayarlar.TepsiBilgisiGosterildi();
                if (goster)
                    ayarlar.TepsiBilgisiGosterildiOlarakIsaretle();
            }
            catch (Exception)
            {
                // Veritabanına yazılamadıysa bilgi her seferinde gösterilir.
            }
            if (goster)
                _tepsiSimgesi.ShowBalloonTip(8000, "Filament Deposu tepside çalışıyor",
                    "Yazıcıyı izlemeye ve baskıları kaydetmeye devam ediyor. Açmak için simgeye tıkla; kapatmak için sağ tıklayıp Çıkış'ı seç.",
                    ToolTipIcon.Info);
        }

        /// <summary>Pencereyi tepsiden ya da simge durumundan açıp öne getirir.</summary>
        private void PencereyiGoster()
        {
            if (IsDisposed)
                return;
            Show();
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            Activate();
        }

        /// <summary>
        /// Uygulama yeniden açılmak istendi (yeni kopya kapanmadan önce haber verdi): pencere açılır.
        /// Arayüz dışındaki bir iş parçacığından çağrılır.
        /// </summary>
        internal void BaskaKopyaAcilmakIstendi()
        {
            try
            {
                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(new Action(PencereyiGoster));
            }
            catch (InvalidOperationException)
            {
                // Pencere tam o anda kapanıyor.
            }
        }

        /// <summary>Tepsideki "Çıkış": uygulama tamamen kapanır, yazıcı izlenmez.</summary>
        private void UygulamadanCik()
        {
            // Açık bir pencere (ör. Ayarlar) varken kapatılmaz; önce o kapatılsın diye pencere öne getirilir.
            if (Application.OpenForms.Cast<Form>().Any(f => f != this && f.Modal))
            {
                PencereyiGoster();
                return;
            }
            _cikiliyor = true;
            Close();
        }

        // ===============================================================
        // Yazıcı bağlantısı (MQTT, yalnızca durum okunur)
        // ===============================================================

        /// <summary>Kayıtlı ayarlarla yazıcıya bağlanır; ayar yoksa şerit "bağlı değil" gösterir.</summary>
        private void YaziciyaBaglan()
        {
            _yazici.Durdur();
            YaziciAyarlari ayarlar;
            try
            {
                ayarlar = _yaziciAyarlari.Getir();
            }
            catch (Exception ex)
            {
                seritYazici.Durum = new YaziciDurumu { Baglanti = BaglantiDurumu.Hata, Mesaj = "Yazıcı ayarları okunamadı: " + (ex.InnerException?.Message ?? ex.Message) };
                return;
            }

            if (ayarlar.ErisimKoduOkunamadi)
            {
                seritYazici.Durum = new YaziciDurumu
                {
                    Baglanti = BaglantiDurumu.Hata,
                    Mesaj = "Kayıtlı erişim kodu bu Windows kullanıcısında çözülemedi. Ayarlar'dan yeniden gir."
                };
                return;
            }

            // Biriken ham durum veritabanının yanına yazılır (yazıcının gönderdiği alanları incelemek için).
            _yazici.HamDurumDosyasi = Path.Combine(Path.GetDirectoryName(AppDbContext.VeritabaniYolu) ?? string.Empty, "yazici_son_durum.json");
            _yazici.Baslat(ayarlar);
        }

        /// <summary>
        /// Yazıcının AMS yuvalarını uygulamadaki makara konumlarıyla karşılaştırır; uyuşmayanlar şeritte
        /// işaretlenir. Yazıcıdan her rapor geldiğinde ve makara listesi değiştiğinde çalışır.
        /// </summary>
        private void AmsFarklariniGoster()
        {
            if (!_yaziciDurumu.VeriVar)
            {
                seritYazici.YuvaNotlari = new Dictionary<string, string>();
                return;
            }

            seritYazici.YuvaNotlari = AmsKarsilastirma.Karsilastir(_yaziciDurumu.Yuvalar, _tumMakaralar)
                .Where(k => k.Sorunlu)
                .ToDictionary(k => k.Konum, k => k.Aciklama);
        }

        /// <summary>
        /// Yazıcıya takılı olup uygulamada karşılığı olmayan filamenti makaralara ekler (bkz.
        /// <see cref="OtomatikMakaraEkleme"/>). Yazıcıdan her rapor geldiğinde ve bekleyen aday varken
        /// zamanlayıcıyla çalışır; ayar "AMS'den oku" penceresinden kapatılabilir.
        /// </summary>
        private void EksikMakaralariEkle()
        {
            if (IsDisposed)
                return;
            if (!_otomatikEklemeAcik)
            {
                _eklemeSaati.Stop();
                return;
            }

            List<Spool> eklenenler;
            try
            {
                eklenenler = _otomatikEkleme.Isle(_yaziciDurumu, _tumMakaralar);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                // Veritabanı hatası: aynı hata her raporda yinelenmesin diye bu oturumda bir daha denenmez.
                _otomatikEklemeAcik = false;
                _eklemeSaati.Stop();
                Debug.WriteLine("Otomatik makara ekleme: " + ex);
                return;
            }

            _eklemeSaati.Enabled = _otomatikEkleme.BekleyenVar;
            if (eklenenler.Count == 0)
                return;

            MakaralariYukle(SeciliMakara()?.Id);
            string liste = string.Join("; ", eklenenler.Select(m =>
                $"{YaziciKonumu.KisaAd(m.Slot)}: {AmsKarsilastirma.MakaraAdi(m)}, {m.RemainingWeight:0.#} g"));
            BaskiBildirimiGoster(new BaskiBildirimi
            {
                Baslik = eklenenler.Count == 1 ? "Yazıcıdaki filament makaralara eklendi" : "Yazıcıdaki filamentler makaralara eklendi",
                Metin = liste + ". Marka ya da gram farklıysa makarayı düzenle."
            });
        }

        /// <summary>
        /// Otomatik baskı kaydı (5.7–5.8): yazıcının her raporunda baskının başlayıp bittiğine bakılır;
        /// başlayınca "Basılıyor" kaydı açılır, bitince gramlar makaralardan düşülür.
        /// </summary>
        private async void BaskiyiTakipEt(YaziciDurumu durum)
        {
            try
            {
                await _otomatikKayit.IsleAsync(durum);
            }
            catch (Exception ex)
            {
                // Takip kendi hatalarını bildirir; buraya düşen beklenmeyen hata uygulamayı kapatmasın.
                Debug.WriteLine("Otomatik baskı kaydı: " + ex);
            }
            if (IsDisposed)
                return;
            seritYazici.KayitNotu = _otomatikKayit.KayitNotu;
            seritYazici.KayitAyrintisi = _otomatikKayit.KayitAyrintisi;
        }

        /// <summary>Kayıt açıldı / baskı bitti / sorun var: köşede kısa bildirim; kayıt değiştiyse liste yenilenir.</summary>
        private void BaskiBildirimiGoster(BaskiBildirimi bildirim)
        {
            if (IsDisposed)
                return;
            if (bildirim.KayitDegisti)
                MakaralariYukle(SeciliMakara()?.Id);
            seritYazici.KayitNotu = _otomatikKayit.KayitNotu;
            seritYazici.KayitAyrintisi = _otomatikKayit.KayitAyrintisi;
            if (bildirim.Sessiz)
                return;
            // Filament uyarısı ve pencere görünmüyorken (tepside, simge durumunda) gelen bildirimler Windows bildirimi olur.
            if (bildirim.WindowsBildirimi || !Visible || WindowState == FormWindowState.Minimized)
            {
                WindowsBildirimiGoster(bildirim.Baslik, bildirim.Metin, bildirim.Uyari ? ToolTipIcon.Warning : ToolTipIcon.Info);
                return;
            }

            Image simge = bildirim.Uyari ? Tema.Simge(Tema.SimgeUyari, Tema.Uyari, 32) : _bildirimLogosu ??= Tema.Logo(32);
            _bildirim.Show(this, bildirim.Baslik, bildirim.Metin, simge);
        }

        /// <summary>
        /// Windows bildirimi gösterir (tepsideki simgeden): bildirim merkezinde kalır, uygulama tepsideyken ya da
        /// simge durumundayken de görünür. Bildirime tıklanınca pencere açılır.
        /// </summary>
        private void WindowsBildirimiGoster(string baslik, string metin, ToolTipIcon simge)
        {
            // Windows başlığı 63, metni 255 karakterle sınırlar; ayrıntılar şeritteki notta.
            _tepsiSimgesi.ShowBalloonTip(15000, Kisalt(baslik, 63), Kisalt(metin.Length > 0 ? metin : baslik, 255), simge);
        }

        private static string Kisalt(string metin, int sinir) =>
            metin.Length <= sinir ? metin : metin[..(sinir - 1)].TrimEnd() + "…";

        /// <summary>"AMS'den oku" penceresi: farkları gösterir, önerileri uygular.</summary>
        private void AmsOku()
        {
            if (!_yaziciDurumu.VeriVar)
            {
                XtraMessageBox.Show(this, "Yazıcıdan henüz AMS bilgisi gelmedi. Yazıcı bağlı mı?", "AMS'den oku",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var pencere = new AmsOkuForm(_makaraServisi, () => _yaziciDurumu);
            pencere.ShowDialog(this);
            if (pencere.DegisiklikYapildi)
                MakaralariYukle(SeciliMakara()?.Id);
            OtomatikEklemeAyariniOku();   // pencerede "kendiliğinden ekle" kutusu değişmiş olabilir
            EksikMakaralariEkle();
        }

        // ===============================================================
        // Yükleme, özet kartları ve süzgeçler
        // ===============================================================

        private void MakaralariYukle(int? odaklanacakId = null)
        {
            _tumMakaralar = _makaraServisi.AktifMakaralariGetir();
            OzetiGuncelle();
            MalzemeKutusunuDoldur();
            ListeyiGuncelle(odaklanacakId);
            AmsFarklariniGoster();
        }

        private void OzetiGuncelle()
        {
            int azKalan = _tumMakaralar.Count(m => m.AzKaldi);
            int yazicida = _tumMakaralar.Count(m => m.IsLoaded);
            double toplamGram = _tumMakaralar.Sum(m => m.RemainingWeight);

            kartMakaralar.Deger = _tumMakaralar.Count.ToString();
            kartMakaralar.Aciklama = "aktif makara";

            kartToplam.Deger = toplamGram >= 1000 ? $"{toplamGram / 1000:0.0#} kg" : $"{toplamGram:0} g";
            kartToplam.Aciklama = "kalan net filament";

            kartAzKalan.Deger = azKalan.ToString();
            kartAzKalan.Aciklama = $"{Spool.AzKalanSiniriGram:0} g altında";
            kartAzKalan.Uyari = azKalan > 0;

            kartYazicida.Deger = yazicida.ToString();
            kartYazicida.Aciklama = "AMS + harici makara";

            kartMakaralar.Secili = _suzgec == ListeSuzgeci.Tumu;
            kartAzKalan.Secili = _suzgec == ListeSuzgeci.AzKalan;
            kartYazicida.Secili = _suzgec == ListeSuzgeci.Yazicida;
        }

        private void ozetKarti_Click(object? sender, EventArgs e)
        {
            _suzgec = sender == kartAzKalan ? ListeSuzgeci.AzKalan
                    : sender == kartYazicida ? ListeSuzgeci.Yazicida
                    : ListeSuzgeci.Tumu;
            OzetiGuncelle();
            ListeyiGuncelle();
        }

        private void MalzemeKutusunuDoldur()
        {
            _malzemelerDolduruluyor = true;
            try
            {
                string? oncekiSecim = cmbMalzemeFiltre.SelectedIndex > 0 ? cmbMalzemeFiltre.Text : null;

                cmbMalzemeFiltre.Properties.Items.BeginUpdate();
                try
                {
                    cmbMalzemeFiltre.Properties.Items.Clear();
                    cmbMalzemeFiltre.Properties.Items.Add(TumMalzemeler);
                    foreach (string malzeme in _tumMakaralar.Select(m => m.Material).Distinct().OrderBy(m => m, StringComparer.CurrentCulture))
                        cmbMalzemeFiltre.Properties.Items.Add(malzeme);
                }
                finally
                {
                    cmbMalzemeFiltre.Properties.Items.EndUpdate();
                }

                int sira = oncekiSecim == null ? 0 : cmbMalzemeFiltre.Properties.Items.IndexOf(oncekiSecim);
                cmbMalzemeFiltre.SelectedIndex = sira < 0 ? 0 : sira;
            }
            finally
            {
                _malzemelerDolduruluyor = false;
            }
        }

        private void cmbMalzemeFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_malzemelerDolduruluyor)
                ListeyiGuncelle();
        }

        /// <summary>Özet kartı + malzeme süzgecine göre listeyi doldurur.</summary>
        private void ListeyiGuncelle(int? odaklanacakId = null)
        {
            odaklanacakId ??= SeciliMakara()?.Id;

            IEnumerable<Spool> liste = _suzgec switch
            {
                ListeSuzgeci.AzKalan => _tumMakaralar.Where(m => m.AzKaldi),
                ListeSuzgeci.Yazicida => _tumMakaralar.Where(m => m.IsLoaded),
                _ => _tumMakaralar
            };

            if (cmbMalzemeFiltre.SelectedIndex > 0)
            {
                string malzeme = cmbMalzemeFiltre.Text;
                liste = liste.Where(m => m.Material == malzeme);
            }

            lblListe.Text = _suzgec switch
            {
                ListeSuzgeci.AzKalan => "Az kalan makaralar",
                ListeSuzgeci.Yazicida => "Yazıcıdaki makaralar",
                _ => "Makaralar"
            };

            gridMakaralar.DataSource = liste.ToList();
            if (odaklanacakId.HasValue)
                SatiraOdaklan(odaklanacakId.Value);
            DetayiGuncelle();
        }

        private void SatiraOdaklan(int makaraId)
        {
            for (int satir = 0; satir < gridViewMakaralar.DataRowCount; satir++)
            {
                if (gridViewMakaralar.GetRow(satir) is Spool makara && makara.Id == makaraId)
                {
                    gridViewMakaralar.ClearSelection();
                    gridViewMakaralar.FocusedRowHandle = satir;
                    gridViewMakaralar.SelectRow(satir);
                    gridViewMakaralar.MakeRowVisible(satir);
                    return;
                }
            }
        }

        private void btnYenile_Click(object sender, EventArgs e) => MakaralariYukle();

        // ===============================================================
        // Sağdaki detay paneli
        // ===============================================================

        private Spool? SeciliMakara() => gridViewMakaralar.GetFocusedRow() as Spool;

        private List<Spool> SeciliMakaralar()
        {
            var secililer = gridViewMakaralar.GetSelectedRows()
                .Where(satir => satir >= 0)
                .Select(satir => gridViewMakaralar.GetRow(satir))
                .OfType<Spool>()
                .ToList();

            if (secililer.Count == 0 && SeciliMakara() is Spool odak)
                secililer.Add(odak);
            return secililer;
        }

        private void gridViewMakaralar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e) => DetayiGuncelle();

        private void DetayiGuncelle()
        {
            Spool? makara = SeciliMakara();
            onizleme.Makara = makara;

            bool secimVar = makara != null;
            btnDuzenle.Enabled = secimVar;
            btnYaziciDegistir.Enabled = secimVar;
            btnAyniEkle.Enabled = secimVar;
            btnSil.Enabled = secimVar;
            btnYaziciDegistir.Text = makara == null ? "Konum" : "Konum: " + makara.KonumKisa;

            try
            {
                gridSonBaskilar.DataSource = makara == null
                    ? new List<BaskiSatiri>()
                    : _baskiServisi.MakaraninSonBaskilari(makara.Id);
            }
            catch
            {
                gridSonBaskilar.DataSource = new List<BaskiSatiri>();
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (SeciliMakara() is Spool makara)
                FilamentDuzenle(makara);
        }

        private void btnAyniEkle_Click(object sender, EventArgs e)
        {
            if (SeciliMakara() is Spool makara)
                YeniMakaraEkle(makara);
        }

        /// <summary>"Konum" düğmesi: Rafta / Harici makara / AMS A–D yuvalarını menü olarak açar.</summary>
        private void btnYaziciDegistir_Click(object sender, EventArgs e)
        {
            if (SeciliMakara() is not Spool makara)
                return;

            Dictionary<string, Spool> dolu;
            try
            {
                dolu = _makaraServisi.AmsDolulugu();
            }
            catch (Exception ex)
            {
                HataGoster("AMS yuvaları okunamadı", ex);
                return;
            }

            string mevcut = YaziciKonumu.Duzenle(makara.Slot);
            var menu = new DXPopupMenu();
            menu.Items.Add(KonumMenusu(makara, YaziciKonumu.Raf, "Rafta", mevcut));
            menu.Items.Add(KonumMenusu(makara, YaziciKonumu.Harici, "Harici makara", mevcut));

            bool ilk = true;
            foreach (char unite in YaziciKonumu.AmsUniteleri)
            {
                var altMenu = new DXSubMenuItem($"AMS {unite}") { BeginGroup = ilk };
                ilk = false;
                for (int yuva = 1; yuva <= YaziciKonumu.UniteBasinaYuva; yuva++)
                {
                    string kod = $"{unite}{yuva}";
                    string aciklama = kod + "  ·  boş";
                    if (dolu.TryGetValue(kod, out Spool? icindeki))
                        aciklama = icindeki.Id == makara.Id ? kod + "  ·  bu makara" : $"{kod}  ·  {icindeki.DisplayName} ({icindeki.ColorLabel})";
                    altMenu.Items.Add(KonumMenusu(makara, kod, aciklama, mevcut));
                }
                menu.Items.Add(altMenu);
            }

            menu.ShowPopup(btnYaziciDegistir, new Point(0, btnYaziciDegistir.Height));
        }

        private DXMenuCheckItem KonumMenusu(Spool makara, string konum, string yazi, string mevcut)
        {
            var oge = new DXMenuCheckItem(yazi, konum == mevcut);
            oge.Click += (_, _) => KonumDegistir(makara, konum);
            return oge;
        }

        private void KonumDegistir(Spool makara, string konum)
        {
            try
            {
                string? rafaAlinan = _makaraServisi.KonumDegistir(makara.Id, konum);
                MakaralariYukle(makara.Id);
                if (rafaAlinan != null)
                    XtraMessageBox.Show(this, $"{YaziciKonumu.KisaAd(konum)} yuvasındaki {rafaAlinan} rafa alındı.",
                        "Konum değişti", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                HataGoster("Makaranın konumu değiştirilemedi", ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e) => MakaralariSil(SeciliMakaralar());

        // ===============================================================
        // Ekle / düzenle / sil
        // ===============================================================

        private void btnYeniMakara_Click(object sender, EventArgs e) => YeniMakaraEkle(null);

        /// <param name="sablon">Doluysa pencere bu makaranın bilgileriyle açılır ("aynısından ekle").</param>
        private void YeniMakaraEkle(Spool? sablon)
        {
            using var pencere = new FilamentEkleForm(_makaraServisi, sablon, duzenleme: false);
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                List<Spool> eklenenler = _makaraServisi.Ekle(pencere.Sonuc, pencere.RuloSayisi);
                MakaralariYukle(eklenenler[0].Id);
            }
            catch (Exception ex)
            {
                HataGoster("Makara eklenemedi", ex);
            }
        }

        private void FilamentDuzenle(Spool makara)
        {
            using var pencere = new FilamentEkleForm(_makaraServisi, makara, duzenleme: true);
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _makaraServisi.Guncelle(pencere.Sonuc);
                MakaralariYukle(makara.Id);
            }
            catch (Exception ex)
            {
                HataGoster("Değişiklik kaydedilemedi", ex);
            }
        }

        private void MakaralariSil(IReadOnlyList<Spool> makaralar)
        {
            if (makaralar.Count == 0)
                return;

            string soru = makaralar.Count == 1
                ? $"#{makaralar[0].Id}  {makaralar[0].DisplayName} ({makaralar[0].ColorLabel}) silinsin mi?"
                : $"Seçili {makaralar.Count} makara silinsin mi?";
            soru += "\n\nKayıtlar veritabanından silinmez, pasife alınır; bu makaralarla yapılan baskıların geçmişi korunur.";

            if (XtraMessageBox.Show(this, soru, "Makarayı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _makaraServisi.PasifeAl(makaralar.Select(m => m.Id));
                MakaralariYukle();
            }
            catch (Exception ex)
            {
                HataGoster("Makara silinemedi", ex);
            }
        }

        private void gridViewMakaralar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                MakaralariSil(SeciliMakaralar());
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter && SeciliMakara() is Spool makara)
            {
                FilamentDuzenle(makara);
                e.Handled = true;
            }
        }

        private void gridViewMakaralar_DoubleClick(object sender, EventArgs e)
        {
            GridHitInfo hit = gridViewMakaralar.CalcHitInfo(gridMakaralar.PointToClient(MousePosition));
            if (hit.InRowCell && gridViewMakaralar.GetRow(hit.RowHandle) is Spool makara)
                FilamentDuzenle(makara);
        }

        // ===============================================================
        // Liste çizimi
        // ===============================================================

        /// <summary>96 DPI'ye göre verilen pikseli ekranın ölçeğine çevirir (%125, %150 ekranlar için).</summary>
        private int S(int piksel) => (int)Math.Round(piksel * DeviceDpi / 96f);

        private void gridViewMakaralar_CalcRowHeight(object sender, RowHeightEventArgs e) => e.RowHeight = S(42);

        private void gridViewMakaralar_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
        {
            if (e.Column != colRenk && e.Column != colKalan && e.Column != colDoluluk && e.Column != colDurum)
                return;
            if (gridViewMakaralar.GetRow(e.RowHandle) is not Spool m)
                return;

            e.Appearance.FillRectangle(e.Cache, e.Bounds); // seçili satırın arka planı dahil
            Rectangle b = e.Bounds;

            if (e.Column == colRenk)
            {
                Color renk = Tema.RenkCevir(m.ColorHex);
                int cap = S(20);
                var daire = new Rectangle(b.X + (b.Width - cap) / 2, b.Y + (b.Height - cap) / 2, cap, cap);
                e.Cache.FillEllipse(renk, daire);
                if (Tema.AcikRenkMi(renk))
                    e.Cache.DrawEllipse(e.Cache.GetPen(Tema.Kenar), daire);
            }
            else if (e.Column == colKalan)
            {
                string kalan = $"{m.RemainingWeight:0.#}";
                int x = b.X + S(4);
                e.Cache.DrawString(kalan, Tema.KalinNormal, m.AzKaldi ? Tema.Uyari : Tema.KoyuYazi,
                    new Rectangle(x, b.Y, Math.Max(0, b.Width - S(8)), b.Height), Tema.SolOrta);
                int w = (int)Math.Ceiling(e.Cache.CalcTextSize(kalan, Tema.KalinNormal).Width);
                e.Cache.DrawString($" / {m.InitialWeight:0.#} g", Tema.Kucuk, Tema.GriYazi,
                    new Rectangle(x + w, b.Y + S(1), Math.Max(0, b.Width - w - S(8)), b.Height), Tema.SolOrta);
            }
            else if (e.Column == colDoluluk)
            {
                int yaziGenisligi = S(44);
                var cubuk = new Rectangle(b.X + S(4), b.Y + (b.Height - S(8)) / 2, Math.Max(0, b.Width - yaziGenisligi - S(12)), S(8));
                e.Cache.FillRoundedRectangle(Tema.CubukZemini, cubuk, new CornerRadius(S(4)));
                double oran = Math.Clamp(m.RemainingPercent / 100.0, 0, 1);
                int dolu = (int)Math.Round(cubuk.Width * oran);
                if (dolu > 0)
                    e.Cache.FillRoundedRectangle(Tema.DolulukRengi(m.AzKaldi), new Rectangle(cubuk.X, cubuk.Y, dolu, cubuk.Height), new CornerRadius(S(4)));
                e.Cache.DrawString($"%{m.RemainingPercent:0}", Tema.Kucuk, Tema.GriYazi,
                    new Rectangle(cubuk.Right + S(6), b.Y, yaziGenisligi, b.Height), Tema.SolOrta);
            }
            else // colDurum
            {
                int x = b.X + S(4);
                if (m.IsLoaded)
                    x = EtiketCiz(e.Cache, m.KonumKisa, Tema.VurguKoyu, Tema.VurguAcik, x, b) + S(6);
                if (m.AzKaldi)
                    x = EtiketCiz(e.Cache, "Az kaldı", Tema.Uyari, Tema.UyariAcik, x, b) + S(6);
                if (!m.IsLoaded && !m.AzKaldi)
                    e.Cache.DrawString("Rafta", Tema.Kucuk, Tema.GriYazi, new Rectangle(x, b.Y, Math.Max(0, b.Right - x), b.Height), Tema.SolOrta);
            }

            e.Handled = true;
        }

        /// <summary>Yuvarlak köşeli küçük etiket çizer, sağ kenarını döndürür.</summary>
        private int EtiketCiz(GraphicsCache cache, string metin, Color yazi, Color zemin, int x, Rectangle hucre)
        {
            int w = (int)Math.Ceiling(cache.CalcTextSize(metin, Tema.Kucuk).Width) + S(16);
            int h = S(22);
            var r = new Rectangle(x, hucre.Y + (hucre.Height - h) / 2, w, h);
            if (r.Right > hucre.Right)
                return x;
            cache.FillRoundedRectangle(zemin, r, new CornerRadius(h / 2));
            cache.DrawString(metin, Tema.Kucuk, yazi, r, Tema.Ortali);
            return r.Right;
        }

        private void gridViewMakaralar_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
        {
            if (gridViewMakaralar.RowCount > 0)
                return;

            string mesaj = _tumMakaralar.Count == 0
                ? "Henüz makara yok. Sağ üstteki \"+ Yeni Makara\" ile ilk makaranı ekle."
                : _suzgec switch
                {
                    ListeSuzgeci.AzKalan => "Az kalan makara yok.",
                    ListeSuzgeci.Yazicida => "Yazıcıda makara yok. Bir makarayı seçip \"Konum\" düğmesinden AMS yuvası ya da harici makara seç.",
                    _ => "Bu süzgece uyan makara yok."
                };
            e.Cache.DrawString(mesaj, Tema.Normal, Tema.GriYazi, e.Bounds, Tema.Ortali);
        }

        private void gridViewSonBaskilar_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
        {
            if (gridViewSonBaskilar.RowCount > 0)
                return;

            string mesaj = SeciliMakara() == null ? string.Empty : "Bu makarayla henüz baskı yok.";
            e.Cache.DrawString(mesaj, Tema.Kucuk, Tema.GriYazi, e.Bounds, Tema.Ortali);
        }

        // ===============================================================
        // Excel'e aktar, baskı geçmişi
        // ===============================================================

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            using var kaydet = new SaveFileDialog
            {
                Filter = "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"filamentler_{DateTime.Now:yyyy-MM-dd}.xlsx"
            };
            if (kaydet.ShowDialog(this) != DialogResult.OK)
                return;

            // Excel'de düz sütunlar olsun: ekrandaki düzeni sakla, aktarım düzenini kur, sonra geri yükle.
            var ekranDuzeni = gridViewMakaralar.Columns.Cast<GridColumn>()
                .Select(s => (Sutun: s, Baslik: s.Caption, Sira: s.VisibleIndex))
                .ToList();
            (GridColumn Sutun, string Baslik)[] aktarim =
            {
                (colXMarka, "Marka"), (colXMalzeme, "Malzeme"), (colRenkAdi, "Renk"), (colRenk, "Renk Kodu"),
                (colXCap, "Çap (mm)"), (colXToplam, "Toplam Net (g)"), (colKalan, "Mevcut Net (g)"),
                (colDoluluk, "Kalan %"), (colXKonum, "Konum"), (colXNot, "Not"), (colXEklenme, "Eklenme")
            };

            try
            {
                foreach (var d in ekranDuzeni)
                    d.Sutun.Visible = false;
                for (int i = 0; i < aktarim.Length; i++)
                {
                    aktarim[i].Sutun.Caption = aktarim[i].Baslik;
                    aktarim[i].Sutun.VisibleIndex = i;
                }

                gridMakaralar.ExportToXlsx(kaydet.FileName);
            }
            catch (Exception ex)
            {
                HataGoster("Excel dosyası oluşturulamadı", ex);
                return;
            }
            finally
            {
                foreach (var d in ekranDuzeni)
                {
                    d.Sutun.Caption = d.Baslik;
                    d.Sutun.Visible = false;
                }
                foreach (var d in ekranDuzeni.Where(d => d.Sira >= 0).OrderBy(d => d.Sira))
                    d.Sutun.VisibleIndex = d.Sira;
            }

            if (XtraMessageBox.Show(this, $"Liste kaydedildi:\n{kaydet.FileName}\n\nDosya açılsın mı?", "Excel'e aktarıldı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo(kaydet.FileName) { UseShellExecute = true });
            }
        }

        private void btnGecmis_Click(object sender, EventArgs e)
        {
            using var pencere = new BaskiGecmisiForm(_baskiServisi);
            pencere.ShowDialog(this);
            // Geçmişten baskı silindiyse gramlar makaralara geri eklendi; listeyi yenile.
            if (pencere.DegisiklikVar)
                MakaralariYukle(SeciliMakara()?.Id);
        }

        private void OtomatikEklemeAyariniOku()
        {
            try
            {
                _otomatikEklemeAcik = new AyarService().OtomatikMakaraEkle();
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                Debug.WriteLine("Otomatik ekleme ayarı okunamadı: " + ex);
            }
        }

        /// <summary>Asistan: makaralar ve baskılar hakkında yapay zekaya soru sorulur.</summary>
        private void btnAsistan_Click(object? sender, EventArgs e)
        {
            using var pencere = new AsistanForm(_makaraServisi, _baskiServisi, new RaporService(),
                () => new YapayZekaAyarService().SaglayiciOlustur());
            pencere.ShowDialog(this);
        }

        /// <summary>Raporlar: aylık harcanan filament, baskı sonuçları, malzeme ve renk dağılımı.</summary>
        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            using var pencere = new RaporlarForm(new RaporService());
            pencere.ShowDialog(this);
        }

        /// <summary>"Yetecek mi?" / baskı kaydı penceresi. Baskı kaydedilirse makaralar yeniden okunur.</summary>
        private void btnYetecekMi_Click(object sender, EventArgs e)
        {
            using var pencere = new BaskiForm(_makaraServisi, _baskiServisi);
            if (pencere.ShowDialog(this) == DialogResult.OK)
                MakaralariYukle(SeciliMakara()?.Id);
        }

        private void btnAyarlar_Click(object sender, EventArgs e) => AyarlariAc();

        /// <summary>
        /// Ayarlar penceresi. Açıkken yazıcı bağlantısı durdurulur ("Bağlantıyı test et" ikinci bir
        /// bağlantı açmasın); kapanınca kayıtlı (belki yeni) ayarlarla yeniden bağlanılır.
        /// </summary>
        private void AyarlariAc()
        {
            _yazici.Durdur();
            if (seritYazici.Durum.Baglanti is BaglantiDurumu.Bagli or BaglantiDurumu.Baglaniyor)
                seritYazici.Durum = seritYazici.Durum with { Baglanti = BaglantiDurumu.Koptu, Mesaj = "Ayarlar açıkken bağlantı duraklatıldı" };
            bool geriYuklendi = false;
            try
            {
                using var pencere = new AyarlarForm(new AyarService(), _yaziciAyarlari);
                pencere.ShowDialog(this);
                geriYuklendi = pencere.GeriYuklendi;
            }
            finally
            {
                if (geriYuklendi)
                    VerileriYenidenYukle();
                YaziciyaBaglan();
            }
        }

        /// <summary>
        /// Yedek geri yüklendi: veritabanının içeriği değişti. Makaralar yeniden okunur; baskı takibi, uygulama
        /// yeni açılmış gibi, baştan başlar (hafızasındaki kayıt numaraları artık geçerli değil).
        /// </summary>
        private void VerileriYenidenYukle()
        {
            _otomatikKayit.Sifirla();
            _otomatikEkleme.Sifirla();
            OtomatikEklemeAyariniOku();
            seritYazici.KayitNotu = _otomatikKayit.KayitNotu;
            seritYazici.KayitAyrintisi = _otomatikKayit.KayitAyrintisi;
            try
            {
                MakaralariYukle();
            }
            catch (Exception ex)
            {
                HataGoster("Veriler yeniden okunamadı", ex);
            }
        }

        // ===============================================================
        // Yardımcı
        // ===============================================================

        private void HataGoster(string baslik, Exception ex)
        {
            // EF Core asıl sebebi genelde InnerException içinde verir.
            string ayrinti = ex.InnerException?.Message ?? ex.Message;
            XtraMessageBox.Show(this, $"{baslik}.\n\n{ayrinti}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
