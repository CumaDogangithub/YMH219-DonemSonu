using System.IO;
using FilamentDeposu.Data;
using FilamentDeposu.Models;
using FilamentDeposu.Services;
using Microsoft.EntityFrameworkCore;

namespace FilamentDeposu.Tests
{
    /// <summary>BaskiService: baskıyı kaydedince gramları düşme, silince geri ekleme ve geçmiş görünümü.</summary>
    [TestClass]
    public class BaskiKaydiTestleri : VeritabaniTesti
    {
        private const string DosyaYolu = @"C:\Baskılar\Benchy Kırmızı.gcode.3mf";

        private readonly BaskiService _baskilar = new();
        private Spool _kirmizi = null!;   // 160 g, yazıcıda
        private Spool _beyaz = null!;     // 500 g
        private Spool _yesil = null!;     // 40 g

        [TestInitialize]
        public void Hazirla()
        {
            Makaralar.VeritabaniniHazirla();
            _kirmizi = Makaralar.Ekle(Sablon("Bambu Lab", "PLA Basic", "#F72323", 1000, 160, konum: YaziciKonumu.Harici))[0];
            _beyaz = Makaralar.Ekle(Sablon("eSUN", "PLA+", "#FFFFFF", 1000, 500))[0];
            _yesil = Makaralar.Ekle(Sablon("Sunlu", "PETG", "#00AE42", 1000, 40))[0];
        }

        private static YeniBaski Kayit(string model, string durum, params (int Id, double Tahmini, double Harcanan)[] satirlar) => new()
        {
            ModelAdi = model,
            DosyaAdi = "Benchy Kırmızı.gcode.3mf",
            DosyaYolu = DosyaYolu,
            PlakaNo = 1,
            TahminiSaniye = 4823,
            Durum = durum,
            Filamentler = satirlar.Select((s, i) => new BaskiFilamentGirdisi
            {
                MakaraId = s.Id,
                FilamentNo = i + 1,
                Tur = "PLA",
                RenkKodu = "#ff0000",
                TahminiGram = s.Tahmini,
                KullanilanGram = s.Harcanan
            }).ToList()
        };

