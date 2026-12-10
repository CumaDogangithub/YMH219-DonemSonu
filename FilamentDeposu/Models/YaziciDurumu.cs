namespace FilamentDeposu.Models
{
    /// <summary>Uygulamanın yazıcıyla bağlantısı.</summary>
    public enum BaglantiDurumu
    {
        /// <summary>IP adresi, seri numarası ya da erişim kodu girilmemiş.</summary>
        Ayarlanmadi,
        Baglaniyor,
        Bagli,
        /// <summary>Yazıcıya ulaşılamadı ya da bağlantı koptu; biraz sonra yeniden denenir.</summary>
        Koptu,
        /// <summary>Ayar düzeltilmeden çözülmeyecek hata (ör. erişim kodu yanlış); yeniden denenmez.</summary>
        Hata
    }

    /// <summary>Bir nozulun sıcaklığı (°C). Hedef 0 ise nozul ısıtılmıyor.</summary>
    public sealed record NozulSicakligi
    {
        /// <summary>Yazıcının nozul numarası (0'dan başlar). Çift nozulda 0: sağ, 1: sol.</summary>
        public int No { get; init; }
        public double Anlik { get; init; }
        public double Hedef { get; init; }
    }

    /// <summary>Yazıcının bildirdiği bir filament yuvası: AMS yuvası ya da harici makara.</summary>
    public sealed record YaziciYuvasi
    {
        /// <summary>
        /// Uygulamadaki konum kodu (bkz. <see cref="YaziciKonumu"/>): "A1"…"D4" AMS yuvası, "EXT" harici makara.
        /// Uygulamada karşılığı olmayanlar: "HT1"… (tek yuvalı AMS HT), "EXT2" (ikinci harici makara).
        /// </summary>
        public string Konum { get; init; } = string.Empty;
        public bool Harici { get; init; }
        /// <summary>Yuvada filament yok (ya da yazıcı türünü bilmiyor).</summary>
        public bool Bos { get; init; }
        /// <summary>Malzeme türü, ör. "PLA" (tray_type).</summary>
        public string Tur { get; init; } = string.Empty;
        /// <summary>Bambu'nun malzeme adı, ör. "PLA Basic" (tray_sub_brands).</summary>
        public string AltTur { get; init; } = string.Empty;
        /// <summary>"#RRGGBB"; bilinmiyorsa boş.</summary>
        public string RenkKodu { get; init; } = string.Empty;
        /// <summary>AMS'nin tahmini kalan yüzdesi; yalnızca RFID'li Bambu makaralarında güvenilir, bilinmiyorsa null.</summary>
        public int? KalanYuzde { get; init; }
        /// <summary>Bambu Studio'daki filament profil kodu, ör. "GFA00" (tray_info_idx).</summary>
        public string FilamentKodu { get; init; } = string.Empty;
        /// <summary>Çift nozullu yazıcıda yuvanın bağlı olduğu nozul; bilinmiyorsa null.</summary>
        public int? NozulNo { get; init; }
        /// <summary>Şu an bu yuvadan filament besleniyor.</summary>
        public bool Kullaniliyor { get; init; }

        /// <summary>Kartta görünen kısa ad: "A1", "HT1", "Harici", "Harici 2".</summary>
        public string Ad => Konum switch
        {
            YaziciKonumu.Harici => "Harici",
            "EXT2" => "Harici 2",
            _ => Konum
        };
    }

    /// <summary>
    /// Yazıcının son durumunun özeti (MQTT raporlarından çıkarılır, bkz. YaziciRaporu).
    /// Değişmez bir nesnedir; her yeni raporda yenisi oluşturulur.
    /// </summary>
    public sealed record YaziciDurumu
    {
        public BaglantiDurumu Baglanti { get; init; }
        /// <summary>Bağlantıyı açıklayan kısa metin ("Bağlanıyor…", hata mesajı).</summary>
        public string Mesaj { get; init; } = string.Empty;
        /// <summary>Yazıcıdan son rapor gelme zamanı; hiç gelmediyse null.</summary>
        public DateTime? SonRapor { get; init; }

        /// <summary>Yazıcının baskı durumu (gcode_state): IDLE, PREPARE, RUNNING, PAUSE, FINISH, FAILED.</summary>
        public string BaskiDurumu { get; init; } = string.Empty;
        /// <summary>Baskı adı (subtask_name), ör. "Benchy".</summary>
        public string BaskiAdi { get; init; } = string.Empty;
        /// <summary>Yazıcıdaki G-code dosyası (gcode_file).</summary>
        public string DosyaAdi { get; init; } = string.Empty;
        public int? Yuzde { get; init; }
        public int? KalanDakika { get; init; }
        public int? Katman { get; init; }
        public int? ToplamKatman { get; init; }
        /// <summary>Yazıcının hata kodu (print_error); 0: hata yok.</summary>
        public long HataKodu { get; init; }

        /// <summary>Baskı görevinin numarası (task_id); bulut baskısında her baskıda farklıdır. Bilinmiyorsa boş.</summary>
        public string GorevNo { get; init; } = string.Empty;
        /// <summary>
        /// Bulut üzerinden gönderilen baskıda baskı dosyasının (.3mf) indirme bağlantısı (url). Bağlantı
        /// yaklaşık 1 saat geçerlidir; yazıcının kendi belleğinden başlatılan baskıda boş olabilir.
        /// </summary>
        public string DosyaBaglantisi { get; init; } = string.Empty;
        /// <summary>Dosyada basılan plaka (plate_idx, 1'den başlar); bilinmiyorsa null.</summary>
        public int? PlakaNo { get; init; }
        /// <summary>
        /// Dosyadaki her filamentin (1., 2.… sırasıyla) beslendiği yuva: "A1"…"D4", "HT1", "EXT", "EXT2";
        /// o filament kullanılmıyorsa boş (ams_mapping2).
        /// </summary>
        public IReadOnlyList<string> FilamentYuvalari { get; init; } = Array.Empty<string>();

        public IReadOnlyList<NozulSicakligi> Nozullar { get; init; } = Array.Empty<NozulSicakligi>();
        public double? Tabla { get; init; }
        public double? TablaHedef { get; init; }
        public double? Hazne { get; init; }
        /// <summary>AMS yuvaları (A1, A2…) ve harici makaralar, bu sırayla.</summary>
        public IReadOnlyList<YaziciYuvasi> Yuvalar { get; init; } = Array.Empty<YaziciYuvasi>();

        /// <summary>Yazıcıdan en az bir rapor alındı (sıcaklık, yuva gibi bilgiler dolu).</summary>
        public bool VeriVar => SonRapor != null;

        /// <summary>Baskı hazırlanıyor, sürüyor ya da duraklatılmış.</summary>
        public bool BaskiSuruyor => BaskiDurumu is "PREPARE" or "SLICING" or "RUNNING" or "PAUSE";

        public string BaskiDurumuMetni => BaskiDurumuAdi(BaskiDurumu);

        /// <summary>Yazıcının durum kodunun Türkçesi.</summary>
        public static string BaskiDurumuAdi(string? durum) => durum switch
        {
            "IDLE" => "Hazır",
            "INIT" => "Başlatılıyor",
            "PREPARE" => "Hazırlanıyor",
            "SLICING" => "Dilimleniyor",
            "RUNNING" => "Basılıyor",
            "PAUSE" => "Duraklatıldı",
            "FINISH" => "Bitti",
            "FAILED" => "Başarısız",
            null or "" => "Bilinmiyor",
            _ => durum
        };

        public static YaziciDurumu Ayarlanmadi() =>
            new() { Baglanti = BaglantiDurumu.Ayarlanmadi, Mesaj = "Yazıcı bağlantısı ayarlanmadı" };
    }
}
