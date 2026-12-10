# YMH219-DonemSonu — Bambu Lab Filament ve Baskı Takip Uygulaması

Bambu Lab yazıcıda yapılan baskıları, hangi filamentin kullanıldığını ve kaç gram harcandığını kaydeden;
her makarada kaç gram filament kaldığını gösteren ve "basacağım model bu makaraya yeter mi?" sorusuna
cevap veren bir Windows masaüstü uygulaması.

YMH 219 Nesne Tabanlı Programlama dersi dönem sonu projesidir.

---

## İçindekiler

1. [Şu an neler var](#şu-an-neler-var)
2. [Kullanılan teknolojiler](#kullanılan-teknolojiler)
3. [Kurulum ve çalıştırma](#kurulum-ve-çalıştırma)
4. [Testler](#testler)
5. [Proje yapısı](#proje-yapısı)
6. [Veritabanı](#veritabanı)
7. [Yol haritası (adım adım görevler)](#yol-haritası-adım-adım-görevler)
8. [Açık kararlar](#açık-kararlar)
9. [Geliştirme notları](#geliştirme-notları)

---

## Şu an neler var

- **Makara deposu:** makara ekle, düzenle, "aynısından ekle", sil. Aynı makaradan birden fazla rulo tek seferde eklenebilir (en fazla 20).
- **Özet kartları:** makara sayısı, toplam kalan filament, az kalanlar (150 g altı), yazıcıdakiler (AMS + harici). Makara, az kalan ve yazıcıdaki kartlarına tıklayınca liste o kayıtlara süzülür.
- **Liste + detay:** solda renk noktalı, doluluk çubuklu liste; sağda seçili makaranın kartı, halka grafikle kalan yüzde ve son baskıları.
- **Marka ve malzeme seçimi:** hazır liste (Generic, Bambu Lab, eSUN, Polymaker, Sunlu, Elegoo, Porima, Microzey). Listede yoksa `+` düğmesiyle yeni marka/malzeme eklenir ve bir sonraki seferde listede çıkar.
- **Hex renk seçici:** renk kutusuna tıklayınca açılan modern seçici — doygunluk/parlaklık alanı, ton çubuğu, `#RRGGBB` kutusu, daha önce kullandığın renkler ve hazır renkler. Renk adı otomatik önerilir.
- **AMS / konum alanı:** her makara için konum: **Rafta**, **Harici** (harici makara tutucu) ya da **AMS yuvası** (A1–D4, 4 ünite × 4 yuva). Bir AMS yuvasında aynı anda tek makara olur; doluysa eski makara otomatik rafa alınır ve kullanıcıya söylenir.
- **"Yetecek mi?" penceresi:** Bambu Studio'da dilimlenmiş `.gcode.3mf` dosyasını seç; plakadaki her filamentin gramı okunur ve renk/türe göre uygun makara önerilir (yazıcıdaki makara öne çıkar). Her makara için sonuç: **Yeter**, **Sınırda** (gereken var ama güvenlik payı yok) ya da **Yetmez** (kaç gram eksik). Filamentler elle de eklenebilir.
- **Güvenlik payı:** varsayılan %10; ana penceredeki ayarlar düğmesinden ya da "Yetecek mi?" penceresinden değiştirilir.
- **Baskı kaydı:** "Yetecek mi?" penceresinde baskının sonucunu (Tamamlandı / Başarısız / İptal edildi ve harcanan %) seçip kaydedince gramlar makaralardan düşülür. Çok renkli (AMS) baskıda her makara için ayrı filament satırı tutulur.
- **Baskı geçmişi:** tüm baskılar tablo halinde (durum Türkçe; çok renkli baskıda her makaranın rengi görünür). Seçili baskı silinebilir; silinince düşülen gramlar makaralara geri eklenir. **"Bambu Studio'da aç"** düğmesi, baskının `.gcode.3mf` dosyasını Bambu Studio'da açar.
- **Excel'e aktarma:** makara listesi `.xlsx` olarak dışa aktarılır (marka, malzeme, renk, konum, gramlar, not…).
- **Yazıcıyla canlı bağlantı:** Ayarlar'a yazıcının IP adresi, seri numarası ve erişim kodu girilince uygulama yazıcıya yerel ağdan (MQTT, TLS) bağlanır. Ana ekrandaki **yazıcı şeridi** baskı durumunu, yüzdeyi, kalan süreyi, katmanı, nozul/tabla sıcaklıklarını ve AMS yuvalarının renklerini canlı gösterir; fareyle yuvanın üstüne gelince malzemesi görünür. Yazıcıya komut gönderilmez, LAN Only modu gerekmez. Erişim kodu Windows DPAPI ile şifreli saklanır; bağlantı koparsa uygulama kendisi yeniden bağlanır.
- **AMS'den oku:** yazıcı şeridindeki **AMS'den oku** düğmesi, yazıcının AMS yuvalarında bildirdiği tür ve rengi uygulamadaki makaraların konumlarıyla karşılaştırır; düğmede uyuşmayan yuva sayısı yazar, şeritte o yuvaların renginde turuncu nokta çıkar. Pencerede her yuvanın durumu (**Uyuşuyor**, **Farklı**, **Uygulamada yok**, **Yazıcıda boş**) ve önerisi görünür: raftaki uygun makarayı yuvaya koy, yazıcının boş bildirdiği yuvadaki makarayı rafa al ya da uygun makara yoksa o yuva için yeni makara ekle (malzeme ve renk yazıcıdan dolu gelir). Taşıma ve rafa alma önerileri tek tek ya da **Önerileri uygula** ile hep birlikte uygulanır.
- **Testler:** servisleri arayüzü açmadan deneyen MSTest projesi (`FilamentDeposu.Tests`); her test kendi geçici veritabanıyla çalışır. Ayrıntı: [Testler](#testler).

## Kullanılan teknolojiler

| Katman | Teknoloji |
|---|---|
| Arayüz | WinForms, .NET 10 (`net10.0-windows`) |
| Bileşenler | DevExpress WinForms 26.1 (WXI teması, turuncu vurgu) |
| Veri | SQLite + Entity Framework Core 10.0.15 |
| Test | MSTest 3.6 (`FilamentDeposu.Tests` projesi) |
| Yazıcı bağlantısı | MQTTnet 5.2 (MQTT 3.1.1 + TLS), Newtonsoft.Json 13, Windows DPAPI |

## Kurulum ve çalıştırma

1. **Gerekenler**
   - Windows 10/11
   - .NET 10 SDK
   - .NET 10 destekleyen Visual Studio (ör. Visual Studio 2026), "Masaüstü geliştirme (.NET)" iş yüküyle
   - DevExpress WinForms 26.1 (lisanslı ya da deneme sürümü; kurulum DevExpress NuGet kaynağını da ekler)
2. Depoyu klonla ve `FilamentDeposu/FilamentDeposu.slnx` dosyasını Visual Studio ile aç. Çözümde iki proje var: `FilamentDeposu` (uygulama) ve `FilamentDeposu.Tests` (testler).
3. NuGet paketleri geri yüklensin (`DevExpress.Win.Design`, `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Sqlite`, `MQTTnet`, `Newtonsoft.Json`; test projesi için `MSTest.TestFramework`, `MSTest.TestAdapter`, `Microsoft.NET.Test.Sdk`).
4. **F5** ile çalıştır (başlangıç projesi `FilamentDeposu` olmalı; değilse Çözüm Gezgini'nde projeye sağ tık → Başlangıç Projesi Olarak Ayarla). İlk açılışta veritabanı (`filament_takip.db`) programın yanında kendiliğinden oluşur.
5. **Yazıcıyı bağlamak için (isteğe bağlı):** ana ekrandaki yazıcı şeridine ya da ayarlar düğmesine tıkla; yazıcı ekranındaki ağ ayarlarında yazan IP adresini, seri numarasını ve erişim kodunu gir, **Bağlantıyı test et**'e bas, sonra **Kaydet**.

## Testler

`FilamentDeposu.Tests` (MSTest) projesi servisleri arayüzü açmadan dener. Her test boş, geçici bir veritabanı dosyasıyla başlar ve test bitince bu dosya silinir; programın kendi `filament_takip.db` dosyasına dokunulmaz.

- **Visual Studio:** Test → Tüm Testleri Çalıştır (**Ctrl+R, A**). Sonuçlar Test Gezgini'nde görünür.
- **Komut satırı:** depo klasöründe `dotnet test FilamentDeposu.Tests`

| Test sınıfı | Neyi dener |
|---|---|
| `VeritabaniYukseltmeTestleri` | Yeni veritabanı oluşturma; eski sürüm veritabanlarını veri kaybetmeden yükseltme |
| `MakaraServisiTestleri` | Makara ekleme ve doğrulama mesajları, çoklu rulo, düzenleme, silme, AMS yuva kuralları |
| `KatalogServisiTestleri` | Marka/malzeme listeleri, özel marka/malzeme ekleme |
| `YaziciKonumuTestleri` | Rafta / Harici / AMS A1–D4 konum kuralları ve adları |
| `RenkDonusumuTestleri` | Renk seçicinin hex ⇄ HSV dönüşümünün kayıpsız olması |
| `BaskiDosyasiOkuyucuTestleri` | `.gcode.3mf` okuma (gerçek X2D dosyasının değerleri), çok plakalı dosya, hatalı dosyalar |
| `YeterlilikTestleri` | "Yetecek mi?" hesabı ve güvenlik payı, dosyadaki filamente makara önerme, kayıt doğrulama |
| `BaskiKaydiTestleri` | Baskı kaydında gramların düşmesi, silinince geri eklenmesi, baskı geçmişi |
| `AyarServisiTestleri` | Güvenlik payı ayarı |
| `YaziciRaporuTestleri` | Yazıcı raporlarını (MQTT JSON) birleştirme ve okuma: tek ve çift nozul, gerçek X2D raporu, kısmi güncelleme, boşalan AMS yuvası |
| `YaziciAyarServisiTestleri` | Yazıcı ayarlarının doğrulanması; erişim kodunun şifreli saklanması (DPAPI testleri yalnızca Windows'ta çalışır) |
| `YaziciBaglantisiTestleri` | MQTT/TLS bağlantısı, hata mesajları (yanlış kod, başka cihazın sertifikası, ulaşılamayan yazıcı), kopunca yeniden bağlanma — bilgisayarın içinde çalışan sahte yazıcıyla (`SahteYazici`) |
| `AmsKarsilastirmaTestleri` | "AMS'den oku" karşılaştırması: aynı tür + yakın renk, farklı tür/renk, uygulamada olmayan yuvaya raftaki makarayı önerme, yer değiştiren makaralar, yazıcıda boş yuva ve olmayan AMS ünitesi, önerileri uygulayınca her yuvanın uyuşması |

## Proje yapısı

```
FilamentDeposu/
├─ Program.cs                  Uygulama girişi, tema ve yazı tipi ayarları
├─ Form1.cs / .Designer.cs     Ana pencere: özet kartları, makara listesi, detay paneli
├─ Tema.cs                     Renkler, yazı tipleri, simgeler, çizim yardımcıları
├─ RenkDonusumu.cs             RGB ⇄ HSV dönüşümü (renk seçici için)
├─ TurkceYerellestirme.cs      DevExpress yazılarını Türkçeye çevirir (Evet/Hayır, Bul, sağ tık menüsü)
├─ Data/
│  └─ AppDbContext.cs          EF Core bağlamı (SQLite) ve veritabanı dosyasının yolu
├─ Models/
│  ├─ Spool.cs                 Makara (marka, malzeme, renk, gramlar, konum…)
│  ├─ PrintJob.cs              Baskı kaydı (model, dosya, plaka, süre, durum, toplam gram)
│  ├─ PrintJobFilament.cs      Baskıda bir makaradan harcanan filament (baskı + filament satırı)
│  ├─ AppSetting.cs            Uygulama ayarı (anahtar → değer)
│  ├─ PrinterConfig.cs         Yazıcı bağlantı ayarları (erişim kodu şifreli)
│  ├─ CatalogEntry.cs          Kullanıcının eklediği marka/malzeme
│  ├─ FilamentKatalogu.cs      Hazır marka → malzeme listesi ve renk paleti
│  ├─ YaziciDurumu.cs          Yazıcının canlı durumu (baskı, sıcaklıklar, AMS yuvaları)
│  └─ YaziciKonumu.cs          Rafta / Harici / AMS A1–D4 konum kuralları
├─ Services/
│  ├─ SpoolService.cs          Makara işlemleri, doğrulama, AMS yuva kuralları, veritabanı yükseltme
│  ├─ KatalogService.cs        Marka/malzeme listesi ve özel kayıt ekleme
│  ├─ BaskiService.cs          Baskı geçmişi, kaydet (gram düş) / sil (geri ekle), "Yetecek mi?" hesabı, makara eşleştirme
│  ├─ BaskiDosyasiOkuyucu.cs   .gcode.3mf okuyucu (Metadata/slice_info.config)
│  ├─ AyarService.cs           Ayarlar (güvenlik payı)
│  ├─ BambuStudio.cs           Bambu Studio'yu bulur (kayıt defteri / Program Files) ve dosyayı onunla açar
│  ├─ YaziciAyarService.cs     Yazıcı bağlantı ayarları; erişim kodunu DPAPI ile şifreler
│  ├─ YaziciBaglantisi.cs      MQTT/TLS ile yazıcıya bağlanır, raporları dinler, kopunca yeniden bağlanır
│  ├─ YaziciRaporu.cs          Yazıcı raporlarını (JSON) birleştirir ve özetler (tek / çift nozul)
│  └─ AmsKarsilastirma.cs      AMS yuvalarını makaralarla karşılaştırır; öneri üretir ve uygular ("AMS'den oku")
└─ Forms/
   ├─ FilamentEkleForm.cs      Makara ekle / düzenle penceresi
   ├─ BaskiForm.cs             "Yetecek mi?" ve baskı kaydı penceresi
   ├─ BaskiGecmisiForm.cs      Baskı geçmişi penceresi (baskı silme)
   ├─ AyarlarForm.cs           Ayarlar: güvenlik payı ve yazıcı bağlantısı (test et)
   ├─ AmsOkuForm.cs            "AMS'den oku" penceresi: yuva yuva karşılaştırma ve öneriler
   ├─ AmsYuvaSatiri.cs         AMS penceresindeki yuva satırı (özel çizim)
   ├─ HexRenkSecici.cs         Açılır hex renk seçici (özel çizim)
   ├─ MakaraOnizleme.cs        Makara kartı (özel çizim)
   ├─ OzetKarti.cs             Özet kartı (özel çizim)
   ├─ RenkKutusu.cs            Yuvarlak renk noktası
   └─ YaziciSeridi.cs          Ana ekrandaki canlı yazıcı şeridi ve "AMS'den oku" düğmesi (özel çizim)

FilamentDeposu.Tests/
├─ FilamentDeposu.Tests.csproj MSTest projesi; FilamentDeposu projesine başvurur
├─ TestAltyapisi.cs            Her teste geçici veritabanı; eski sürüm şemaları
├─ SahteYazici.cs             Testler için sahte Bambu yazıcısı (TLS'li küçük MQTT sunucusu)
└─ *Testleri.cs                Servis başına bir test sınıfı (bkz. Testler)
```

## Veritabanı

Dosya: `filament_takip.db` (programın çalıştığı klasörde). Tablolar:

| Tablo | İçerik |
|---|---|
| `Spools` | Makaralar. Silinen makara gerçekten silinmez, `IsActive = 0` yapılır (baskı geçmişi bozulmasın diye). |
| `PrintJobs` | Baskılar: model adı, dosya adı ve tam yolu, plaka no, tahmini süre, toplam tahmini ve harcanan gram, durum (`Running`, `Completed`, `Failed`, `Cancelled`), başlangıç/bitiş. `SpoolId` ilk filament satırının makarasıdır. |
| `PrintJobFilaments` | Baskı + filament satırları: hangi baskıda hangi makaradan kaç gram (tahmini ve düşülen), dosyadaki filament no, tür ve renk. |
| `AppSettings` | Ayarlar (`GuvenlikPayiYuzde` → `10`). |
| `PrinterConfigs` | Yazıcı bağlantı bilgileri: IP adresi, seri numarası, erişim kodu (Windows DPAPI ile şifreli; düz metin tutulmaz). Uygulama ilk satırı kullanır. |
| `CatalogEntries` | Kullanıcının eklediği marka/malzemeler (`Material` boşsa yalnız marka). |

**`Spools.Slot` (konum) değerleri**

| Değer | Anlamı |
|---|---|
| `""` | Rafta |
| `EXT` | Harici makara tutucu |
| `A1` … `D4` | AMS ünitesi (A–D) ve yuvası (1–4) |

`IsLoaded` alanı konumdan türetilir: konum boş değilse `1`.

**Eski veritabanı yükseltme:** Uygulama açılırken eksik sütunlar (`Spools`: `ColorHex`, `Diameter`, `Note`, `IsLoaded`, `Slot`;
`PrintJobs`: `FinishedAt`, `FileName`, `FilePath`, `PlateIndex`, `EstimatedSeconds`, `Note`) ve eksik tablolar (`CatalogEntries`,
`PrintJobFilaments`, `AppSettings`) eklenir; içerideki kayıtlar silinmez. Konum sütunu yeni eklendiğinde, önceden "yazıcıda"
işaretli makaralar **Harici** konumuna alınır. Filament satırları tablosu yeni oluşturulduğunda eski her baskı, kendi makarasıyla
tek satırlık kayda çevrilir.

**Gram hesabı:** Baskı kaydedilince her makaradan o makaraya giden satırların toplamı düşülür (makara 0 g'ın altına inmez).
Başarısız / iptal edilen baskıda düşülen gram = tahmini gram × harcanan %. Baskı silinince düşülen gram geri eklenir
(makaranın toplam ağırlığını aşmaz).

---

## Yol haritası (adım adım görevler)

İşaretli kutular tamamlandı. Her adım bitince commit atılması önerilir.

### Aşama 1 — Proje iskeleti ✅

- [x] 1.1 WinForms .NET 10 projesini oluştur, DevExpress'i ekle
- [x] 1.2 EF Core + SQLite, `AppDbContext`
- [x] 1.3 Modeller: `Spool`, `PrintJob`, `PrinterConfig`
- [x] 1.4 Veritabanını ilk açılışta oluştur, eski sürümü veri kaybetmeden yükselt

### Aşama 2 — Makara yönetimi ✅

- [x] 2.1 Makara ekle / düzenle / aynısından ekle
- [x] 2.2 Toplu ekleme (adet), not alanı (en fazla 50 karakter)
- [x] 2.3 Silme (pasife alma), çoklu seçimle silme
- [x] 2.4 Az kalan uyarısı (150 g altı)
- [x] 2.5 Excel'e aktarma

### Aşama 3 — Arayüz ✅ (kapanış adımları kaldı)

- [x] 3.1 Özet + liste + detay düzeni, turuncu vurgu, açık tema
- [x] 3.2 Marka/malzeme seçim kutuları; listede yoksa özel marka/malzeme ekleme
- [x] 3.3 Baskı geçmişi penceresi
- [x] 3.4 **AMS / konum alanı:** Rafta / Harici / AMS A1–D4; ekleme penceresinde konum düğmeleri + yuva listesi (doluluğu gösterir), ana pencerede "Konum" menüsü
- [x] 3.5 **Hex renk seçici:** renk kutusuna tıklayınca açılan doygunluk/parlaklık alanı, ton çubuğu, hex kutusu, kullanılan + hazır renkler
- [ ] 3.6 Visual Studio'da derle ve elle dene:
  - [ ] Yeni makara ekle → renk seçiciden renk seç, hex kutusuna elle kod yaz
  - [ ] Konum: AMS seç → dolu bir yuvayı seç, alttaki "rafa alınacak" uyarısını gör, kaydet
  - [ ] Ana pencerede "Konum" menüsünden makarayı başka yuvaya taşı
  - [ ] Excel'e aktar, "Konum" sütununu kontrol et
  - [ ] Windows ölçeklendirmesi %100 / %125 / %150'de görünümü kontrol et
- [ ] 3.7 `.vs`, `obj` ve `FilamentDeposu.csproj.user` dosyalarını git takibinden çıkar (`.gitignore` zaten var, ama bu dosyalar daha önce eklenmiş)
- [ ] 3.8 Ekran görüntülerini `docs/` klasörüne koy ve bu README'ye ekle

### Aşama 4 — Baskı kaydı ve "Yetecek mi?" raporu ✅ (deneme adımı kaldı)

- [x] 4.1 `PrintJob` modelini genişlet: dosya adı, plaka no, bitiş zamanı, tahmini süre, not; çok renkli baskı için `PrintJobFilament` (baskı + filament satırları)
- [x] 4.2 Veritabanı yükseltmesi: yeni sütunlar ve tablolar; eski baskılar tek satırlık kayda çevrilir
- [x] 4.3 `.3mf` okuyucu: `.gcode.3mf` dosyasını ZIP olarak aç, `Metadata/slice_info.config` içinden plaka başına süre ve her filament için `used_g`, tür, renk
- [x] 4.4 **"Yetecek mi?" penceresi:** dosya → plaka → filament satırları; makarada kalan gram ve Yeter / Sınırda / Yetmez sonucu; altta renkli sonuç bandı
- [x] 4.5 Eşleştirme: dosyadaki tür + renk ↔ makara (yazıcıdaki makara öne çıkar); bulunamazsa elle seçilir
- [x] 4.6 Baskı kaydı: dosyadan ya da elle eklenen satırlarla; durum Tamamlandı / Başarısız / İptal edildi ve harcanan %
- [x] 4.7 Kaydedilince gramlar makaralardan düşer; baskı geçmişinden silinince geri eklenir
- [x] 4.8 Güvenlik payı ayarı (%10 varsayılan) ve Ayarlar penceresi
- [ ] 4.9 Visual Studio'da derle ve elle dene:
  - [x] Ana pencerede "Yetecek mi?" → Bambu Studio'dan dışa aktarılan `.gcode.3mf` (FlexiHeartV2 EC, X2D, 2 filament) seçildi; süre ve gramlar Bambu Studio ile aynı (4 sa 14 dk, 2,17 g + 46,01 g)
  - [x] Dilimlenmemiş proje `.3mf` dosyası seçilince açıklayıcı uyarı çıkıyor
  - [x] Makara seçimi (tek tıkla açılan liste) ve sonuç bandı: Yeter / Sınırda / Yetmez
  - [ ] Çok plakalı bir dosyada plaka değiştir
  - [x] "Filament ekle" ile elle satır ekle, gram yaz (virgüllü gram da çalışıyor)
  - [x] Güvenlik payını değiştir (%20) ve geri al (%10)
  - [x] Baskıyı kaydet (Başarısız, %50) → gramlar makaralardan düştü, detaydaki "Son baskılar"da görünüyor
  - [x] Baskı geçmişinden sil → gramlar tam olarak geri geldi
- [x] 4.10 Servis testlerini depoya ekle (ayrı test projesi: okuyucu, eşleştirme, yeterlilik, kaydet/sil) (dal: `feature/servis-testleri`)
  - [x] `FilamentDeposu.Tests` (MSTest) projesi çözüme eklendi; her test kendi geçici veritabanıyla çalışır (`AppDbContext.VeritabaniYolu`)
  - [x] Okuyucu, eşleştirme, yeterlilik, kaydet/sil; ayrıca veritabanı yükseltme, makara, katalog, konum ve renk dönüşümü testleri
  - [x] Türkçe bölge ayarında (tr-TR: ondalık virgül, İ/ı harfleri) da geçiyor
  - [x] Visual Studio'da Test Gezgini'nden çalıştırıldı: 83 testin hepsi geçti
- [x] 4.11 Baskı geçmişinde **"Bambu Studio'da aç"** düğmesi (dal: `feature/bambu-studioda-ac`)
  - [x] Baskı kaydına dosyanın tam yolu (`FilePath`) eklendi; eski kayıtlarda boş kalır
  - [x] Bambu Studio kayıt defterinden ya da `Program Files\Bambu Studio` klasöründen bulunur
  - [x] Dosya yolu yoksa, dosya taşınmışsa ya da Bambu Studio kurulu değilse anlaşılır uyarı

### Aşama 5 — Yazıcıyla canlı bağlantı (MQTT) — bağlantı, canlı durum ve AMS'den oku ✅

- [x] 5.1 Yazıcı ayarları penceresi: IP adresi, erişim kodu, seri numarası; bağlantıyı test et düğmesi (Ayarlar penceresinde "Yazıcı bağlantısı" bölümü)
- [x] 5.2 Erişim kodunu Windows DPAPI ile şifreli sakla (veritabanında düz metin olmasın)
- [x] 5.3 Yazıcı ayarı: durumu okumak için LAN Only / Geliştirici Modu **gerekmiyor**; Bambu'nun yetkilendirme sistemi yalnızca yazıcıya komut göndermeyi kısıtlıyor. Yazıcı bulut modunda kaldı (LAN Only kapalı, Bambu Handy çalışıyor)
- [x] 5.4 MQTTnet ile yazıcıya TLS (port 8883) üzerinden bağlan, `device/<seri>/report` konusunu dinle, açılışta tam durum iste (dal: `feature/yazici-baglantisi`)
  - [x] X2D ile denendi: bağlantı testi "Hazır · AMS'de 4/4 yuva dolu"; nozul/tabla sıcaklıkları ve AMS renkleri yazıcıdakiyle aynı
  - [x] TLS sertifikasındaki ad (CN) seri numarasıyla karşılaştırılır; başka bir cihaza erişim kodu gönderilmez
  - [x] Yanlış erişim kodunda yeniden denenmez, açıklayıcı hata gösterilir
- [x] 5.5 Canlı durum kartı: baskı adı, yüzde, kalan süre, katman, nozul/tabla sıcaklığı (ana ekranda özet kartlarının altındaki şerit; AMS ve harici yuvaların renkleri de görünür)
- [x] 5.6 **"AMS'den oku":** yazıcının bildirdiği AMS yuvalarındaki tür/renk bilgisini uygulamadaki makaralarla eşleştir, farkları göster (dal: `feature/ams-oku`)
  - [x] Şeritte **AMS'den oku** düğmesi (uyuşmayan yuva sayısı); uyuşmayan yuvaların renginde turuncu nokta, fareyle üstüne gelince farkın açıklaması
  - [x] Pencerede yuva yuva: yazıcıdaki filament, uygulamadaki makara, durum ve öneri (yuvaya koy / rafa al / makara ekle)
  - [x] "Makara ekle", makara ekleme penceresini o yuva seçili, yazıcıdaki malzeme ve renkle dolu açar
  - [x] X2D ile denendi (yalnızca görüntüleme): A4 uyuşuyor; A1 (PA-CF) ve A2 (mavi PLA) uygulamada yok; A3'te yalnızca renk farklı (yazıcıda açık gri, uygulamada beyaz), yazıcıdaki rengi düzeltme hatırlatılıyor
  - [x] Visual Studio'da Test Gezgini'nden çalıştırıldı: 155 testin hepsi geçti
- [ ] 5.7 Baskı başlayınca otomatik `PrintJob` kaydı aç (durum `Running`); baskı dosyasını yazıcıdan FTPS ile indirip gramları oku (4.3'teki okuyucu)
- [ ] 5.8 Baskı bitince gramı otomatik düş; iptal/başarısız baskıda ilerleme yüzdesine göre düş
- [ ] 5.9 Baskı başında filament yetmeyecekse uyarı ver (Windows bildirimi)
- [ ] 5.10 Sistem tepsisinde arka planda çalışma (pencere kapanınca tepsiye küçülsün)
- [x] 5.11 Bağlantı koptuğunda yeniden bağlanma ve durum göstergesi (5, 10, 20, 40, sonra 60 sn arayla dener; şeritte renkli durum noktası, bağlantı yokken son veriler soluk)

### Aşama 6 — Raporlar ve teslim

- [ ] 6.1 Raporlar penceresi (DevExpress grafikleri): aylık harcanan gram, malzeme ve renk dağılımı, başarısız baskı oranı
- [ ] 6.2 Raporu PDF / Excel olarak dışa aktar
- [ ] 6.3 Veritabanını `%LocalAppData%\FilamentDeposu` altına taşı; yedekle / geri yükle
- [ ] 6.4 Yayın: `dotnet publish` ile kurulabilir çıktı
- [ ] 6.5 `v1.0` sürümünü etiketle
- [ ] 6.6 Dönem sonu raporu ve sunum (ekran görüntüleri, sınıf diyagramı)

## Açık kararlar

Bu konular netleşmeden ilgili adımlara geçilmeyecek:

- **Baskı dosyasını yazıcıdan indirme (5.7):** Bambu, FTP'yi Geliştirici Modunun açtığı kanallar arasında sayıyor; LAN Only kapalıyken yazıcının FTPS'ine erişilip erişilemediği 5.7'den önce denenecek.
- **Harici makara sayısı:** X2D için aynı anda kaç harici makara olabilir; şu an "Harici" konumuna sınırsız makara konabiliyor. (Yazıcı iki harici yuva bildiriyor: 254 ve 255.)
- **Windows ile başlama:** Uygulama bilgisayar açılınca kendiliğinden başlasın mı? (5.10)

Verilen kararlar:

- **Çok renkli (AMS) baskılar:** bir baskı kaydı + her makara için ayrı filament satırı (`PrintJobFilaments`).
- **Güvenlik payı:** varsayılan %10, Ayarlar'dan değiştirilebilir (%0–%50).
- **Yazıcı bağlantısı:** yazıcı bulut modunda kalır (LAN Only kapalı); uygulama yerel MQTT'den yalnızca durumu okur, Geliştirici Modu gerekmez.

## Geliştirme notları

- **Git çalışma düzeni:** Her yeni özellik kendi dalında (`feature/<kısa-ad>`) geliştirilip o dal push'lanır; `main`'e GitHub'da birleştirilir. Yalnızca o anki görevle ilgili küçük düzeltmeler bulunulan dalda yapılır.

- **Visual Studio tasarımcısı:** Özel çizimli kontroller (`OzetKarti`, `MakaraOnizleme`, `HexRenkSecici`, `RenkKutusu`, `YaziciSeridi`) kodda oluşturulup tasarımcıdaki boş `Panel`'lere eklenir. Tasarımcı bu kontrolleri `.Designer.cs` içinde tutunca silebiliyor; bu yüzden `.Designer.cs` dosyalarına özel kontrol ya da metot çağrısı eklenmemeli.
- **Özel kontrol özellikleri:** Özel kontrollerde dışarıdan atanabilen her özelliğe `[Browsable(false)]` + `[DesignerSerializationVisibility(Hidden)]` ya da `[DefaultValue(...)]` eklenmeli; yoksa derleme WFO1000 hatası verir.
- **Renk seçici açılır penceresi:** `popRenkPaneli` tasarımcıda formun sağında görünür; çalışırken yalnızca renk kutusuna tıklayınca açılır.
- **`System.IO` otomatik gelmez:** Windows Forms projelerinde `System.IO` ve `System.Net.Http` örtük `using` listesinde yoktur. `Path`, `File`, `Stream`, `IOException` kullanan dosyanın başına `using System.IO;` yazılmalı.
- **Formun ilk sınıf olması:** Visual Studio tasarımcısı bir `.cs` dosyasındaki ilk sınıfı açar. Bu yüzden `BaskiForm.cs` içindeki satır sınıfı (`BaskiFormSatiri`) dosyanın sonundadır; forma yeni sınıf eklerken de formdan sonra yaz.
- **Veritabanı değişiklikleri:** Modele yeni sütun eklendiğinde `SpoolService.VeritabaniniHazirla()` içine `SutunEkle(...)` satırı eklenmeli; `EnsureCreated` var olan veritabanını güncellemez.
- **Testler:** Servislere yeni bir kural eklenince `FilamentDeposu.Tests` içindeki ilgili sınıfa test de eklenmeli (veritabanı değişikliğinde `VeritabaniYukseltmeTestleri`). Testler veritabanı yolunu (`AppDbContext.VeritabaniYolu`) her test için geçici bir dosyaya çevirir; bu yol statik olduğundan testler sırayla çalışır (`[assembly: DoNotParallelize]`).
- **Yazıcı (MQTT):** Bağlantı TLS, port 8883, kullanıcı `bblp`, parola = erişim kodu. Abone olunan konu `device/<seri>/report`; açılışta `device/<seri>/request` konusuna `pushall` gönderilir. Yazıcı sonra yalnızca değişen alanları gönderir; `YaziciRaporu.Birlestir` bunları biriken duruma ekler. Biriken ham durum, veritabanının yanındaki `yazici_son_durum.json` dosyasına yazılır (alan adlarını incelemek için; `bin/` içinde olduğundan git'e girmez).
- **X2D alanları:** nozullar `device.extruder.info` listesinde (id 0: sağ, id 1: sol; `temp` paketli: alt 16 bit anlık, üst 16 bit hedef sıcaklık), harici makaralar `vir_slot` listesinde (254, 255), AMS ünitesinin bağlı olduğu nozul `info` alanının 8–11. bitlerinde, hazne sıcaklığı `device.ctc`'de. Tek nozullu yazıcılarda `nozzle_temper` ve `vt_tray` kullanılır.
- **AMS karşılaştırması (`AmsKarsilastirma`):** Yalnızca AMS yuvaları (A1–D4) karşılaştırılır; harici makaralar (bilgisi yazıcıda elle girilir) ve uygulamada konumu olmayan AMS HT yuvaları karşılaştırılmaz. Tür eşleşmesi "Yetecek mi?" eşleştirmesindeki tür puanıyla yapılır; renkler RGB uzaklığı 60 ve altındaysa aynı sayılır (renk bildirilmeyen yuvada yalnızca türe bakılır). Öneri adayları raftaki/haricideki makaralar ile uygulamada yanlış yuvada görünen makaralardır (bunlara küçük bir öncelik verilir); her yuvaya puanı en yüksek aday atanır, renk uzaklığı 100'ü geçen makara önerilmez. Yalnızca renk farklıysa makaraya dokunulmaz (RFID'siz makarada AMS rengi yazıcıda elle seçilir). **Önerileri uygula** önce taşımaları, sonra rafa almaları yapar; yeni makara ekleme kullanıcıya bırakılır.
- **Ayarlar açıkken** yazıcı bağlantısı durdurulur ("Bağlantıyı test et" ikinci bir bağlantı açmasın); pencere kapanınca kayıtlı ayarlarla yeniden bağlanılır.
- **DevExpress lisansı:** DevExpress ticari bir kütüphanedir. Depoda DevExpress dosyası bulunmaz; projeyi derlemek için geçerli bir lisans ya da deneme sürümü gerekir.
