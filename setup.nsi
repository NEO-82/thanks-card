Unicode True
RequestExecutionLevel user
!include "MUI2.nsh"
Name "Thanks Card Maker"
OutFile "ThanksCardMaker_v0.1.0_Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\Thanks Card Maker"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\ThanksCardMaker"
!define APP "ThanksCardMaker.exe"
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Korean"
Section "Thanks Card Maker (필수)"
 SectionIn RO
 SetOutPath "$INSTDIR"
 File "${APP}"
 File "templates.xml"
 File "README.md"
 SetOutPath "$INSTDIR\fonts"
 File "fonts\*.ttf"
 File "fonts\LICENSE.txt"
 SetOutPath "$INSTDIR"
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 CreateShortcut "$SMPROGRAMS\Thanks Card Maker.lnk" "$INSTDIR\${APP}"
 WriteRegStr HKCU "${KEY}" "DisplayName" "Thanks Card Maker"
 WriteRegStr HKCU "${KEY}" "DisplayVersion" "0.1.0"
 WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\${APP}"
 WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section /o "바탕화면 바로가기"
 CreateShortcut "$DESKTOP\Thanks Card Maker.lnk" "$INSTDIR\${APP}"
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
 RMDir "$INSTDIR\fonts"
 Delete "$SMPROGRAMS\Thanks Card Maker.lnk"
 Delete "$DESKTOP\Thanks Card Maker.lnk"
 Delete "$LOCALAPPDATA\ThanksCardMaker\folder.txt"
 RMDir "$LOCALAPPDATA\ThanksCardMaker"
 DeleteRegKey HKCU "${KEY}"
 Delete "$INSTDIR\Uninstall.exe"
 RMDir "$INSTDIR"
SectionEnd
