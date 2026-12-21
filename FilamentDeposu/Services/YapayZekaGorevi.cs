using System.Text;
using System.Text.RegularExpressions;
using FilamentDeposu.Models;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Yapay zekaya yaptırılan bir iş (soru yanıtlama, rapor yorumlama, makara önerme). Her işin akışı aynıdır:
    /// rol + ortak kurallar + uygulama verisi + istek modele gönderilir, yanıt temizlenip döner. Akış burada,
    /// işe özgü parçalar (rol, veri, istek) alt sınıflardadır.
    /// </summary>
    public abstract partial class YapayZekaGorevi
    {
        /// <summary>Hangi iş olursa olsun modelin uyması gereken kurallar.</summary>
        protected const string OrtakKurallar =
            "Kurallar: Türkçe yanıt ver. Yalnızca VERİLER bölümünde yazanlara dayan; orada olmayan bir sayı, makara ya da " +
            "baskı uydurma, verilerde yanıt yoksa bunu açıkça söyle. Toplamlar ve oranlar verilerde hazır yazıyorsa onları " +
            "kullan. Kullanıcıya \"sen\" diye hitap et. Düz metin yaz: Markdown, yıldız, kare işareti ya da tablo kullanma. " +
            "Kısa ve net ol.";

        /// <summary>Makaraların yanıtta nasıl anılacağı: kullanıcı makarayı numarasıyla değil adı ve yeriyle tanır.</summary>
        protected const string MakaraAnmaKurali =
            "Bir makaradan söz ederken adını, rengini ve konumunu yaz (ör. \"AMS A4'teki eSUN PLA+ Kırmızı\"); " +
            "numarasını yalnızca aynı ad ve renkte birden çok makara varsa ekle.";

        /// <summary>İşin adı (pencere başlığında görünür).</summary>
        public abstract string Ad { get; }

        /// <summary>Modelin bu işteki rolü ve işe özgü kurallar.</summary>
        protected abstract string Rol { get; }

        /// <summary>Modele verilen uygulama verisi (düz metin).</summary>
        protected abstract string Veriler { get; }

        /// <summary>Modelden istenen: kullanıcının sorusu ya da işin sabit isteği.</summary>
        protected abstract string Istek { get; }

        /// <summary>Önceki soru ve yanıtlar; tek seferlik işlerde boştur.</summary>
        protected virtual IReadOnlyList<YapayZekaMesaji> Gecmis => Array.Empty<YapayZekaMesaji>();

        /// <summary>Sağlayıcıya gönderilecek isteği kurar.</summary>
        public YapayZekaIstegi IstegiHazirla()
        {
            string istek = (Istek ?? string.Empty).Trim();
            if (istek.Length == 0)
                throw new ArgumentException("Soru boş olamaz.");

            var mesajlar = new List<YapayZekaMesaji>(Gecmis)
            {
                new(true, $"VERİLER\n{Veriler.Trim()}\n\nİSTEK\n{istek}")
            };
            return new YapayZekaIstegi($"{Rol.Trim()}\n\n{OrtakKurallar}", mesajlar);
        }

        /// <summary>İşi verilen sağlayıcıyla yapar; yanıtı gösterilmeye hazır metin olarak döner.</summary>
        public async Task<string> CalistirAsync(IYapayZekaSaglayici saglayici, CancellationToken iptal = default)
        {
            string yanit = Duzenle(await saglayici.YanitlaAsync(IstegiHazirla(), iptal));
            if (yanit.Length == 0)
                throw new YapayZekaHatasi("Model boş yanıt verdi. Yeniden dene.");
            return yanit;
        }

        /// <summary>Yanıtı gösterime hazırlar. Varsayılan: modelin yine de kullandığı Markdown işaretleri temizlenir.</summary>
        protected virtual string Duzenle(string yanit) => MarkdownTemizle(yanit);

        [GeneratedRegex(@"^\s{0,3}#{1,6}\s*", RegexOptions.Multiline)]
        private static partial Regex BaslikIsareti();

        [GeneratedRegex(@"^(\s*)[*\-]\s+", RegexOptions.Multiline)]
        private static partial Regex MaddeIsareti();

        /// <summary>"**kalın**", "# başlık", "* madde" gibi işaretleri düz metne çevirir.</summary>
        public static string MarkdownTemizle(string? metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return string.Empty;
            string sonuc = metin.Replace("\r\n", "\n").Replace('\r', '\n');
            sonuc = BaslikIsareti().Replace(sonuc, string.Empty);
            sonuc = MaddeIsareti().Replace(sonuc, "$1• ");
            sonuc = sonuc.Replace("**", string.Empty).Replace("__", string.Empty).Replace("`", string.Empty);
            return sonuc.Trim();
        }
    }

    /// <summary>Asistan penceresi: kullanıcının makaraları ve baskılarıyla ilgili sorusunu yanıtlar.</summary>
    public sealed class AsistanGorevi : YapayZekaGorevi
    {
        public const int EnFazlaSoruUzunlugu = 500;

        /// <summary>Modele geri gönderilen en fazla eski mesaj (soru + yanıt); daha eskiler unutulur.</summary>
        public const int EnFazlaGecmis = 8;

        private readonly string _soru;
        private readonly string _veriler;
        private readonly IReadOnlyList<YapayZekaMesaji> _gecmis;

        /// <param name="veriler">Güncel veri özeti (bkz. <see cref="VeriOzeti.Hepsi"/>).</param>
        public AsistanGorevi(string soru, string veriler, IReadOnlyList<YapayZekaMesaji>? gecmis = null)
        {
            _soru = soru;
            _veriler = veriler;
            _gecmis = (gecmis ?? Array.Empty<YapayZekaMesaji>()).TakeLast(EnFazlaGecmis).ToList();
        }

        public override string Ad => "Asistan";

        protected override string Rol =>
            "Sen Filament Deposu uygulamasının asistanısın. Kullanıcı 3B yazıcısının filament makaralarını ve baskılarını " +
            "bu uygulamada takip ediyor. Makaraları, baskı geçmişi ve filament harcamasıyla ilgili sorularını yanıtla. " +
            "Soru bu konuların dışındaysa kibarca yalnızca makaralar ve baskılar hakkında yardımcı olabildiğini söyle. " +
            MakaraAnmaKurali;

        protected override string Veriler => _veriler;

        protected override string Istek => _soru;

        protected override IReadOnlyList<YapayZekaMesaji> Gecmis => _gecmis;

        /// <summary>Soru gönderilemeyecek durumdaysa kullanıcıya gösterilecek mesaj; sorun yoksa null.</summary>
        public static string? SoruHatasi(string? soru)
        {
            if (string.IsNullOrWhiteSpace(soru))
                return "Bir soru yaz.";
            if (soru.Trim().Length > EnFazlaSoruUzunlugu)
                return $"Soru en fazla {EnFazlaSoruUzunlugu} karakter olabilir.";
            return null;
        }
    }

    /// <summary>Raporlar penceresi: dönemin sayılarını birkaç cümleyle yorumlar.</summary>
    public sealed class RaporYorumuGorevi : YapayZekaGorevi
    {
        private readonly BaskiRaporu _rapor;

        public RaporYorumuGorevi(BaskiRaporu rapor) => _rapor = rapor;

        public override string Ad => "Rapor yorumu";

        protected override string Rol =>
            "Sen bir 3B baskı atölyesinin filament harcama raporunu yorumlayan yardımcısın. Raporu okuyacak kişi " +
            "makaraların ve baskıların sahibi.";

        protected override string Veriler => VeriOzeti.Rapor(_rapor);

        protected override string Istek =>
            "Bu dönemin raporunu en fazla beş cümleyle yorumla: en çok harcanan malzeme ve renk, aylara göre gidiş, " +
            "başarısız ve iptal oranı, boşa giden filament. Sonra verilere dayanan en fazla iki somut öneri yaz. " +
            "Dönemde hiç baskı yoksa yalnızca bunu söyle.";
    }

    /// <summary>"Yetecek mi?" penceresinde bir baskı dosyasının filamentlerinden biri.</summary>
    public sealed record OneriFilamenti(int No, string Tur, string RenkKodu, double Gram, int? SeciliMakaraId);

    /// <summary>"Yetecek mi?" penceresi: baskıdaki her filament için hangi makaranın kullanılacağını gerekçesiyle önerir.</summary>
    public sealed class MakaraOnerisiGorevi : YapayZekaGorevi
    {
        private readonly string _modelAdi;
        private readonly IReadOnlyList<OneriFilamenti> _filamentler;
        private readonly IReadOnlyList<Spool> _makaralar;
        private readonly double _guvenlikPayi;

        /// <param name="guvenlikPayiYuzde">Makarada gerekenden fazla olması istenen pay (%).</param>
        public MakaraOnerisiGorevi(string modelAdi, IReadOnlyList<OneriFilamenti> filamentler, IEnumerable<Spool> makaralar,
                                   double guvenlikPayiYuzde)
        {
            if (filamentler.Count == 0)
                throw new ArgumentException("Öneri için en az bir filament gerekli.");
            _modelAdi = modelAdi;
            _filamentler = filamentler;
            _makaralar = makaralar.Where(m => m.IsActive).ToList();
            _guvenlikPayi = guvenlikPayiYuzde;
        }

        public override string Ad => "Makara önerisi";

        protected override string Rol =>
            "Sen bir 3B baskı için hangi filament makarasının kullanılacağını öneren yardımcısın. Bir makaranın uygun olması " +
            "için malzeme türü filamentle aynı olmalı (ör. PLA için PLA, PLA+ ya da PLA Silk; PETG için PETG), rengi yakın olmalı " +
            "ve kalan gramı payla birlikte gerekeni karşılamalı. Yeten makaralar arasında önce az kalanı bitirmeyi, sonra " +
            "yazıcıda (AMS'de ya da harici tutucuda) takılı olanı öner. " + MakaraAnmaKurali;

        protected override string Veriler
        {
            get
            {
                var metin = new StringBuilder();
                metin.Append($"BASKI: {(string.IsNullOrWhiteSpace(_modelAdi) ? "(adsız)" : _modelAdi.Trim())}\n");
                metin.Append($"GÜVENLİK PAYI: %{_guvenlikPayi:0.#} (makarada gerekenden en az bu kadar fazla filament olmalı)\n\n");
                metin.Append("FİLAMENTLER\n");
                foreach (OneriFilamenti f in _filamentler)
                {
                    string ad = FilamentKatalogu.RenkAdiniBul(f.RenkKodu);
                    string renk = f.RenkKodu.Length == 0 ? "bilinmiyor" : ad.Length > 0 ? $"{ad} ({f.RenkKodu})" : f.RenkKodu;
                    string secili = f.SeciliMakaraId is int id ? $"Makara #{id}" : "yok";
                    metin.Append($"- Filament {f.No} | tür: {(f.Tur.Length > 0 ? f.Tur : "bilinmiyor")} | renk: {renk} | ")
                         .Append($"gereken: {VeriOzeti.Gram(f.Gram)} (payla {VeriOzeti.Gram(f.Gram * (1 + _guvenlikPayi / 100))}) | ")
                         .Append($"şu an seçili: {secili}\n");
                }
                metin.Append('\n').Append(VeriOzeti.Makaralar(_makaralar));
                return metin.ToString();
            }
        }

        protected override string Istek =>
            "Bu baskıdaki her filament için hangi makarayı kullanmamı önerirsin? Her filament için tek satır yaz: filament " +
            "numarası, önerdiğin makara (adı, rengi ve konumuyla) ve bir cümlelik gerekçe. Şu an seçili makara zaten en " +
            "uygunuysa bunu belirt. Hiçbir makara yetmiyorsa bunu açıkça söyle ve en yakın seçeneği, kaç gram eksik " +
            "kaldığıyla birlikte yaz.";
    }
}
