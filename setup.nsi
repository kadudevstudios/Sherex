Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
!include "FileFunc.nsh"
Var UpdateMode
Name "SHEREX Preview"
OutFile "release\1.0.0-rc.2\Sherex-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\SHEREX Preview"
RequestExecutionLevel user
SetCompressor /SOLID lzma
SetCompressorDictSize 32
!define MUI_ICON "native\Sherex.ico"
!define MUI_UNICON "native\Sherex.ico"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\SHEREXPreview"
VIProductVersion "1.0.0.2"
VIAddVersionKey "CompanyName" "KaduDev Studios"
VIAddVersionKey "ProductName" "SHEREX Preview"
VIAddVersionKey "FileDescription" "SHEREX Setup"
VIAddVersionKey "FileVersion" "1.0.0-rc.2"
VIAddVersionKey "LegalCopyright" "Copyright © 2026 KaduDev Studios"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "PortugueseBR"
!insertmacro MUI_LANGUAGE "English"
!macro CheckRunning
  System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "Local\KaduDev.Sherex.Preview") p.r0'
  StrCmp $0 0 closed
  System::Call 'kernel32::CloseHandle(p r0)'
  MessageBox MB_OK|MB_ICONSTOP "Feche SHEREX Preview pela bandeja antes de continuar." /SD IDOK
  SetErrorLevel 3
  Abort
  closed:
!macroend
Function un.onInit
  !insertmacro CheckRunning
FunctionEnd
Function .onInit
  ${GetParameters} $2
  StrCmp $2 "/SHEREXUPDATE" 0 checkRunning
  StrCpy $UpdateMode "1"
  StrCpy $3 100
  waitForExit:
    Sleep 150
    System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "Local\KaduDev.Sherex.Preview") p.r0'
    StrCmp $0 0 checkRunning
    System::Call 'kernel32::CloseHandle(p r0)'
    IntOp $3 $3 - 1
    IntCmp $3 0 checkRunning waitForExit waitForExit
  checkRunning:
  !insertmacro CheckRunning
  ReadRegStr $1 HKLM "SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}" "pv"
  StrCmp $1 "" 0 webview
  ReadRegStr $1 HKCU "SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}" "pv"
  webview:
  StrCmp $1 "" missing
  StrCmp $1 "0.0.0.0" missing runtimeOK
  missing:
  MessageBox MB_OK|MB_ICONSTOP "Instale o Microsoft Edge WebView2 Runtime e tente novamente. https://developer.microsoft.com/microsoft-edge/webview2/" /SD IDOK
  SetErrorLevel 2
  Abort
  runtimeOK:
  ${IfNot} ${RunningX64}
    MessageBox MB_OK "Windows x64"
    Abort
  ${EndIf}
  StrCmp $UpdateMode "1" 0 normal
  SetSilent silent
  normal:
FunctionEnd
Section
  SetOutPath "$INSTDIR"
  File /r "release\1.0.0-rc.2\win-x64\*"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  CreateShortcut "$SMPROGRAMS\SHEREX Preview.lnk" "$INSTDIR\Sherex.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "SHEREX Preview"
  WriteRegStr HKCU "${KEY}" "Publisher" "KaduDev Studios"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\Sherex.exe"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "1.0.0-rc.2"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  StrCmp $UpdateMode "1" 0 done
  Exec '"$INSTDIR\Sherex.exe"'
  done:
SectionEnd
Section "Uninstall"
  Delete "$SMPROGRAMS\SHEREX Preview.lnk"
  DeleteRegKey HKCU "${KEY}"
  DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "SherexPreview"
  !include "build\uninstall.nsh"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
SectionEnd