        [TestMethod]
        public void KaydedinceGramlarMakaralardanDuser()
        {
            BaskiKayitSonucu sonuc = _baskilar.BaskiKaydet(Kayit("  Benchy  ", PrintJob.Tamamlandi, (_kirmizi.Id, 14.21, 14.21), (_beyaz.Id, 4.25, 4.25)));

            Assert.AreEqual(145.79, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            Assert.AreEqual(495.75, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
            Assert.AreEqual(1, sonuc.AzKalanlar.Count, "150 g altına inen makara bildirilir");
            StringAssert.StartsWith(sonuc.AzKalanlar[0], "Bambu Lab PLA Basic");
            Assert.AreEqual(0, sonuc.Yetmeyenler.Count);

            using var db = new AppDbContext();
            PrintJob kayit = db.PrintJobs.Include(b => b.Filaments).Single(b => b.Id == sonuc.BaskiId);
            Assert.AreEqual("Benchy", kayit.ModelName, "model adı kırpılır");
            Assert.AreEqual("Benchy Kırmızı.gcode.3mf", kayit.FileName);
            Assert.AreEqual(DosyaYolu, kayit.FilePath, "Bambu Studio'da açmak için tam yol saklanır");
            Assert.AreEqual(1, kayit.PlateIndex);
            Assert.AreEqual(4823, kayit.EstimatedSeconds);
            Assert.IsNotNull(kayit.FinishedAt);
            Assert.AreEqual(_kirmizi.Id, kayit.SpoolId, "ana makara ilk satırınki");
            Assert.AreEqual(18.46, kayit.EstimatedGrams, 0.001);
            Assert.AreEqual(18.46, kayit.ActualUsedGrams, 0.001);
            Assert.AreEqual(2, kayit.Filaments.Count);
            Assert.IsTrue(kayit.Filaments.All(f => f.ColorHex == "#FF0000"));
        }

        [TestMethod]
        public void KalandanFazlaHarcanirsaMakaraSifirdaDurur()
        {
            BaskiKayitSonucu sonuc = _baskilar.BaskiKaydet(Kayit("Kutu", PrintJob.Basarisiz, (_yesil.Id, 52.3, 45)));

            Assert.AreEqual(0, MakaraGetir(_yesil.Id).RemainingWeight);
            Assert.AreEqual(1, sonuc.Yetmeyenler.Count);
            Assert.AreEqual(0, sonuc.AzKalanlar.Count);
        }

        [TestMethod]
        public void HataliKayittaHicbirGramDegismez()
        {
            Assert.ThrowsException<InvalidOperationException>(() =>
                _baskilar.BaskiKaydet(Kayit("x", PrintJob.Tamamlandi, (_beyaz.Id, 1, 1), (99999, 1, 1))), "olmayan makara");

            Makaralar.PasifeAl(_yesil.Id);
            Assert.ThrowsException<InvalidOperationException>(() =>
                _baskilar.BaskiKaydet(Kayit("x", PrintJob.Tamamlandi, (_beyaz.Id, 1, 1), (_yesil.Id, 1, 1))), "silinmiş makara");

            Assert.ThrowsException<InvalidOperationException>(() =>
                _baskilar.BaskiKaydet(Kayit(" ", PrintJob.Tamamlandi, (_beyaz.Id, 1, 1))), "model adı boş");

            Assert.AreEqual(500, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001, "tek işlem: hiçbir şey değişmez");
            using var db = new AppDbContext();
            Assert.AreEqual(0, db.PrintJobs.Count());
        }

        [TestMethod]
        public void GecmisYeniOnceVeCokRenkliBaskiTekSatir()
        {
            _baskilar.BaskiKaydet(Kayit("Benchy", PrintJob.Tamamlandi, (_kirmizi.Id, 14.21, 14.21), (_beyaz.Id, 4.25, 4.25)));
            _baskilar.BaskiKaydet(Kayit("İptal", PrintJob.IptalEdildi, (_beyaz.Id, 30, 0)));

            List<BaskiSatiri> gecmis = _baskilar.TumBaskilariGetir();

            Assert.AreEqual(2, gecmis.Count);
            Assert.AreEqual("İptal", gecmis[0].Model, "yeni baskı önce");
            Assert.AreEqual("İptal", gecmis[0].Durum);
            BaskiSatiri benchy = gecmis[1];
            Assert.AreEqual("Bambu Lab PLA Basic + 1 makara", benchy.Filament);
            CollectionAssert.AreEqual(new List<string> { "#F72323", "#FFFFFF" }, benchy.RenkKodlari);
            Assert.AreEqual(DosyaYolu, benchy.DosyaYolu);

            List<BaskiSatiri> beyazinBaskilari = _baskilar.MakaraninSonBaskilari(_beyaz.Id);
            Assert.AreEqual(2, beyazinBaskilari.Count);
            Assert.AreEqual(4.25, beyazinBaskilari[1].KullanilanGram, 0.001, "yalnızca bu makaradan harcanan gram");
        }

        [TestMethod]
        public void SilinceGramlarGeriEklenir()
        {
            BaskiKayitSonucu sonuc = _baskilar.BaskiKaydet(Kayit("Benchy", PrintJob.Tamamlandi, (_kirmizi.Id, 14.21, 14.21), (_beyaz.Id, 4.25, 4.25)));

            Assert.IsTrue(_baskilar.BaskiSil(sonuc.BaskiId));

            Assert.AreEqual(160, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            Assert.AreEqual(500, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
            using var db = new AppDbContext();
            Assert.AreEqual(0, db.PrintJobFilaments.Count(), "filament satırları da silinir");
            Assert.IsFalse(_baskilar.BaskiSil(sonuc.BaskiId), "olmayan baskı");
        }

        [TestMethod]
        public void IptalEdilenBaskidaKullanilmayanGramGeriEklenir()
        {
            // Yazıcıdan kaydedilen baskı: gramlar baskı başlarken düşülür.
            BaskiKayitSonucu kayit = _baskilar.BaskiKaydet(Kayit("Kanca", PrintJob.Basiliyor, (_beyaz.Id, 20, 20), (_kirmizi.Id, 10, 10)));
            Assert.AreEqual(480, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);

            BaskiKayitSonucu bitis = _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.IptalEdildi, 25);

            Assert.AreEqual(7.5, bitis.DusulenGram, 0.001, "%25 kullanıldı");
            Assert.AreEqual(22.5, bitis.IadeEdilenGram, 0.001, "kullanılmayan %75 geri eklendi");
            Assert.AreEqual(495, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
            Assert.AreEqual(157.5, MakaraGetir(_kirmizi.Id).RemainingWeight, 0.001);
            using var db = new AppDbContext();
            PrintJob b = db.PrintJobs.Include(x => x.Filaments).Single(x => x.Id == kayit.BaskiId);
            Assert.AreEqual(PrintJob.IptalEdildi, b.Status);
            Assert.IsNotNull(b.FinishedAt);
            Assert.AreEqual(7.5, b.ActualUsedGrams, 0.001);
            CollectionAssert.AreEquivalent(new[] { 5.0, 2.5 }, b.Filaments.Select(f => f.UsedGrams).ToArray());
        }

        [TestMethod]
        public void SonucuBilinmeyenBaskidaDusulenGramKalir()
        {
            BaskiKayitSonucu kayit = _baskilar.BaskiKaydet(Kayit("Kanca", PrintJob.Basiliyor, (_beyaz.Id, 20, 20)));
            BaskiKayitSonucu bitis = _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.Bilinmiyor, 30);

            Assert.AreEqual(20, bitis.DusulenGram, 0.001);
            Assert.AreEqual(0, bitis.IadeEdilenGram);
            Assert.AreEqual(480, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
            Assert.AreEqual("Sonucu bilinmiyor", _baskilar.TumBaskilariGetir().Single().Durum);
        }

        [TestMethod]
        public void DusulmemisBasiliyorKaydiTamamlanincaDusulur()
        {
            BaskiKayitSonucu kayit = _baskilar.BaskiKaydet(Kayit("Kanca", PrintJob.Basiliyor, (_beyaz.Id, 20, 0)));
            Assert.AreEqual(500, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);

            BaskiKayitSonucu bitis = _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.Tamamlandi, 100);

            Assert.AreEqual(20, bitis.DusulenGram, 0.001);
            Assert.AreEqual(480, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001);
        }

        [TestMethod]
        public void BitmisBaskiTekrarBitirilemez()
        {
            BaskiKayitSonucu kayit = _baskilar.BaskiKaydet(Kayit("Kanca", PrintJob.Basiliyor, (_beyaz.Id, 20, 20)));
            _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.Tamamlandi, 100);

            Assert.ThrowsException<InvalidOperationException>(() => _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.Tamamlandi, 100));
            Assert.ThrowsException<ArgumentException>(() => _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.Basiliyor, 100));
            Assert.AreEqual(480, MakaraGetir(_beyaz.Id).RemainingWeight, 0.001, "gram bir kez düşülür");
        }

