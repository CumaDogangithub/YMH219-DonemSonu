; Filament Deposu kurulum betiği (NSIS 3, Modern UI 2)
;
; Derleme:
;   1) Visual Studio'da yapılandırmayı Release yapıp çözümü derle.
;   2) Bu klasörde:  makensis FilamentDeposu.nsi
;      (program dosyaları başka bir klasördeyse:  makensis -DKAYNAK=<klasör> FilamentDeposu.nsi)
;   Çıktı: FilamentDeposu-Kurulum-1.0.0.exe
;
; Kurulum yönetici izni istemez: program kullanıcının klasörüne (%LocalAppData%\Programs\FilamentDeposu) kurulur.
; Veriler (%LocalAppData%\FilamentDeposu: veritabanı ve baskı dosyaları) kurulumdan ayrıdır; program kaldırılınca silinmez.

Unicode true
!include "MUI2.nsh"
!include "LogicLib.nsh"

!define UYGULAMA "Filament Deposu"
!define KISA_AD "FilamentDeposu"
!define SURUM "1.0.0"
!define YAYINCI "Cuma Doğan"
!define EXE "FilamentDeposu.exe"
!define VERITABANI "filament_takip.db"
!define TEK_KOPYA_KILIDI "Local\FilamentDeposu.TekKopya"
!define KALDIRMA_ANAHTARI "Software\Microsoft\Windows\CurrentVersion\Uninstall\${KISA_AD}"
!define CALISTIR_ANAHTARI "Software\Microsoft\Windows\CurrentVersion\Run"
!define DOTNET_SAYFASI "https://dotnet.microsoft.com/download/dotnet/10.0"

!ifndef KAYNAK
  !define KAYNAK "..\FilamentDeposu\bin\Release\net10.0-windows"
!endif

Name "${UYGULAMA}"
OutFile "FilamentDeposu-Kurulum-${SURUM}.exe"
InstallDir "$LOCALAPPDATA\Programs\${KISA_AD}"
InstallDirRegKey HKCU "Software\${KISA_AD}" "KurulumKlasoru"
RequestExecutionLevel user
SetCompressor /SOLID lzma
ManifestDPIAware true
BrandingText "${UYGULAMA} ${SURUM}"

VIProductVersion "1.0.0.0"
VIAddVersionKey "ProductName" "${UYGULAMA}"
VIAddVersionKey "FileDescription" "${UYGULAMA} kurulumu"
VIAddVersionKey "FileVersion" "${SURUM}"
VIAddVersionKey "ProductVersion" "${SURUM}"
VIAddVersionKey "LegalCopyright" "${YAYINCI}"

; ---------------------------------------------------------------- sayfalar
!define MUI_ICON "filament_deposu.ico"
!define MUI_UNICON "filament_deposu.ico"
!define MUI_ABORTWARNING

!define MUI_WELCOMEPAGE_TITLE "Filament Deposu kurulumuna hoş geldiniz"
!define MUI_WELCOMEPAGE_TEXT "Bu sihirbaz Filament Deposu ${SURUM} sürümünü bilgisayarınıza kurar.$\r$\n$\r$\nFilament Deposu, Bambu Lab yazıcınızın filament makaralarını ve baskılarını takip eder.$\r$\n$\r$\nKurulum yönetici izni istemez. Uygulama açıksa kuruluma başlamadan önce kapatın (tepsideki simgeye sağ tıklayıp Çıkış).$\r$\n$\r$\nDevam etmek için İleri'ye basın."
!insertmacro MUI_PAGE_WELCOME

!insertmacro MUI_PAGE_COMPONENTS

!define MUI_DIRECTORYPAGE_TEXT_TOP "Filament Deposu aşağıdaki klasöre kurulacak. Başka bir klasör seçmek için Gözat'a basın; klasör boş olmalı ya da önceki bir Filament Deposu kurulumu olmalıdır.$\r$\n$\r$\nVerileriniz (makaralar ve baskı geçmişi) bu klasörde değil, %LocalAppData%\FilamentDeposu klasöründe durur."
!insertmacro MUI_PAGE_DIRECTORY

!insertmacro MUI_PAGE_INSTFILES

