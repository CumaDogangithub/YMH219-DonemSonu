using System.Net;
using System.Net.Http;
using System.Text;
using FilamentDeposu.Services;
using Newtonsoft.Json.Linq;

namespace FilamentDeposu.Tests
{
    /// <summary>
    /// GeminiSaglayici: isteğin biçimi, yanıtın okunması ve hata mesajları. İnternete çıkılmaz; istekler
    /// sahte bir HTTP işleyicisine (<see cref="SahteHttp"/>) gider.
    /// </summary>
    [TestClass]
    public class GeminiSaglayiciTestleri
    {
        private const string Anahtar = "deneme-anahtari-123";

        /// <summary>Gelen istekleri kaydeder, sırayla hazır yanıtları döner.</summary>
        private sealed class SahteHttp : HttpMessageHandler
        {
            private readonly Queue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> _yanitlar = new();

            public List<(string Adres, string? AnahtarBasligi, string Govde)> Istekler { get; } = new();

            public SahteHttp Yanit(HttpStatusCode kod, string govde)
            {
                _yanitlar.Enqueue((_, _) => Task.FromResult(new HttpResponseMessage(kod)
                {
                    Content = new StringContent(govde, Encoding.UTF8, "application/json")
                }));
                return this;
            }

            public SahteHttp Davranis(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> davranis)
            {
                _yanitlar.Enqueue(davranis);
                return this;
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                string govde = request.Content == null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
                request.Headers.TryGetValues("x-goog-api-key", out IEnumerable<string>? basliklar);
                Istekler.Add((request.RequestUri!.ToString(), basliklar?.SingleOrDefault(), govde));
                return await _yanitlar.Dequeue()(request, cancellationToken);
            }
        }

        private static string Metinli(params string[] parcalar) => new JObject
        {
            ["candidates"] = new JArray(new JObject
            {
                ["content"] = new JObject
                {
                    ["role"] = "model",
                    ["parts"] = new JArray(parcalar.Select(p => new JObject { ["text"] = p }))
                },
                ["finishReason"] = "STOP"
            })
        }.ToString();

        private static string Hata(int kod, string mesaj, string durum) => new JObject
        {
            ["error"] = new JObject { ["code"] = kod, ["message"] = mesaj, ["status"] = durum }
        }.ToString();

        private static YapayZekaIstegi Istek(string soru = "Merhaba") =>
            new("Sen bir asistansın.", new[] { new YapayZekaMesaji(true, soru) });

        private static async Task<string> HataMesaji(SahteHttp http, string? model = null)
        {
            var saglayici = new GeminiSaglayici(Anahtar, model, http);
            YapayZekaHatasi hata = await Assert.ThrowsExceptionAsync<YapayZekaHatasi>(() => saglayici.YanitlaAsync(Istek()));
            return hata.Message;
        }

        [TestMethod]
        public async Task IstekDogruAdreseAnahtarBasligiylaGider()
        {
            var http = new SahteHttp().Yanit(HttpStatusCode.OK, Metinli("Selam"));
            var saglayici = new GeminiSaglayici("  " + Anahtar + " ", "gemini-3.5-flash-lite", http);

            string yanit = await saglayici.YanitlaAsync(Istek());

            Assert.AreEqual("Selam", yanit);
            var (adres, baslik, _) = http.Istekler.Single();
            Assert.AreEqual("https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent", adres);
            Assert.AreEqual(Anahtar, baslik, "anahtar başlıkta, boşlukları kırpılmış");
            Assert.IsFalse(adres.Contains(Anahtar), "anahtar adrese yazılmaz");
            Assert.AreEqual("Gemini (gemini-3.5-flash-lite)", saglayici.Ad);
        }

