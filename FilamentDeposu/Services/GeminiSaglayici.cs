using System.Net;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Google Gemini API'si (generateContent). İstek HttpClient ile JSON olarak gönderilir. API anahtarı yalnızca
    /// "x-goog-api-key" başlığında taşınır: adrese yazılmaz, hata mesajlarına ve kayıtlara girmez.
    /// </summary>
    public sealed class GeminiSaglayici : IYapayZekaSaglayici
    {
        public const string VarsayilanModel = "gemini-3.8-flash";

        /// <summary>Ayarlar penceresinde önerilen modeller (başka bir model adı da yazılabilir).</summary>
        public static readonly IReadOnlyList<string> OnerilenModeller = new[] { VarsayilanModel, "gemini-3.5-flash-lite" };

        /// <summary>Yanıtın (modelin düşünme payı dahil) en fazla uzunluğu.</summary>
        public const int EnFazlaJeton = 8192;

        public const string AnahtarYokMesaji =
            "Yapay zeka için API anahtarı girilmemiş. Ayarlar → Yapay Zeka'dan Gemini API anahtarını gir.";

        private const string Adres = "https://generativelanguage.googleapis.com/v1beta/models/";
        private const string AnahtarBasligi = "x-goog-api-key";

        // Uygulama boyunca tek HttpClient (her istekte yenisini açmak bağlantıları tüketir).
        private static readonly HttpClient OrtakIstemci = new() { Timeout = Timeout.InfiniteTimeSpan };

        private readonly HttpClient _istemci;
        private readonly string _anahtar;

        /// <param name="isleyici">Testler internete çıkmamak için sahte bir işleyici verir.</param>
        public GeminiSaglayici(string? apiAnahtari, string? model = null, HttpMessageHandler? isleyici = null)
        {
            _anahtar = (apiAnahtari ?? string.Empty).Trim();
            Model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();
            _istemci = isleyici == null
                ? OrtakIstemci
                : new HttpClient(isleyici, disposeHandler: false) { Timeout = Timeout.InfiniteTimeSpan };
        }

        public string Model { get; }

        public string Ad => $"Gemini ({Model})";

        /// <summary>Bir isteğin yanıtı için beklenen en uzun süre.</summary>
        public TimeSpan ZamanAsimi { get; init; } = TimeSpan.FromSeconds(90);

        public async Task<string> YanitlaAsync(YapayZekaIstegi istek, CancellationToken iptal = default)
        {
            if (_anahtar.Length == 0)
                throw new YapayZekaHatasi(AnahtarYokMesaji);
            if (istek.Mesajlar.Count == 0 || !istek.Mesajlar[^1].Kullanicidan)
                throw new ArgumentException("İsteğin son mesajı kullanıcının olmalı.", nameof(istek));

            // Önce kısa düşünme düzeyiyle (yanıt daha çabuk gelir). Model bu ayarı tanımıyorsa ayarsız yeniden denenir.
            (HttpStatusCode kod, string govde) = await GonderAsync(IstekGovdesi(istek, dusunmeAyari: true), iptal);
            if (kod == HttpStatusCode.BadRequest && govde.Contains("thinking", StringComparison.OrdinalIgnoreCase))
                (kod, govde) = await GonderAsync(IstekGovdesi(istek, dusunmeAyari: false), iptal);

            if ((int)kod < 200 || (int)kod > 299)
                throw new YapayZekaHatasi(HataMesaji(kod, govde));
            return YanitMetni(govde);
        }

        /// <summary>generateContent isteğinin JSON gövdesi.</summary>
        internal static string IstekGovdesi(YapayZekaIstegi istek, bool dusunmeAyari)
        {
            var ayarlar = new JObject { ["maxOutputTokens"] = EnFazlaJeton };
            if (dusunmeAyari)
                ayarlar["thinkingConfig"] = new JObject { ["thinkingLevel"] = "low" };

            var govde = new JObject();
            if (!string.IsNullOrWhiteSpace(istek.Talimat))
                govde["system_instruction"] = new JObject { ["parts"] = new JArray(new JObject { ["text"] = istek.Talimat }) };
            govde["contents"] = new JArray(istek.Mesajlar.Select(m => new JObject
            {
                ["role"] = m.Kullanicidan ? "user" : "model",
                ["parts"] = new JArray(new JObject { ["text"] = m.Metin })
            }));
            govde["generationConfig"] = ayarlar;
            return govde.ToString(Formatting.None);
        }

        private async Task<(HttpStatusCode Kod, string Govde)> GonderAsync(string govde, CancellationToken iptal)
        {
            using var istek = new HttpRequestMessage(HttpMethod.Post, Adres + Uri.EscapeDataString(Model) + ":generateContent");
            istek.Headers.TryAddWithoutValidation(AnahtarBasligi, _anahtar);
            istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");

            using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            sure.CancelAfter(ZamanAsimi);
            try
            {
                using HttpResponseMessage yanit = await _istemci.SendAsync(istek, sure.Token);
                string metin = await yanit.Content.ReadAsStringAsync(sure.Token);
                return (yanit.StatusCode, metin);
            }
            catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
            {
                throw new YapayZekaHatasi("Gemini'den yanıt zamanında gelmedi. Biraz sonra yeniden dene.");
            }
            catch (HttpRequestException ex)
            {
                throw new YapayZekaHatasi("Gemini'ye ulaşılamadı. İnternet bağlantını kontrol et.", ex);
            }
        }

        /// <summary>Başarılı yanıttan modelin metnini çıkarır (düşünme özetleri atlanır).</summary>
        internal static string YanitMetni(string govde)
        {
            JObject kok;
            try
            {
                kok = JObject.Parse(govde);
            }
            catch (JsonException ex)
            {
                throw new YapayZekaHatasi("Gemini'nin yanıtı anlaşılamadı.", ex);
            }

            JToken? aday = (kok["candidates"] as JArray)?.FirstOrDefault();
            var metin = new StringBuilder();
            if (aday?["content"]?["parts"] is JArray parcalar)
            {
                foreach (JToken parca in parcalar)
                {
                    if (parca["thought"]?.Type == JTokenType.Boolean && parca.Value<bool>("thought"))
                        continue;
                    if (parca["text"]?.Type == JTokenType.String)
                        metin.Append(parca.Value<string>("text"));
                }
            }

            string sonuc = metin.ToString().Trim();
            if (sonuc.Length > 0)
                return sonuc;

            string neden = aday?.Value<string>("finishReason") ?? kok["promptFeedback"]?.Value<string>("blockReason") ?? string.Empty;
            throw new YapayZekaHatasi(neden.ToUpperInvariant() switch
            {
                "MAX_TOKENS" => "Yanıt çok uzun olduğu için yarıda kesildi. Soruyu daraltıp yeniden dene.",
                "SAFETY" or "PROHIBITED_CONTENT" or "BLOCKLIST" or "RECITATION" or "SPII" =>
                    "Gemini bu isteği içerik kuralları nedeniyle yanıtlamadı.",
                "" => "Gemini boş yanıt verdi. Yeniden dene.",
                _ => $"Gemini yanıt üretmedi ({neden}). Yeniden dene."
            });
        }

        /// <summary>Hata yanıtını kullanıcının anlayacağı mesaja çevirir.</summary>
        internal string HataMesaji(HttpStatusCode kod, string govde)
        {
            string ayrinti = string.Empty;
            try
            {
                ayrinti = JObject.Parse(govde)["error"]?.Value<string>("message") ?? string.Empty;
            }
            catch (JsonException)
            {
                // Gövde JSON değil (ör. bir ağ geçidinin HTML hata sayfası): ayrıntı gösterilmez.
            }
            ayrinti = Gizle(ayrinti).Trim();
            if (ayrinti.Length > 300)
                ayrinti = ayrinti[..300].TrimEnd() + "…";
            string ek = ayrinti.Length > 0 ? $"\n\nGemini'nin mesajı: {ayrinti}" : string.Empty;

            bool anahtarSorunu = ayrinti.Contains("API key", StringComparison.OrdinalIgnoreCase);
            return (int)kod switch
            {
                400 when anahtarSorunu => "API anahtarı geçersiz. Ayarlar → Yapay Zeka'dan anahtarı kontrol et." + ek,
                400 => "Gemini isteği kabul etmedi." + ek,
                401 => "API anahtarı kabul edilmedi. Ayarlar → Yapay Zeka'dan anahtarı yeniden gir." + ek,
                403 => "Bu API anahtarının Gemini'yi kullanma izni yok." + ek,
                404 => $"\"{Model}\" adlı model bulunamadı. Ayarlar → Yapay Zeka'dan model adını değiştir." + ek,
                429 => "Gemini kotası doldu ya da çok sık istek gönderildi. Biraz sonra yeniden dene." + ek,
                >= 500 => $"Gemini şu an yanıt veremiyor (hata {(int)kod}). Biraz sonra yeniden dene.",
                _ => $"Gemini hata verdi (hata {(int)kod})." + ek
            };
        }

        /// <summary>Metinde anahtar geçiyorsa siler (hata mesajı kullanıcıya gösterilir, kayda girebilir).</summary>
        private string Gizle(string metin) =>
            _anahtar.Length > 0 ? metin.Replace(_anahtar, "•••", StringComparison.Ordinal) : metin;
    }
}
