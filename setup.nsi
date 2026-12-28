Unicode true
!include "MUI2.nsh"
!include "x64.nsh"
!include "FileFunc.nsh"
Var UpdateMode
Var Destination
Var Staging
Var Previous
Name "SHEREX Alpha"
OutFile "release\2.0.0-alpha.1\Sherex-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\SHEREX Alpha"
RequestExecutionLevel user
SetCompressor zlib
!define MUI_ICON "native\Sherex.ico"
!define MUI_UNICON "native\Sherex.ico"
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\SHEREXAlpha"
VIProductVersion "2.0.0.1"
VIAddVersionKey "CompanyName" "KaduDev Studios"
VIAddVersionKey "ProductName" "SHEREX Alpha"
VIAddVersionKey "FileDescription" "SHEREX Setup"
VIAddVersionKey "FileVersion" "2.0.0-alpha.1"
VIAddVersionKey "LegalCopyright" "Copyright © 2026 KaduDev Studios"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "PortugueseBR"
!insertmacro MUI_LANGUAGE "English"
!macro CheckRunning
  System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "Local\KaduDev.Sherex.Alpha") p.r0'
  StrCmp $0 0 closed
  System::Call 'kernel32::CloseHandle(p r0)'
  MessageBox MB_OK|MB_ICONSTOP "Feche SHEREX Alpha pela bandeja antes de continuar." /SD IDOK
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
    System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "Local\KaduDev.Sherex.Alpha") p.r0'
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
  StrCpy $Destination "$INSTDIR"
  CreateDirectory "$LOCALAPPDATA\Programs"
  ClearErrors
  GetTempFileName $Staging "$LOCALAPPDATA\Programs"
  IfErrors failed
  Delete "$Staging"
  CreateDirectory "$Staging"
  IfErrors failed
  StrCpy $INSTDIR "$Staging"
  SetOutPath "$INSTDIR"
  File /r "release\2.0.0-alpha.1\win-x64\*"
  WriteUninstaller "$INSTDIR\Uninstall.exe"
  IfErrors failed
  SetOutPath "$LOCALAPPDATA\Programs"
  StrCpy $INSTDIR "$Destination"
  IfFileExists "$INSTDIR\Sherex.exe" upgrade fresh
  upgrade:
    IfFileExists "$INSTDIR\ffmpeg.exe" 0 backup
    ClearErrors
    CopyFiles /SILENT "$INSTDIR\ffmpeg.exe" "$Staging"
    IfErrors failed
  backup:
    StrCpy $Previous "$Staging.SHEREX-Alpha.previous"
    ClearErrors
    Rename "$INSTDIR" "$Previous"
    IfErrors failed
    ClearErrors
    Rename "$Staging" "$INSTDIR"
    IfErrors undo installed
  undo:
    ClearErrors
    Rename "$Previous" "$INSTDIR"
    IfErrors manual failed
  manual:
    MessageBox MB_ICONSTOP "Restaure a pasta $Previous para $INSTDIR" /SD IDOK
    SetErrorLevel 5
    Abort
  fresh:
    RMDir "$INSTDIR"
    ClearErrors
    Rename "$Staging" "$INSTDIR"
    IfErrors failed installed
  failed:
    SetErrorLevel 4
    Abort
  installed:
  StrCmp $UpdateMode "1" 0 register
  ClearErrors
  Exec '"$INSTDIR\Sherex.exe"'
  IfErrors launchFailed register
  launchFailed:
    StrCmp $Previous "" failed
    ClearErrors
    Rename "$INSTDIR" "$Staging"
    IfErrors manual undo
  register:
  CreateShortcut "$SMPROGRAMS\SHEREX Alpha.lnk" "$INSTDIR\Sherex.exe"
  WriteRegStr HKCU "${KEY}" "DisplayName" "SHEREX Alpha"
  WriteRegStr HKCU "${KEY}" "Publisher" "KaduDev Studios"
  WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\Sherex.exe"
  WriteRegStr HKCU "${KEY}" "DisplayVersion" "2.0.0-alpha.1"
  WriteRegStr HKCU "${KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section "Uninstall"
  Delete "$SMPROGRAMS\SHEREX Alpha.lnk"
  DeleteRegKey HKCU "${KEY}"
  DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "SherexAlpha"
  !include "build\uninstall.nsh"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
SectionEnd
