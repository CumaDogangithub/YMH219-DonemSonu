using System.Globalization;
using FilamentDeposu.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Bambu Lab yazıcısının MQTT raporlarını (device/&lt;seri&gt;/report konusu) işler.
    ///
    /// Yazıcı "pushall" isteğine tam durumu, sonra yalnızca değişen alanları gönderir. Bu yüzden
    /// gelen her parça biriken duruma eklenir (<see cref="Isle"/>), ekranda gösterilecek özet
    /// <see cref="Coz"/> ile çıkarılır. Tek nozullu (X1/P1/A1) ve çift nozullu (H2D/X2D) yazıcıların
    /// alan adları farklı olduğu için ikisi de okunur.
    /// </summary>
    public static class YaziciRaporu
    {
        /// <summary>tray_now değerleri: yuva yok / harici makara.</summary>
        private const int YuvaYok = 255;

        /// <summary>Harici makaranın sanal yuva numarası (tek nozulda vt_tray, çift nozulda vir_slot'taki ilk harici).</summary>
        private const int HariciYuva = 254;

        /// <summary>
        /// Gelen mesajın "print" bölümünü biriken duruma ekler.
        /// Mesaj JSON değilse ya da "print" bölümü yoksa (ör. sürüm bilgisi cevabı) false döner.
        /// </summary>
        public static bool Isle(JObject durum, string mesaj)
        {
            JObject parca;
            try
            {
                parca = JObject.Parse(mesaj);
            }
            catch (JsonReaderException)
            {
                return false;
            }

            if (parca["print"] is not JObject yeni)
                return false;

            if (durum["print"] is not JObject mevcut)
                durum["print"] = mevcut = new JObject();
            Birlestir(mevcut, yeni);
            return true;
        }

        /// <summary>
        /// Parçadaki alanları hedefe yazar. İç nesneler alan alan birleştirilir.
        /// "id" alanlı nesne dizilerinde (AMS üniteleri, yuvalar, nozullar) aynı kimlikli öğe yenisiyle
        /// değiştirilir; yeni öğede iç dizi yoksa (ör. AMS ünitesinin "tray" listesi) eskisi korunur.
        /// </summary>
        public static void Birlestir(JObject hedef, JObject parca)
        {
            foreach (JProperty ozellik in parca.Properties())
            {
                JToken yeni = ozellik.Value;
                JToken? eski = hedef[ozellik.Name];

                if (yeni is JObject yeniNesne && eski is JObject eskiNesne)
                    Birlestir(eskiNesne, yeniNesne);
                else if (yeni is JArray yeniDizi && eski is JArray eskiDizi && KimlikliMi(yeniDizi) && KimlikliMi(eskiDizi))
                    DiziBirlestir(eskiDizi, yeniDizi);
                else
                    hedef[ozellik.Name] = yeni.DeepClone();
            }
        }

        private static bool KimlikliMi(JArray dizi) =>
            dizi.Count > 0 && dizi.All(o => o is JObject nesne && nesne["id"] != null);

        private static void DiziBirlestir(JArray hedef, JArray parca)
        {
            foreach (JObject yeni in parca.Cast<JObject>())
            {
                string kimlik = (string?)yeni["id"] ?? string.Empty;
                JObject? eski = hedef.OfType<JObject>().FirstOrDefault(o => (string?)o["id"] == kimlik);
                var kopya = (JObject)yeni.DeepClone();
                if (eski == null)
                {
                    hedef.Add(kopya);
                    continue;
                }

                foreach (JProperty p in eski.Properties())
                    if (kopya[p.Name] == null && p.Value is JArray)
                        kopya[p.Name] = p.Value.DeepClone();
                eski.Replace(kopya);
            }
        }

        /// <summary>Biriken durumdan ekranda gösterilecek özeti çıkarır.</summary>
        public static YaziciDurumu Coz(JObject durum, BaglantiDurumu baglanti = BaglantiDurumu.Bagli,
                                       string mesaj = "", DateTime? sonRapor = null)
        {
            JObject p = durum["print"] as JObject ?? new JObject();
            return new YaziciDurumu
            {
                Baglanti = baglanti,
                Mesaj = mesaj,
                SonRapor = sonRapor,
                BaskiDurumu = Metin(p["gcode_state"]).ToUpperInvariant(),
                BaskiAdi = Metin(p["subtask_name"]),
                DosyaAdi = Metin(p["gcode_file"]),
                Yuzde = Tam(p["mc_percent"]),
                KalanDakika = Tam(p["mc_remaining_time"]),
                Katman = Tam(p["layer_num"]),
                ToplamKatman = Tam(p["total_layer_num"]),
                HataKodu = Uzun(p["print_error"]) ?? 0,
                GorevNo = GorevNumarasi(p),
                DosyaBaglantisi = Metin(p["url"]),
                PlakaNo = Tam(p["plate_idx"]),
                FilamentYuvalari = FilamentYuvalari(p),
                Nozullar = Nozullar(p),
                Tabla = Ondalik(p["bed_temper"]),
                TablaHedef = Ondalik(p["bed_target_temper"]),
                Hazne = Ondalik(p["chamber_temper"]) ?? PaketliAnlik(p.SelectToken("device.ctc.info.temp")),
                Yuvalar = Yuvalar(p)
            };
        }

        // ---------------------------------------------------------------
        // Baskı görevi: numara ve dosyadaki filamentlerin yuvaları
        // ---------------------------------------------------------------

        /// <summary>
        /// Görev numarası: task_id; yoksa subtask_id ya da job_id. Yazıcı görev yokken "0" gönderebilir,
        /// o zaman boş döner.
        /// </summary>
        private static string GorevNumarasi(JObject p)
        {
            foreach (string alan in new[] { "task_id", "subtask_id", "job_id" })
            {
                string deger = Metin(p[alan]);
                if (deger.Length > 0 && deger != "0" && deger != "-1")
                    return deger;
            }
            return string.Empty;
        }

        /// <summary>
        /// Dosyadaki filamentlerin (1., 2.… sırasıyla) beslendiği yuvalar.
        /// Yeni yazıcılar "ams_mapping2" gönderir: [{"ams_id": 0, "slot_id": 3}, {"ams_id": 255, "slot_id": 0}, …].
        /// Eski biçim "ams_mapping": [3, 254, -1] (ünite × 4 + yuva; 254 harici makara; -1 kullanılmıyor).
        /// </summary>
        private static List<string> FilamentYuvalari(JObject p)
        {
            var yuvalar = new List<string>();
            if (p["ams_mapping2"] is JArray yeni && yeni.Count > 0)
            {
                foreach (JToken eslesme in yeni)
                {
                    int? ams = eslesme is JObject o ? Tam(o["ams_id"]) : null;
                    int? yuva = eslesme is JObject o2 ? Tam(o2["slot_id"]) : null;
                    yuvalar.Add(ams is int a && yuva is int y ? EslemeKonumu(a, y) : string.Empty);
                }
                return yuvalar;
            }

            if (p["ams_mapping"] is JArray eski)
            {
                foreach (JToken eslesme in eski)
                {
                    yuvalar.Add(Tam(eslesme) switch
                    {
                        int n and >= 0 and < 16 => AmsKonumu(n / YaziciKonumu.UniteBasinaYuva, n % YaziciKonumu.UniteBasinaYuva),
                        HariciYuva => YaziciKonumu.Harici,
                        _ => string.Empty
                    });
                }
            }
            return yuvalar;
        }

        /// <summary>
        /// ams_mapping2'deki (ams_id, slot_id) → konum kodu: 0–3 → "A1"…"D4", 128+ → "HT1"…,
        /// 254 → "EXT" (harici makara), 255 → "EXT2" (ikinci harici makara). 255/255: filament kullanılmıyor (boş).
        /// Harici numaraları yazıcının vir_slot listesindeki numaralarla aynıdır.
        /// </summary>
        public static string EslemeKonumu(int ams, int yuva)
        {
            if (ams == HariciYuva)
                return YaziciKonumu.Harici;
            if (ams == YuvaYok)
                return yuva == YuvaYok ? string.Empty : "EXT2";
            return AmsKonumu(ams, yuva);
        }

        // ---------------------------------------------------------------
        // Sıcaklıklar
        // ---------------------------------------------------------------

        /// <summary>
        /// Çift nozullu yazıcılar nozulları "device.extruder.info" listesinde bildirir; "temp" alanı
        /// paketlidir: alt 16 bit anlık, üst 16 bit hedef sıcaklık. Tek nozullu yazıcılarda
        /// nozzle_temper / nozzle_target_temper alanları kullanılır.
        /// </summary>
        private static List<NozulSicakligi> Nozullar(JObject p)
        {
            var nozullar = new List<NozulSicakligi>();
            if (p.SelectToken("device.extruder.info") is JArray bilgiler)
            {
                foreach (JObject nozul in bilgiler.OfType<JObject>())
                {
                    if (Uzun(nozul["temp"]) is not long paket)
                        continue;
                    nozullar.Add(new NozulSicakligi
                    {
                        No = Tam(nozul["id"]) ?? nozullar.Count,
                        Anlik = paket & 0xFFFF,
                        Hedef = (paket >> 16) & 0xFFFF
                    });
                }
            }

            if (nozullar.Count == 0 && Ondalik(p["nozzle_temper"]) is double anlik)
                nozullar.Add(new NozulSicakligi { No = 0, Anlik = anlik, Hedef = Ondalik(p["nozzle_target_temper"]) ?? 0 });

            return nozullar.OrderBy(n => n.No).ToList();
        }

        private static double? PaketliAnlik(JToken? deger) => Uzun(deger) is long paket ? paket & 0xFFFF : null;

        // ---------------------------------------------------------------
        // AMS yuvaları ve harici makaralar
        // ---------------------------------------------------------------

        private static List<YaziciYuvasi> Yuvalar(JObject p)
        {
            var yuvalar = new List<YaziciYuvasi>();
            int? kullanilan = Tam(p.SelectToken("ams.tray_now"));

            if (p.SelectToken("ams.ams") is JArray uniteler)
            {
                foreach (JObject unite in uniteler.OfType<JObject>().OrderBy(u => Tam(u["id"]) ?? 0))
                {
                    int uniteNo = Tam(unite["id"]) ?? 0;
                    if (unite["tray"] is not JArray tepsiler)
                        continue;

                    int? nozul = AmsNozulu(unite["info"]);
                    foreach (JObject tepsi in tepsiler.OfType<JObject>().OrderBy(t => Tam(t["id"]) ?? 0))
                    {
                        int yuvaNo = Tam(tepsi["id"]) ?? 0;
                        string konum = AmsKonumu(uniteNo, yuvaNo);
                        if (konum.Length == 0)
                            continue;
                        // tray_now: 4 yuvalı AMS'de ünite × 4 + yuva, AMS HT'de ünite numarası
                        int genelNo = uniteNo < 128 ? uniteNo * YaziciKonumu.UniteBasinaYuva + yuvaNo : uniteNo;
                        yuvalar.Add(Yuva(tepsi, konum, harici: false, nozul, kullanilan == genelNo));
                    }
                }
            }

            // Harici makaralar: tek nozulda "vt_tray" (254), çift nozulda "vir_slot" listesi (254, 255)
            var hariciler = new List<JObject>();
            if (p["vir_slot"] is JArray sanal)
                hariciler.AddRange(sanal.OfType<JObject>());
            else if (p["vt_tray"] is JObject vt)
                hariciler.Add(vt);

            foreach (JObject harici in hariciler.OrderBy(h => Tam(h["id"]) ?? HariciYuva))
            {
                int id = Tam(harici["id"]) ?? HariciYuva;
                string konum = id == YuvaYok ? "EXT2" : YaziciKonumu.Harici;
                yuvalar.Add(Yuva(harici, konum, harici: true, nozul: null, kullanilan == id && id != YuvaYok));
            }

            return yuvalar;
        }

        /// <summary>
        /// AMS ünitesi + yuva → uygulamadaki konum kodu: ünite 0–3 → A–D, yuva 0–3 → 1–4 ("A1"…"D4").
        /// Tek yuvalı AMS HT üniteleri 128'den başlar → "HT1"… Tanınmayan değerler için boş döner.
        /// </summary>
        public static string AmsKonumu(int unite, int yuva)
        {
            if (unite >= 0 && unite < YaziciKonumu.AmsUniteleri.Length && yuva >= 0 && yuva < YaziciKonumu.UniteBasinaYuva)
                return $"{YaziciKonumu.AmsUniteleri[unite]}{yuva + 1}";
            if (unite >= 128 && unite < 136 && yuva == 0)
                return $"HT{unite - 127}";
            return string.Empty;
        }

        /// <summary>AMS "info" alanı (onaltılık): 8–11. bitler ünitenin bağlı olduğu nozul.</summary>
        private static int? AmsNozulu(JToken? info)
        {
            string metin = Metin(info);
            if (metin.Length == 0 || !long.TryParse(metin, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out long deger))
                return null;
            return (int)((deger >> 8) & 0xF);
        }

        private static YaziciYuvasi Yuva(JObject tepsi, string konum, bool harici, int? nozul, bool kullaniliyor)
        {
            string tur = Metin(tepsi["tray_type"]);
            int? kalan = Tam(tepsi["remain"]);
            return new YaziciYuvasi
            {
                Konum = konum,
                Harici = harici,
                Bos = tur.Length == 0,
                Tur = tur,
                AltTur = Metin(tepsi["tray_sub_brands"]),
                RenkKodu = RenkKodu(Metin(tepsi["tray_color"])),
                // Harici makarada ölçüm yoktur (yazıcı 0 gönderir); AMS'de -1 "bilinmiyor" demektir.
                KalanYuzde = !harici && kalan is >= 0 and <= 100 ? kalan : null,
                FilamentKodu = Metin(tepsi["tray_info_idx"]),
                NozulNo = nozul,
                Kullaniliyor = kullaniliyor
            };
        }

        /// <summary>Yazıcının renk kodu ("F72323FF", sonda saydamlık) → "#F72323". Geçersizse boş.</summary>
        public static string RenkKodu(string ham)
        {
            string kod = ham.Trim().TrimStart('#');
            if (kod.Length < 6 || !kod[..6].All(Uri.IsHexDigit))
                return string.Empty;
            return "#" + kod[..6].ToUpperInvariant();
        }

        // ---------------------------------------------------------------
        // Değer okuma: yazıcı sayıları bazen metin olarak gönderir ("31.7", "0")
        // ---------------------------------------------------------------

        private static string Metin(JToken? deger) =>
            deger is JValue { Value: not null } v ? Convert.ToString(v.Value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty : string.Empty;

        private static double? Ondalik(JToken? deger)
        {
            string metin = Metin(deger);
            return double.TryParse(metin, NumberStyles.Float, CultureInfo.InvariantCulture, out double sayi) && double.IsFinite(sayi)
                ? sayi
                : null;
        }

        private static long? Uzun(JToken? deger) => Ondalik(deger) is double sayi ? (long)Math.Round(sayi) : null;

        private static int? Tam(JToken? deger) =>
            Uzun(deger) is long sayi && sayi >= int.MinValue && sayi <= int.MaxValue ? (int)sayi : null;
    }
}