        [TestMethod]
        public void SilinenBaskininYalnizcaArsivdekiDosyasiSilinir()
        {
            string arsivDosyasi = BaskiArsivi.DosyaYolu("Kanca", "123");
            Directory.CreateDirectory(BaskiArsivi.Klasor);
            File.WriteAllText(arsivDosyasi, "3mf");
            string kullaniciDosyasi = Path.Combine(Path.GetDirectoryName(VeritabaniDosyasi)!, "Benim Dosyam.gcode.3mf");
            File.WriteAllText(kullaniciDosyasi, "3mf");

            YeniBaski otomatik = Kayit("Kanca", PrintJob.Tamamlandi, (_beyaz.Id, 20, 20));
            otomatik.DosyaYolu = arsivDosyasi;
            YeniBaski elle = Kayit("Benchy", PrintJob.Tamamlandi, (_beyaz.Id, 10, 10));
            elle.DosyaYolu = kullaniciDosyasi;

            _baskilar.BaskiSil(_baskilar.BaskiKaydet(otomatik).BaskiId);
            _baskilar.BaskiSil(_baskilar.BaskiKaydet(elle).BaskiId);

            Assert.IsFalse(File.Exists(arsivDosyasi), "yazıcıdan indirilen dosya baskıyla birlikte silinir");
            Assert.IsTrue(File.Exists(kullaniciDosyasi), "kullanıcının seçtiği dosyaya dokunulmaz");
        }

