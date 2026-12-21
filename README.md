# Filament Deposu

Bambu Lab yazıcım için yaptığım filament ve baskı takip uygulaması. Makaralarda kaç gram filament kaldığını ve hangi baskıda ne kadar harcandığını takip ediyor, basacağım modele makaranın yetip yetmeyeceğini söylüyor.

YMH 219 Nesne Tabanlı Programlama dersi dönem sonu projesidir.

## Özellikler

- Makara ekleme, düzenleme ve silme (aynı makaradan birden fazla rulo tek seferde eklenebiliyor)
- Her makaranın yeri: rafta, harici makara tutucusunda ya da AMS yuvasında (A1–D4)
- Renk seçici, hazır marka/malzeme listesi ve listede olmayan marka/malzemeyi ekleyebilme
- Özet kartları: makara sayısı, toplam filament, az kalanlar, yazıcıdakiler
- Makara listesini Excel'e aktarma
- **Yetecek mi?** Bambu Studio'dan dışa aktarılan `.gcode.3mf` dosyasındaki gramlara bakıp makaranın yetip yetmeyeceğini gösteriyor; baskı kaydedilince gramlar makaralardan düşülüyor
- Baskı geçmişi: silinen baskının gramları makaralara geri ekleniyor, baskının dosyası Bambu Studio'da açılabiliyor
- Yazıcıyla canlı bağlantı: baskı durumu, kalan süre, nozul/tabla sıcaklıkları ve AMS'deki filament renkleri ana ekranda görünüyor
- **AMS'den oku:** yazıcının AMS yuvalarındaki filamentleri uygulamadaki makaralarla karşılaştırıp farkları gösteriyor
- **Otomatik baskı kaydı:** Bambu Studio'dan gönderilen baskı başlayınca geçmişe ekleniyor ve gramlar makaralardan düşülüyor; baskı iptal edilir ya da yarıda kalırsa kullanılmayan filament geri ekleniyor
- **Filament uyarısı:** baskı başlarken makaradaki filament yetmeyecekse ya da güvenlik payının altında kalıyorsa Windows bildirimi geliyor
- **Sistem tepsisinde çalışma:** pencere kapatılınca uygulama kapanmıyor, tepside yazıcıyı izlemeye devam ediyor; istenirse Windows açılınca kendiliğinden başlıyor (Ayarlar)
- **Raporlar:** aylık harcanan filament, baskı sonuçları, malzeme ve renk dağılımı grafikleri; başarısız baskı oranı ve boşa giden filament. Rapor PDF ya da Excel dosyası olarak kaydedilebiliyor
- **Yedekleme:** veriler programın klasöründe değil `%LocalAppData%\FilamentDeposu` klasöründe duruyor; Ayarlar → Yedekleme'den veritabanının yedeği alınıp yedekten geri yüklenebiliyor
- **Otomatik makara ekleme:** AMS'ye takılan filamentin uygulamada karşılığı yoksa makaralara kendiliğinden ekleniyor (AMS'den oku penceresinden kapatılabiliyor)
- **Yapay zeka asistanı:** makaralar ve baskılar hakkında soru sorulabiliyor ("hangi makaram bitmek üzere?", "bu ay ne kadar filament harcadım?" gibi); yanıtı Google Gemini veriyor
- **Yapay zeka yorumu ve makara önerisi:** Raporlar penceresinde dönemin sayıları birkaç cümleyle yorumlanıyor; "Yetecek mi?" penceresinde baskıdaki her filament için hangi makaranın kullanılacağı gerekçesiyle öneriliyor

## Kullanılan teknolojiler

- C#, .NET 10, Windows Forms
- DevExpress WinForms 26.1 (grafikler için DevExpress Charts)
- SQLite + Entity Framework Core
- MQTTnet (yazıcı bağlantısı), Newtonsoft.Json
- Google Gemini API (yapay zeka özellikleri)
- MSTest (birim testleri)
- NSIS (kurulum dosyası)

## Çalıştırma

1. Visual Studio 2026 (.NET 10) ve DevExpress WinForms 26.1 kurulu olmalı (deneme sürümü de olur).
2. `FilamentDeposu/FilamentDeposu.slnx` dosyasını açıp **F5** ile çalıştır. Veritabanı (`filament_takip.db`) ilk açılışta `%LocalAppData%\FilamentDeposu` klasöründe oluşuyor; `bin` klasörü silinse de veriler kalıyor.
3. Yazıcıyı bağlamak için ana ekrandaki yazıcı şeridine tıklayıp yazıcının IP adresini, seri numarasını ve erişim kodunu gir. Erişim kodu Windows'un şifrelemesiyle (DPAPI) saklanıyor.
4. Yapay zeka özellikleri için Google AI Studio'dan alınan Gemini API anahtarını Ayarlar → Yapay Zeka'dan gir. Anahtar depoda yok; erişim kodu gibi bilgisayarda şifreli saklanıyor. Anahtar girilmese de uygulamanın geri kalanı çalışıyor.

Yazıcının LAN Only modunda olması gerekmiyor; uygulama yazıcıya komut göndermiyor, sadece durumunu okuyor. Otomatik baskı kaydı için baskı sırasında uygulamanın açık olması (tepside çalışması yeterli) gerekiyor. Uygulamayı tamamen kapatmak için tepsideki simgeye sağ tıklayıp **Çıkış**'ı seç.

Yapay zekaya soruyla birlikte makara ve baskı bilgileri gönderiliyor; yazıcının IP adresi, seri numarası ve erişim kodu gönderilmiyor. Yapay zeka yanılabildiği için toplamları ve oranları uygulama kendisi hesaplayıp modele hazır veriyor.

## Kurulum dosyası

Kurulum dosyası `Kurulum` klasöründeki NSIS betiğiyle hazırlanıyor:

1. Visual Studio'da yapılandırmayı **Release** yapıp çözümü derle.
2. `Kurulum` klasöründe `makensis FilamentDeposu.nsi` komutunu çalıştır (NSIS 3 kurulu olmalı).

Çıkan `FilamentDeposu-Kurulum-1.0.0.exe` uygulamayı `%LocalAppData%\Programs\FilamentDeposu` klasörüne kuruyor, yönetici izni istemiyor; Başlat menüsü ve masaüstü kısayolu da ekliyor. Uygulamanın çalışması için bilgisayarda .NET 10 Desktop Runtime (x64) kurulu olmalı, yoksa kurulum uyarıyor. Program kaldırılınca veriler (`%LocalAppData%\FilamentDeposu`) silinmiyor.

## Testler

Servislerin testleri `FilamentDeposu.Tests` projesinde. Visual Studio'da **Test → Tüm Testleri Çalıştır** ya da komut satırından:

```
dotnet test FilamentDeposu.Tests
```

## Proje yapısı

```
FilamentDeposu/
├─ Data/       Veritabanı bağlantısı (EF Core)
├─ Models/     Makara, baskı, yazıcı ayarları…
├─ Services/   Makara ve baskı işlemleri, .3mf okuma, yazıcı bağlantısı, raporlar, yedekleme, yapay zeka
└─ Forms/      Pencereler ve özel çizimli kontroller
FilamentDeposu.Tests/   Birim testleri
Kurulum/                Kurulum dosyasının betiği (NSIS) ve simgesi
```

## Not

DevExpress ücretli bir kütüphane olduğu için depoda DevExpress dosyası yok; projeyi derlemek için lisans ya da deneme sürümü gerekiyor. Deneme sürümünde Excel'e aktarılan dosyaların sonuna DevExpress kendi uyarı sayfasını ("Evaluation Warning") ekliyor.