!define MUI_FINISHPAGE_TITLE "Filament Deposu kuruldu"
!define MUI_FINISHPAGE_TEXT "Filament Deposu ${SURUM} bilgisayarınıza kuruldu.$\r$\n$\r$\nVerileriniz %LocalAppData%\FilamentDeposu klasöründe saklanır; program kaldırılsa da silinmez."
!define MUI_FINISHPAGE_RUN "$INSTDIR\${EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "Filament Deposu'nu çalıştır"
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!define MUI_INSTFILESPAGE_FINISHHEADER_TEXT "Kaldırma tamamlandı"
!define MUI_INSTFILESPAGE_FINISHHEADER_SUBTEXT "Filament Deposu kaldırıldı. Verileriniz (makaralar ve baskı geçmişi) silinmedi."
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "Turkish"

; ---------------------------------------------------------------- yardımcılar
; Uygulama çalışıyorsa $0 = 1, değilse 0 (uygulamanın tek kopya kilidine bakar).
!macro CalisiyorMu
  System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "${TEK_KOPYA_KILIDI}") p .r1'
  ${If} $1 <> 0
    System::Call 'kernel32::CloseHandle(p r1)'
    StrCpy $0 1
  ${Else}
    StrCpy $0 0
  ${EndIf}
!macroend

!macro KapanmasiniBekle
  ${Do}
    !insertmacro CalisiyorMu
    ${If} $0 == 0
      ${ExitDo}
    ${EndIf}
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "Filament Deposu şu anda çalışıyor.$\r$\n$\r$\nTepsideki (saatin yanındaki) simgeye sağ tıklayıp Çıkış'ı seçin, sonra Yeniden Dene'ye basın." IDRETRY +2
    Abort
  ${Loop}
!macroend

Function .onInit
  !insertmacro KapanmasiniBekle
FunctionEnd

Function un.onInit
  !insertmacro KapanmasiniBekle
FunctionEnd

; Kurulum klasörü: yok, boş ya da önceki kurulum olmalı (program kaldırılırken klasör silindiği için).
Function .onVerifyInstDir
  IfFileExists "$INSTDIR\${EXE}" tamam
  IfFileExists "$INSTDIR\*.*" 0 tamam
  FindFirst $0 $1 "$INSTDIR\*.*"
  dongu:
    StrCmp $1 "" bos
    StrCmp $1 "." sonraki
    StrCmp $1 ".." sonraki
    FindClose $0
    Abort
  sonraki:
    FindNext $0 $1
    Goto dongu
  bos:
    FindClose $0
  tamam:
FunctionEnd

; .NET 10 Masaüstü Çalışma Zamanı yoksa kullanıcıyı uyarır ve isterse indirme sayfasını açar.
Function CalismaZamaniniDenetle
  FindFirst $0 $1 "$PROGRAMFILES64\dotnet\shared\Microsoft.WindowsDesktop.App\10.*"
  FindClose $0
  ${If} $1 == ""
    MessageBox MB_YESNO|MB_ICONEXCLAMATION "Bu bilgisayarda .NET 10 Masaüstü Çalışma Zamanı (Desktop Runtime, x64) bulunamadı.$\r$\n$\r$\nFilament Deposu'nun çalışması için gereklidir ve ücretsizdir. İndirme sayfası açılsın mı?" IDNO atla
    ExecShell "open" "${DOTNET_SAYFASI}"
    atla:
  ${EndIf}
FunctionEnd

; ---------------------------------------------------------------- kurulum
Section "Filament Deposu (gerekli)" BolumUygulama
  SectionIn RO
  SetOutPath "$INSTDIR"
  ; Program dosyaları. Veritabanı, baskı arşivi, hata ayıklama dosyaları ve Windows dışındaki
  ; sistemlerin kütüphaneleri (runtimes\linux-*, osx-* …) kuruluma girmez.
  File /r /x "*.pdb" /x "*.db" /x "*.db-shm" /x "*.db-wal" /x "*.3mf" /x "baskilar" /x "*.runtimeconfig.dev.json" /x "linux-*" /x "osx-*" /x "maccatalyst-*" /x "browser-wasm" /x "unix" "${KAYNAK}\*.*"
  File "filament_deposu.ico"
  WriteUninstaller "$INSTDIR\Kaldir.exe"

  WriteRegStr HKCU "Software\${KISA_AD}" "KurulumKlasoru" "$INSTDIR"
  WriteRegStr HKCU "${KALDIRMA_ANAHTARI}" "DisplayName" "${UYGULAMA}"
  WriteRegStr HKCU "${KALDIRMA_ANAHTARI}" "DisplayVersion" "${SURUM}"
  WriteRegStr HKCU "${KALDIRMA_ANAHTARI}" "Publisher" "${YAYINCI}"
  WriteRegStr HKCU "${KALDIRMA_ANAHTARI}" "DisplayIcon" "$INSTDIR\filament_deposu.ico"
  WriteRegStr HKCU "${KALDIRMA_ANAHTARI}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${KALDIRMA_ANAHTARI}" "UninstallString" '"$INSTDIR\Kaldir.exe"'
  WriteRegDWORD HKCU "${KALDIRMA_ANAHTARI}" "NoModify" 1
  WriteRegDWORD HKCU "${KALDIRMA_ANAHTARI}" "NoRepair" 1
  SectionGetSize ${BolumUygulama} $0
  WriteRegDWORD HKCU "${KALDIRMA_ANAHTARI}" "EstimatedSize" $0