        [TestMethod]
        public void YetmeyenMakaradaIptalEdilenBaskiMakarayiEskiGraminaDondurur()
        {
            // Makarada 40 g var, baskı (iki satır, aynı makara) 52,3 g istiyor: makara 0 g'a iner, 12,3 g'ı hiç yoktu.
            BaskiKayitSonucu kayit = _baskilar.BaskiKaydet(Kayit("Kutu", PrintJob.Basiliyor, (_yesil.Id, 30, 30), (_yesil.Id, 22.3, 22.3)));
            Assert.AreEqual(0, MakaraGetir(_yesil.Id).RemainingWeight);
            Assert.AreEqual(1, kayit.Yetmeyenler.Count);

            BaskiKayitSonucu bitis = _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.IptalEdildi, 0);

            Assert.AreEqual(40, bitis.IadeEdilenGram, 0.001, "makarada olmayan 12,3 g geri eklenmez");
            Assert.AreEqual(40, MakaraGetir(_yesil.Id).RemainingWeight, 0.001, "makara baskıdan önceki gramına döner");
        }

        [TestMethod]
        public void YarisindaKalanBaskidaMakaradaOlmayanGramGeriEklenmez()
        {
            BaskiKayitSonucu kayit = _baskilar.BaskiKaydet(Kayit("Kutu", PrintJob.Basiliyor, (_yesil.Id, 52.3, 52.3)));

            BaskiKayitSonucu bitis = _baskilar.BaskiyiBitir(kayit.BaskiId, PrintJob.Basarisiz, 50);

            Assert.AreEqual(26.15, bitis.DusulenGram, 0.001);
            Assert.AreEqual(13.85, bitis.IadeEdilenGram, 0.001);
            Assert.AreEqual(13.85, MakaraGetir(_yesil.Id).RemainingWeight, 0.001, "40 g'dan 26,15 g kullanıldı");
        }

        [TestMethod]
        public void MakaradakindenFazlaHarcananBaskiSilinceMakaraEskiGraminaDoner()
        {
            BaskiKayitSonucu sonuc = _baskilar.BaskiKaydet(Kayit("Kutu", PrintJob.Tamamlandi, (_yesil.Id, 52.3, 52.3)));
            Assert.AreEqual(0, MakaraGetir(_yesil.Id).RemainingWeight);

            _baskilar.BaskiSil(sonuc.BaskiId);

            Assert.AreEqual(40, MakaraGetir(_yesil.Id).RemainingWeight, 0.001, "yalnızca makaradan düşülebilen 40 g geri eklenir");
        }

        [TestMethod]
        public void GeriEklenenGramToplamAgirligiAsmaz()
        {
            BaskiKayitSonucu sonuc = _baskilar.BaskiKaydet(Kayit("Kutu", PrintJob.Tamamlandi, (_yesil.Id, 30, 30)));
            Spool yesil = MakaraGetir(_yesil.Id);
            yesil.RemainingWeight = 990;   // bu arada makara elle tartılıp güncellenmiş
            Makaralar.Guncelle(yesil);

            _baskilar.BaskiSil(sonuc.BaskiId);

            Assert.AreEqual(1000, MakaraGetir(_yesil.Id).RemainingWeight, 0.001);
        }
    }
}
