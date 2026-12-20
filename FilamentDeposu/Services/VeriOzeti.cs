using System.Globalization;
using System.Text;
using FilamentDeposu.Models;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Yapay zekaya soruyla birlikte gönderilen veri özeti: makaralar, baskılar ve rapor sayıları düz metin olarak.
    /// Toplamlar ve oranlar burada, uygulamanın kendi hesabıyla yazılır; model hesap yapmak yerine bunları yorumlar.
    /// Yazıcının IP adresi, seri numarası ve erişim kodu özete hiçbir zaman girmez.
    /// </summary>
    public static class VeriOzeti
    {
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        /// <summary>Özete giren en fazla baskı sayısı (en yeniler).</summary>
        public const int EnFazlaBaski = 40;

        public static string Gram(double gram) => Math.Round(gram, 1).ToString("0.#", Tr) + " g";

        private static string Tarih(DateTime tarih) => tarih.ToString("d MMMM yyyy", Tr);

        /// <summary>Asistanın gördüğü her şey: bugünün tarihi, makaralar, baskılar ve dönem raporu.</summary>
        public static string Hepsi(IEnumerable<Spool> makaralar, IEnumerable<BaskiSatiri> baskilar, BaskiRaporu rapor, DateTime bugun) =>
            $"Bugünün tarihi: {Tarih(bugun)}\n\n{Makaralar(makaralar)}\n\n{Baskilar(baskilar)}\n\n{Rapor(rapor)}";

        public static string Makaralar(IEnumerable<Spool> makaralar)
        {
            // Azdan çoğa sıralı: "en az kalan hangisi" gibi sorularda modelin listeyi kendisinin sıralaması gerekmez.
            List<Spool> liste = makaralar.Where(m => m.IsActive).OrderBy(m => m.RemainingWeight).ThenBy(m => m.Id).ToList();
            var metin = new StringBuilder();
            metin.Append($"MAKARALAR ({liste.Count} adet, toplam kalan {Gram(liste.Sum(m => m.RemainingWeight))}; ")
                 .Append("kalan grama göre azdan çoğa sıralı; ")
                 .Append($"kalanı {Gram(Spool.AzKalanSiniriGram)} altına inen makara az kalmış sayılır)\n");
            if (liste.Count == 0)
                metin.Append("- (makara yok)\n");
            foreach (Spool makara in liste)
                metin.Append(MakaraSatiri(makara)).Append('\n');
            return metin.ToString().TrimEnd();
        }

        public static string MakaraSatiri(Spool m)
        {
            string kod = m.ColorHex.ToUpperInvariant();
            string renk = string.IsNullOrWhiteSpace(m.Color) ? kod : $"{m.Color.Trim()} ({kod})";
            string azKaldi = m.AzKaldi ? " | AZ KALDI" : string.Empty;
            return $"- Makara #{m.Id} | {m.DisplayName} | renk: {renk} | kalan: {Gram(m.RemainingWeight)} / {Gram(m.InitialWeight)} " +
                   $"(%{Math.Round(m.RemainingPercent)}) | konum: {YaziciKonumu.UzunAd(m.Slot)}{azKaldi}";
        }

        public static string Baskilar(IEnumerable<BaskiSatiri> baskilar, int enFazla = EnFazlaBaski)
        {
            List<BaskiSatiri> liste = baskilar.OrderByDescending(b => b.Tarih).ThenByDescending(b => b.Id).ToList();
            string kapsam = liste.Count > enFazla ? $"toplam {liste.Count} baskının en yeni {enFazla} tanesi" : $"{liste.Count} adet";
            var metin = new StringBuilder();
            metin.Append($"BASKILAR ({kapsam}; en yeni en üstte)\n");
            if (liste.Count == 0)
                metin.Append("- (baskı yok)\n");
            foreach (BaskiSatiri b in liste.Take(enFazla))
            {
                metin.Append($"- {Tarih(b.Tarih)} | {b.Model} | filament: {b.Filament} | tahmini {Gram(b.TahminiGram)}, ")
                     .Append($"harcanan {Gram(b.KullanilanGram)} | durum: {b.Durum}\n");
            }
            return metin.ToString().TrimEnd();
        }

        public static string Rapor(BaskiRaporu r)
        {
            var metin = new StringBuilder();
            metin.Append($"RAPOR ({r.DonemMetni})\n");
            metin.Append($"- Baskı sayısı: {r.BaskiSayisi} (tamamlanan {r.TamamlananSayisi}, başarısız {r.BasarisizSayisi}, ")
                 .Append($"iptal {r.IptalSayisi}, süren {r.SurenSayisi})\n");
            metin.Append($"- Harcanan filament: {Gram(r.ToplamGram)}\n");
            metin.Append($"- Boşa giden filament (başarısız ve iptal edilen baskılarda): {Gram(r.BosaGidenGram)}\n");
            metin.Append($"- Başarısız baskı oranı: {Oran(r.BasarisizOrani)}; iptal oranı: {Oran(r.IptalOrani)}\n");
            metin.Append("- Aylık harcama: ").Append(r.Aylik.Count == 0
                ? "yok"
                : string.Join("; ", r.Aylik.Select(a => $"{a.Etiket}: {Gram(a.Gram)} ({a.BaskiSayisi} baskı)"))).Append('\n');
            metin.Append("- Malzemeye göre harcama: ").Append(Dilimler(r.Malzemeler, r.ToplamGram)).Append('\n');
            metin.Append("- Renge göre harcama: ").Append(Dilimler(r.Renkler, r.ToplamGram));
            return metin.ToString();
        }

        private static string Oran(double? oran) =>
            oran is double deger ? "%" + Math.Round(deger, 1).ToString("0.#", Tr) : "hesaplanamıyor (sonucu belli baskı yok)";

        private static string Dilimler(IReadOnlyList<Dilim> dilimler, double toplam) =>
            dilimler.Count == 0
                ? "yok"
                : string.Join("; ", dilimler.Select(d =>
                    $"{d.Ad}: {Gram(d.Gram)}" + (toplam > 0 ? $" (%{Math.Round(d.Gram / toplam * 100)})" : string.Empty)));
    }
}