SectionEnd

Section "Başlat menüsü kısayolu" BolumBaslat
  CreateDirectory "$SMPROGRAMS\${UYGULAMA}"
  CreateShortcut "$SMPROGRAMS\${UYGULAMA}\${UYGULAMA}.lnk" "$INSTDIR\${EXE}" "" "$INSTDIR\filament_deposu.ico"
  CreateShortcut "$SMPROGRAMS\${UYGULAMA}\${UYGULAMA} - Kaldır.lnk" "$INSTDIR\Kaldir.exe"
SectionEnd

Section "Masaüstü kısayolu" BolumMasaustu
  CreateShortcut "$DESKTOP\${UYGULAMA}.lnk" "$INSTDIR\${EXE}" "" "$INSTDIR\filament_deposu.ico"
SectionEnd

; Gizli bölüm (adı "-" ile başlar): her şey kurulduktan sonra çalışma zamanı denetlenir.
Section "-CalismaZamani"
  Call CalismaZamaniniDenetle
SectionEnd

!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
  !insertmacro MUI_DESCRIPTION_TEXT ${BolumUygulama} "Uygulamanın program dosyaları."
  !insertmacro MUI_DESCRIPTION_TEXT ${BolumBaslat} "Başlat menüsüne Filament Deposu kısayolu ekler."
  !insertmacro MUI_DESCRIPTION_TEXT ${BolumMasaustu} "Masaüstüne Filament Deposu kısayolu ekler."
!insertmacro MUI_FUNCTION_DESCRIPTION_END

; ---------------------------------------------------------------- kaldırma
Section "Uninstall"
  ; Yalnızca Filament Deposu'nun kurulu olduğu klasör silinir.
  IfFileExists "$INSTDIR\${EXE}" +3
    MessageBox MB_OK|MB_ICONSTOP "Bu klasörde Filament Deposu bulunamadı; hiçbir şey silinmedi.$\r$\n$INSTDIR"
    Abort

  ; "Windows açılınca başlat" bu kurulumu gösteriyorsa kaldırılır.
  ReadRegStr $0 HKCU "${CALISTIR_ANAHTARI}" "${KISA_AD}"
  ${If} $0 == '"$INSTDIR\${EXE}" --tepside'
    DeleteRegValue HKCU "${CALISTIR_ANAHTARI}" "${KISA_AD}"
  ${EndIf}

  Delete "$DESKTOP\${UYGULAMA}.lnk"
  Delete "$SMPROGRAMS\${UYGULAMA}\${UYGULAMA}.lnk"
  Delete "$SMPROGRAMS\${UYGULAMA}\${UYGULAMA} - Kaldır.lnk"
  RMDir "$SMPROGRAMS\${UYGULAMA}"

  ${If} ${FileExists} "$INSTDIR\${VERITABANI}"
    ; Klasörde veritabanı var (çok eski bir sürümden kalmış olabilir): yalnızca program dosyaları silinir.
    Delete "$INSTDIR\*.dll"
    Delete "$INSTDIR\*.exe"
    Delete "$INSTDIR\*.json"
    Delete "$INSTDIR\*.ico"
  ${Else}
    RMDir /r "$INSTDIR"
  ${EndIf}

  DeleteRegKey HKCU "${KALDIRMA_ANAHTARI}"
  DeleteRegKey HKCU "Software\${KISA_AD}"
  ; Veriler (%LocalAppData%\FilamentDeposu) bilerek silinmez: makaralar ve baskı geçmişi kullanıcınındır.
SectionEnd