        [TestMethod]
        public async Task IstekGovdesiTalimatiMesajlariVeAyarlariTasir()
        {
            var http = new SahteHttp().Yanit(HttpStatusCode.OK, Metinli("Tamam"));
            var istek = new YapayZekaIstegi("Kısa yanıt ver.", new[]
            {
                new YapayZekaMesaji(true, "İlk soru"),
                new YapayZekaMesaji(false, "İlk yanıt"),
                new YapayZekaMesaji(true, "İkinci soru")
            });

            await new GeminiSaglayici(Anahtar, isleyici: http).YanitlaAsync(istek);

            JObject govde = JObject.Parse(http.Istekler.Single().Govde);
            Assert.AreEqual("Kısa yanıt ver.", (string?)govde["system_instruction"]!["parts"]![0]!["text"]);
            var mesajlar = (JArray)govde["contents"]!;
            CollectionAssert.AreEqual(new[] { "user", "model", "user" }, mesajlar.Select(m => (string?)m["role"]).ToArray());
            Assert.AreEqual("İkinci soru", (string?)mesajlar[2]["parts"]![0]!["text"]);
            Assert.AreEqual(GeminiSaglayici.EnFazlaJeton, (int)govde["generationConfig"]!["maxOutputTokens"]!);
            Assert.AreEqual("low", (string?)govde["generationConfig"]!["thinkingConfig"]!["thinkingLevel"]);
            Assert.IsFalse(http.Istekler.Single().Govde.Contains(Anahtar), "anahtar gövdeye yazılmaz");
        }

        [TestMethod]
        public async Task ModelVerilmezseVarsayilanKullanilir()
        {
            var http = new SahteHttp().Yanit(HttpStatusCode.OK, Metinli("x"));
            var saglayici = new GeminiSaglayici(Anahtar, "  ", http);

            await saglayici.YanitlaAsync(Istek());

            Assert.AreEqual(GeminiSaglayici.VarsayilanModel, saglayici.Model);
            StringAssert.Contains(http.Istekler.Single().Adres, "/models/" + GeminiSaglayici.VarsayilanModel + ":generateContent");
        }

        [TestMethod]
        public async Task YanitParcalariBirlestirilirDusunmeOzetleriAtlanir()
        {
            string govde = new JObject
            {
                ["candidates"] = new JArray(new JObject
                {
                    ["content"] = new JObject
                    {
                        ["parts"] = new JArray(
                            new JObject { ["text"] = "(düşünüyorum)", ["thought"] = true },
                            new JObject { ["text"] = "Kırmızı PLA " },
                            new JObject { ["text"] = "bitmek üzere." })
                    }
                })
            }.ToString();
            var http = new SahteHttp().Yanit(HttpStatusCode.OK, govde);

            string yanit = await new GeminiSaglayici(Anahtar, isleyici: http).YanitlaAsync(Istek());

            Assert.AreEqual("Kırmızı PLA bitmek üzere.", yanit);
        }

        [TestMethod]
        public async Task ModelDusunmeAyariniTanimiyorsaAyarsizYenidenDenenir()
        {
            var http = new SahteHttp()
                .Yanit(HttpStatusCode.BadRequest, Hata(400, "Unknown name \"thinkingLevel\" at 'generation_config.thinking_config'", "INVALID_ARGUMENT"))
                .Yanit(HttpStatusCode.OK, Metinli("Oldu"));

            string yanit = await new GeminiSaglayici(Anahtar, "eski-model", http).YanitlaAsync(Istek());

            Assert.AreEqual("Oldu", yanit);
            Assert.AreEqual(2, http.Istekler.Count);
            Assert.IsNotNull(JObject.Parse(http.Istekler[0].Govde)["generationConfig"]!["thinkingConfig"]);
            Assert.IsNull(JObject.Parse(http.Istekler[1].Govde)["generationConfig"]!["thinkingConfig"]);
        }

        [TestMethod]
        public async Task AnahtarYoksaIstekGonderilmez()
        {
            var http = new SahteHttp();
            var saglayici = new GeminiSaglayici("   ", isleyici: http);

            YapayZekaHatasi hata = await Assert.ThrowsExceptionAsync<YapayZekaHatasi>(() => saglayici.YanitlaAsync(Istek()));

            Assert.AreEqual(GeminiSaglayici.AnahtarYokMesaji, hata.Message);
            Assert.AreEqual(0, http.Istekler.Count);
        }

        [TestMethod]
        public async Task SonMesajKullanicininDegilseIstekReddedilir()
        {
            var istek = new YapayZekaIstegi("x", new[] { new YapayZekaMesaji(false, "yanıt") });
            var saglayici = new GeminiSaglayici(Anahtar, isleyici: new SahteHttp());

            await Assert.ThrowsExceptionAsync<ArgumentException>(() => saglayici.YanitlaAsync(istek));
        }

