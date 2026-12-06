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
4. [Proje yapısı](#proje-yapısı)
5. [Veritabanı](#veritabanı)
6. [Yol haritası (adım adım görevler)](#yol-haritası-adım-adım-görevler)
7. [Açık kararlar](#açık-kararlar)
8. [Geliştirme notları](#geliştirme-notları)

---

## Şu an neler var

- **Makara deposu:** makara ekle, düzenle, "aynısından ekle", sil. Aynı makaradan birden fazla rulo tek seferde eklenebilir (en fazla 20).
- **Özet kartları:** makara sayısı, toplam kalan filament, az kalanlar (150 g altı), yazıcıdakiler (AMS + harici). Makara, az kalan ve yazıcıdaki kartlarına tıklayınca liste o kayıtlara süzülür.
- **Liste + detay:** solda renk noktalı, doluluk çubuklu liste; sağda seçili makaranın kartı, halka grafikle kalan yüzde ve son baskıları.
- **Marka ve malzeme seçimi:** hazır liste (Generic, Bambu Lab, eSUN, Polymaker, Sunlu, Elegoo, Porima, Microzey). Listede yoksa `+` düğmesiyle yeni marka/malzeme eklenir ve bir sonraki seferde listede çıkar.
- **Hex renk seçici:** renk kutusuna tıklayınca açılan modern seçici — doygunluk/parlaklık alanı, ton çubuğu, `#RRGGBB` kutusu, daha önce kullandığın renkler ve hazır renkler. Renk adı otomatik önerilir.
- **AMS / konum alanı:** her makara için konum: **Rafta**, **Harici** (harici makara tutucu) ya da **AMS yuvası** (A1–D4, 4 ünite × 4 yuva). Bir AMS yuvasında aynı anda tek makara olur; doluysa eski makara otomatik rafa alınır ve kullanıcıya söylenir.
- **Baskı geçmişi:** tüm baskılar tablo halinde (durum Türkçe: Basılıyor / Tamamlandı / Başarısız).
- **Excel'e aktarma:** makara listesi `.xlsx` olarak dışa aktarılır (marka, malzeme, renk, konum, gramlar, not…).

## Kullanılan teknolojiler

| Katman | Teknoloji |
|---|---|
| Arayüz | WinForms, .NET 10 (`net10.0-windows`) |
| Bileşenler | DevExpress WinForms 26.1 (WXI teması, turuncu vurgu) |
| Veri | SQLite + Entity Framework Core 10.0.15 |
| İleride | MQTTnet (yazıcıyla canlı bağlantı), Newtonsoft.Json |

## Kurulum ve çalıştırma

1. **Gerekenler**
   - Windows 10/11
   - .NET 10 SDK
   - .NET 10 destekleyen Visual Studio (ör. Visual Studio 2026), "Masaüstü geliştirme (.NET)" iş yüküyle
   - DevExpress WinForms 26.1 (lisanslı ya da deneme sürümü; kurulum DevExpress NuGet kaynağını da ekler)
2. Depoyu klonla ve `FilamentDeposu/FilamentDeposu.slnx` dosyasını Visual Studio ile aç.
3. NuGet paketleri geri yüklensin (`DevExpress.Win.Design`, `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.Sqlite`).
4. **F5** ile çalıştır. İlk açılışta veritabanı (`filament_takip.db`) programın yanında kendiliğinden oluşur.

## Proje yapısı

```
FilamentDeposu/
├─ Program.cs                  Uygulama girişi, tema ve yazı tipi ayarları
├─ Form1.cs / .Designer.cs     Ana pencere: özet kartları, makara listesi, detay paneli
├─ Tema.cs                     Renkler, yazı tipleri, simgeler, çizim yardımcıları
├─ RenkDonusumu.cs             RGB ⇄ HSV dönüşümü (renk seçici için)
├─ Data/
│  └─ AppDbContext.cs          EF Core bağlamı (SQLite)
├─ Models/
│  ├─ Spool.cs                 Makara (marka, malzeme, renk, gramlar, konum…)
│  ├─ PrintJob.cs              Baskı kaydı
│  ├─ PrinterConfig.cs         Yazıcı bağlantı ayarları (ileride MQTT için)
│  ├─ CatalogEntry.cs          Kullanıcının eklediği marka/malzeme
│  ├─ FilamentKatalogu.cs      Hazır marka → malzeme listesi ve renk paleti
│  └─ YaziciKonumu.cs          Rafta / Harici / AMS A1–D4 konum kuralları
├─ Services/
│  ├─ SpoolService.cs          Makara işlemleri, doğrulama, AMS yuva kuralları, veritabanı yükseltme
│  ├─ KatalogService.cs        Marka/malzeme listesi ve özel kayıt ekleme
│  └─ BaskiService.cs          Baskı geçmişi sorguları
└─ Forms/
   ├─ FilamentEkleForm.cs      Makara ekle / düzenle penceresi
   ├─ BaskiGecmisiForm.cs      Baskı geçmişi penceresi
   ├─ HexRenkSecici.cs         Açılır hex renk seçici (özel çizim)
   ├─ MakaraOnizleme.cs        Makara kartı (özel çizim)
   ├─ OzetKarti.cs             Özet kartı (özel çizim)
   └─ RenkKutusu.cs            Yuvarlak renk noktası
```

## Veritabanı

Dosya: `filament_takip.db` (programın çalıştığı klasörde). Tablolar:

| Tablo | İçerik |
|---|---|
| `Spools` | Makaralar. Silinen makara gerçekten silinmez, `IsActive = 0` yapılır (baskı geçmişi bozulmasın diye). |
| `PrintJobs` | Baskılar: model adı, makara, tahmini ve gerçek gram, durum, tarih. |
| `PrinterConfigs` | Yazıcı bağlantı bilgileri (henüz kullanılmıyor). |
| `CatalogEntries` | Kullanıcının eklediği marka/malzemeler (`Material` boşsa yalnız marka). |

**`Spools.Slot` (konum) değerleri**

| Değer | Anlamı |
|---|---|
| `""` | Rafta |
| `EXT` | Harici makara tutucu |
| `A1` … `D4` | AMS ünitesi (A–D) ve yuvası (1–4) |

`IsLoaded` alanı konumdan türetilir: konum boş değilse `1`.

**Eski veritabanı yükseltme:** Uygulama açılırken eksik sütunlar (`ColorHex`, `Diameter`, `Note`, `IsLoaded`, `Slot`) ve
`CatalogEntries` tablosu eklenir; içerideki makaralar silinmez. Konum sütunu yeni eklendiğinde, önceden "yazıcıda" işaretli
makaralar **Harici** konumuna alınır.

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

### Aşama 4 — Baskı kaydı ve "Yetecek mi?" raporu

- [ ] 4.1 `PrintJob` modelini genişlet: dosya adı, plaka no, başlangıç/bitiş zamanı, tahmini süre, not
- [ ] 4.2 Veritabanı yükseltmesine yeni sütunları ekle (eski kayıtlar korunacak)
- [ ] 4.3 `.3mf` okuyucu: Bambu Studio'dan dışa aktarılan `.gcode.3mf` dosyasını ZIP olarak aç, `Metadata/slice_info.config` içinden her filament için `used_g` (gram), tür ve renk bilgisini oku
- [ ] 4.4 **"Yetecek mi?" penceresi:** dosyayı seç → her filament için gereken gram ile eşleşen makaranın kalan gramını yan yana göster; yetmiyorsa kırmızı uyarı
- [ ] 4.5 Eşleştirme: dosyadaki renk/tür ↔ AMS yuvasındaki makara; eşleşmezse kullanıcı makarayı elle seçsin
- [ ] 4.6 Elle baskı kaydı: model adı, makara, gram, durum (Tamamlandı / Başarısız / İptal)
- [ ] 4.7 Baskı kaydedilince kullanılan gramı makaradan düş; kayıt silinince geri ekle
- [ ] 4.8 Servis testleri (gram düşme, geri alma, yetersiz filament durumu)

### Aşama 5 — Yazıcıyla canlı bağlantı (MQTT)

- [ ] 5.1 Yazıcı ayarları penceresi: IP adresi, erişim kodu, seri numarası; bağlantıyı test et düğmesi
- [ ] 5.2 Erişim kodunu Windows DPAPI ile şifreli sakla (veritabanında düz metin olmasın)
- [ ] 5.3 Yazıcıda LAN modunu ve Geliştirici Modunu aç (bkz. [Açık kararlar](#açık-kararlar))
- [ ] 5.4 MQTTnet ile yazıcıya TLS (port 8883) üzerinden bağlan, `device/<seri>/report` konusunu dinle, açılışta tam durum iste
- [ ] 5.5 Canlı durum kartı: baskı adı, yüzde, kalan süre, katman, nozul/tabla sıcaklığı
- [ ] 5.6 **"AMS'den oku":** yazıcının bildirdiği AMS yuvalarındaki tür/renk bilgisini uygulamadaki makaralarla eşleştir, farkları göster
- [ ] 5.7 Baskı başlayınca otomatik `PrintJob` kaydı aç; baskı dosyasını yazıcıdan FTPS ile indirip gramları oku (4.3'teki okuyucu)
- [ ] 5.8 Baskı bitince gramı otomatik düş; iptal/başarısız baskıda ilerleme yüzdesine göre düş
- [ ] 5.9 Baskı başında filament yetmeyecekse uyarı ver (Windows bildirimi)
- [ ] 5.10 Sistem tepsisinde arka planda çalışma (pencere kapanınca tepsiye küçülsün)
- [ ] 5.11 Bağlantı koptuğunda yeniden bağlanma ve durum göstergesi

### Aşama 6 — Raporlar ve teslim

- [ ] 6.1 Raporlar penceresi (DevExpress grafikleri): aylık harcanan gram, malzeme ve renk dağılımı, başarısız baskı oranı
- [ ] 6.2 Raporu PDF / Excel olarak dışa aktar
- [ ] 6.3 Veritabanını `%LocalAppData%\FilamentDeposu` altına taşı; yedekle / geri yükle
- [ ] 6.4 Yayın: `dotnet publish` ile kurulabilir çıktı
- [ ] 6.5 `v1.0` sürümünü etiketle
- [ ] 6.6 Dönem sonu raporu ve sunum (ekran görüntüleri, sınıf diyagramı)

## Açık kararlar

Bu konular netleşmeden ilgili adımlara geçilmeyecek:

- **Geliştirici Modu / LAN modu:** Yazıcıya doğrudan bağlanmak için gerekiyor; açıldığında yazıcının bulut özellikleri (Bambu Handy ile uzaktan izleme gibi) etkilenebilir. (5.3)
- **Çok renkli (AMS) baskılar:** Bir baskı birden fazla makara kullanıyorsa kayıt nasıl tutulacak — her makara için ayrı satır mı? (4.1, 4.5)
- **Harici makara sayısı:** X2D için aynı anda kaç harici makara olabilir; şu an "Harici" konumuna sınırsız makara konabiliyor.
- **Güvenlik payı:** "Yetecek mi?" hesabına %10 gibi bir pay eklensin mi? (4.4)
- **Windows ile başlama:** Uygulama bilgisayar açılınca kendiliğinden başlasın mı? (5.10)

## Geliştirme notları

- **Visual Studio tasarımcısı:** Özel çizimli kontroller (`OzetKarti`, `MakaraOnizleme`, `HexRenkSecici`, `RenkKutusu`) kodda oluşturulup tasarımcıdaki boş `Panel`'lere eklenir. Tasarımcı bu kontrolleri `.Designer.cs` içinde tutunca silebiliyor; bu yüzden `.Designer.cs` dosyalarına özel kontrol ya da metot çağrısı eklenmemeli.
- **Özel kontrol özellikleri:** Özel kontrollerde dışarıdan atanabilen her özelliğe `[Browsable(false)]` + `[DesignerSerializationVisibility(Hidden)]` ya da `[DefaultValue(...)]` eklenmeli; yoksa derleme WFO1000 hatası verir.
- **Renk seçici açılır penceresi:** `popRenkPaneli` tasarımcıda formun sağında görünür; çalışırken yalnızca renk kutusuna tıklayınca açılır.
- **Veritabanı değişiklikleri:** Modele yeni sütun eklendiğinde `SpoolService.VeritabaniniHazirla()` içine `SutunEkle(...)` satırı eklenmeli; `EnsureCreated` var olan veritabanını güncellemez.
- **DevExpress lisansı:** DevExpress ticari bir kütüphanedir. Depoda DevExpress dosyası bulunmaz; projeyi derlemek için geçerli bir lisans ya da deneme sürümü gerekir.
