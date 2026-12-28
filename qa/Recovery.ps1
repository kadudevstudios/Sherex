# Compile the actual installer swap section against a tiny, isolated fixture.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/..").Path
$work = New-Item -ItemType Directory -Path (Join-Path $root ("build/recovery-"+[guid]::NewGuid()))
$script = Get-Content "$root/setup.nsi" -Raw
$section = [regex]::Match($script,'(?s)Section\r?\n  StrCpy \$Destination.*?  register:').Value
if (!$section) {throw "Installer section missing"}
$section = $section.Replace('$LOCALAPPDATA\Programs',$work.FullName).Replace('File /r "release\2.0.0-alpha.1\win-x64\*"','File /oname=Sherex.exe "new.txt"')
if ($section.Contains('$LOCALAPPDATA') -or $section.Contains('release\')) {throw 'Fixture isolation failed'}
'new' | Set-Content "$work/new.txt"
foreach ($case in 'swap','launch','success') {
    $target = New-Item -ItemType Directory -Path "$work/$case"
    'old' | Set-Content "$target/Sherex.exe"
    'custom' | Set-Content "$target/ffmpeg.exe"
    $prelude = @"
Unicode true
RequestExecutionLevel user
OutFile "$case.exe"
InstallDir "$target"
Var Destination
Var Staging
Var Previous
Var UpdateMode
"@
    $body = $section
    if ($case -eq 'swap') {
        $body = $body.Replace('Rename "$Staging" "$INSTDIR"','SetErrors')
    }
    if ($case -eq 'launch') {
        $body = $body.Replace('StrCpy $Destination "$INSTDIR"', 'StrCpy $UpdateMode "1"'+[Environment]::NewLine+'  StrCpy $Destination "$INSTDIR"')
        $body = $body.Replace('Exec ''"$INSTDIR\Sherex.exe"''','SetErrors')
        if ($body.Contains('Exec ')) {throw 'Launch simulation failed'}
    }
    @($prelude,$body,'SectionEnd','Section "Uninstall"','SectionEnd') | Set-Content "$work/$case.nsi"
    & "$root/build/makensis.exe" /V1 "$work/$case.nsi"
    if ($LASTEXITCODE) { throw 'Fixture compilation failed' }
    $proc = Start-Process -FilePath "$work/$case.exe" -WindowStyle Hidden -ArgumentList '/S' -Wait -PassThru
    $expected = if ($case -eq 'success') {0} else {4}
    $content = if ($case -eq 'success') {'new'} else {'old'}
    if ($proc.ExitCode -ne $expected -or (Get-Content "$target/Sherex.exe") -ne $content -or (Get-Content "$target/ffmpeg.exe") -ne 'custom') {
        throw "$case failed with exit $($proc.ExitCode)"
    }
    "PASS installer $case, exit $expected, payload $content, encoder retained"
}
