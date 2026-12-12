Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
Name "SHEREX"
OutFile "release\Sherex-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\SHEREX"
RequestExecutionLevel user
SetCompressor /SOLID zlib
!define MUI_ICON "native\Sherex.ico"
!define MUI_UNICON "native\Sherex.ico"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\SHEREX"
VIProductVersion "0.9.0.0"
VIAddVersionKey "CompanyName" "KaduDev Studios"
VIAddVersionKey "ProductName" "SHEREX"
VIAddVersionKey "FileDescription" "SHEREX Setup"
VIAddVersionKey "FileVersion" "0.9.0"
VIAddVersionKey "LegalCopyright" "Copyright © 2026 KaduDev Studios"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "PortugueseBR"
!insertmacro MUI_LANGUAGE "English"
Function .onInit
  ${IfNot} ${RunningX64}
    MessageBox MB_OK "Windows x64"
    Abort
  ${EndIf}
FunctionEnd
Section
  SetOutPath "$INSTDIR"
  File /r "release\win-x64\*"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateShortcut "$SMPROGRAMS\SHEREX.lnk" "$INSTDIR\Sherex.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "SHEREX"
  WriteRegStr HKCU "${KEY}" "Publisher" "KaduDev Studios"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\Sherex.exe"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "0.9.0"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section "Uninstall"
  Delete "$SMPROGRAMS\SHEREX.lnk"
  DeleteRegKey HKCU "${KEY}"
  DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "Sherex"
  !include "build\uninstall.nsh"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
SectionEnd