        [DataTestMethod]
        [DataRow(400, "API key not valid. Please pass a valid API key.", "API anahtarı geçersiz")]
        [DataRow(400, "Invalid JSON payload received.", "Gemini isteği kabul etmedi")]
        [DataRow(401, "Request had invalid authentication credentials.", "API anahtarı kabul edilmedi")]
        [DataRow(403, "Method doesn't allow unregistered callers.", "kullanma izni yok")]
        [DataRow(404, "models/yok is not found for API version v1beta.", "model bulunamadı")]
        [DataRow(429, "Resource has been exhausted (e.g. check quota).", "kotası doldu")]
        [DataRow(503, "The model is overloaded.", "şu an yanıt veremiyor")]
        [DataRow(418, "garip", "hata 418")]
        public async Task HataKodlariAnlasilirMesajaCevrilir(int kod, string sunucuMesaji, string beklenen)
        {
            var http = new SahteHttp().Yanit((HttpStatusCode)kod, Hata(kod, sunucuMesaji, "HATA"));

            string mesaj = await HataMesaji(http, "yok");

            StringAssert.Contains(mesaj, beklenen);
        }

        [TestMethod]
        public async Task HataMesajindaAnahtarGorunmez()
        {
            var http = new SahteHttp().Yanit(HttpStatusCode.Forbidden, Hata(403, $"Key {Anahtar} is blocked.", "PERMISSION_DENIED"));

            string mesaj = await HataMesaji(http);

            Assert.IsFalse(mesaj.Contains(Anahtar), mesaj);
            StringAssert.Contains(mesaj, "•••");
        }

        [TestMethod]
        public async Task JsonOlmayanHataGovdesiSorunCikarmaz()
        {
            var http = new SahteHttp().Yanit(HttpStatusCode.BadGateway, "<html>Bad Gateway</html>");

            string mesaj = await HataMesaji(http);

            StringAssert.Contains(mesaj, "hata 502");
        }

        [DataTestMethod]
        [DataRow("{\"candidates\":[{\"finishReason\":\"MAX_TOKENS\",\"content\":{\"parts\":[]}}]}", "yarıda kesildi")]
        [DataRow("{\"candidates\":[{\"finishReason\":\"SAFETY\"}]}", "içerik kuralları")]
        [DataRow("{\"promptFeedback\":{\"blockReason\":\"PROHIBITED_CONTENT\"}}", "içerik kuralları")]
        [DataRow("{\"candidates\":[]}", "boş yanıt")]
        [DataRow("{\"candidates\":[{\"finishReason\":\"OTHER\"}]}", "OTHER")]
        [DataRow("bu json değil", "anlaşılamadı")]
        public async Task MetinsizYanitNedeniyleBirlikteBildirilir(string govde, string beklenen)
        {
            var http = new SahteHttp().Yanit(HttpStatusCode.OK, govde);

            string mesaj = await HataMesaji(http);

            StringAssert.Contains(mesaj, beklenen);
        }

        [TestMethod]
        public async Task InternetYoksaAnlasilirMesajVerilir()
        {
            var http = new SahteHttp().Davranis((_, _) => throw new HttpRequestException("No such host is known."));

            string mesaj = await HataMesaji(http);

            StringAssert.Contains(mesaj, "ulaşılamadı");
        }

        [TestMethod]
        public async Task YanitGecikirseZamanAsimiBildirilir()
        {
            var http = new SahteHttp().Davranis(async (_, iptal) =>
            {
                await Task.Delay(TimeSpan.FromSeconds(30), iptal);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });
            var saglayici = new GeminiSaglayici(Anahtar, isleyici: http) { ZamanAsimi = TimeSpan.FromMilliseconds(50) };

            YapayZekaHatasi hata = await Assert.ThrowsExceptionAsync<YapayZekaHatasi>(() => saglayici.YanitlaAsync(Istek()));

            StringAssert.Contains(hata.Message, "zamanında gelmedi");
        }

        [TestMethod]
        public async Task KullaniciVazgecerseIptalOlarakBiter()
        {
            var http = new SahteHttp().Davranis(async (_, iptal) =>
            {
                await Task.Delay(TimeSpan.FromSeconds(30), iptal);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });
            using var vazgec = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
            var saglayici = new GeminiSaglayici(Anahtar, isleyici: http);

            try
            {
                await saglayici.YanitlaAsync(Istek(), vazgec.Token);
                Assert.Fail("İptal bekleniyordu.");
            }
            catch (OperationCanceledException)
            {
                // beklenen: vazgeçme hata mesajına çevrilmez
            }
        }
    }
}
