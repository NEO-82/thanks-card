Unicode True
RequestExecutionLevel user
!include "MUI2.nsh"
!define MUI_ICON "gangnamsnap.ico"
!define MUI_UNICON "gangnamsnap.ico"
Name "강남스냅 Thank You Card Maker"
OutFile "GangnamSnap_ThankYouCardMaker_v0.2.1_Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\Thanks Card Maker"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\ThanksCardMaker"
!define APP "ThanksCardMaker.exe"
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Korean"
Section "강남스냅 Thank You Card Maker (필수)"
 SectionIn RO
 SetOutPath "$INSTDIR"
 File "${APP}"
 IfFileExists "$INSTDIR\templates.xml" 0 +3
 IfFileExists "$INSTDIR\templates.v0.1.backup" +2 0
 CopyFiles /SILENT "$INSTDIR\templates.xml" "$INSTDIR\templates.v0.1.backup"
 File "templates.xml"
 Delete "$SMPROGRAMS\Thanks Card Maker.lnk"
 Delete "$DESKTOP\Thanks Card Maker.lnk"
 File "README.md"
 SetOutPath "$INSTDIR\fonts"
 Delete "$INSTDIR\fonts\NanumGothic.ttf"
 Delete "$INSTDIR\fonts\NanumMyeongjo.ttf"
 File "fonts\*.ttf"
 File "fonts\*.txt"
 SetOutPath "$INSTDIR"
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 CreateShortcut "$SMPROGRAMS\강남스냅 Thank You Card Maker.lnk" "$INSTDIR\${APP}"
 WriteRegStr HKCU "${KEY}" "DisplayName" "강남스냅 Thank You Card Maker"
 WriteRegStr HKCU "${KEY}" "DisplayVersion" "0.2.1"
 WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\${APP}"
 WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section /o "바탕화면 바로가기"
 CreateShortcut "$DESKTOP\강남스냅 Thank You Card Maker.lnk" "$INSTDIR\${APP}"
SectionEnd
Section "Uninstall"
 Delete "$INSTDIR\${APP}"
 IfFileExists "$INSTDIR\${APP}" 0 +3
 MessageBox MB_OK "프로그램을 종료한 후 다시 시도하세요." /SD IDOK
 Abort
 Delete "$INSTDIR\templates.xml"
 Delete "$INSTDIR\README.md"
 Delete "$INSTDIR\fonts\NanumGothic.ttf"
 Delete "$INSTDIR\fonts\NanumMyeongjo.ttf"
 Delete "$INSTDIR\fonts\LICENSE.txt"
 Delete "$INSTDIR\fonts\Allura-OFL.txt"
 Delete "$INSTDIR\fonts\Allura-Regular.ttf"
 Delete "$INSTDIR\fonts\GowunBatang-Bold.ttf"
 Delete "$INSTDIR\fonts\GowunBatang-OFL.txt"
 Delete "$INSTDIR\fonts\GowunBatang-Regular.ttf"
 Delete "$INSTDIR\fonts\GowunDodum-OFL.txt"
 Delete "$INSTDIR\fonts\GowunDodum-Regular.ttf"
 Delete "$INSTDIR\fonts\GreatVibes-OFL.txt"
 Delete "$INSTDIR\fonts\GreatVibes-Regular.ttf"
 Delete "$INSTDIR\fonts\Limelight-OFL.txt"
 Delete "$INSTDIR\fonts\Limelight-Regular.ttf"
 Delete "$INSTDIR\fonts\Marcellus-OFL.txt"
 Delete "$INSTDIR\fonts\Marcellus-Regular.ttf"
 Delete "$INSTDIR\fonts\NanumGothic-Bold.ttf"
 Delete "$INSTDIR\fonts\NanumGothic-OFL.txt"
 Delete "$INSTDIR\fonts\NanumGothic-Regular.ttf"
 Delete "$INSTDIR\fonts\NanumMyeongjo-Bold.ttf"
 Delete "$INSTDIR\fonts\NanumMyeongjo-OFL.txt"
 Delete "$INSTDIR\fonts\NanumMyeongjo-Regular.ttf"
 Delete "$INSTDIR\fonts\NanumPenScript-OFL.txt"
 Delete "$INSTDIR\fonts\NanumPenScript-Regular.ttf"
 Delete "$INSTDIR\fonts\Prata-OFL.txt"
 Delete "$INSTDIR\fonts\Prata-Regular.ttf"
 RMDir "$INSTDIR\fonts"
 Delete "$SMPROGRAMS\강남스냅 Thank You Card Maker.lnk"
 Delete "$DESKTOP\강남스냅 Thank You Card Maker.lnk"
 Delete "$LOCALAPPDATA\ThanksCardMaker\folder.txt"
 RMDir "$LOCALAPPDATA\ThanksCardMaker"
 DeleteRegKey HKCU "${KEY}"
 Delete "$INSTDIR\Uninstall.exe"
 RMDir "$INSTDIR"
SectionEnd
