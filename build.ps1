param([switch]$SkipTests)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force build,release | Out-Null
if (!(Test-Path build/makensis.exe)){
  Invoke-WebRequest https://github.com/electron-userland/electron-builder-binaries/releases/download/nsis-3.0.4.1/nsis-3.0.4.1.7z -OutFile build/nsis.7z
  if((Get-FileHash build/nsis.7z).Hash -ne '9877DF902530F96357D13A7A31AE2B9DF67F48B11FFC9A1700A7C961574EC5FA'){throw 'NSIS SHA256'}
  tar -xf build/nsis.7z -C build
}
$ff=(Get-Command ffmpeg.exe).Source
Copy-Item -LiteralPath $ff build/ffmpeg.exe -Force
npm run build
if($LASTEXITCODE){throw 'UI'}
if(!$SkipTests){npm test; if($LASTEXITCODE){throw 'Tests'}}
$out=Join-Path $PSScriptRoot 'release\win-x64'
if(Test-Path $out){Move-Item -LiteralPath $out -Destination (Join-Path $PSScriptRoot ('build\previous-'+[guid]::NewGuid()))}
dotnet publish native -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o $out
if($LASTEXITCODE){throw 'Publish'}
if(Test-Path "$out\libSkiaSharp.pdb"){Remove-Item -LiteralPath "$out\libSkiaSharp.pdb"}
Copy-Item build/ffmpeg.exe $out
Copy-Item (Join-Path (Split-Path (Split-Path $ff)) 'LICENSE') "$out\FFmpeg-LICENSE.txt"
Copy-Item THIRD-PARTY.md $out
foreach($dep in 'react','react-dom','lucide-react','qrcode','@fontsource-variable/inter'){
 $file=Get-ChildItem "node_modules/$dep/LICENSE*" | Select-Object -First 1
 Copy-Item $file.FullName (Join-Path $out (($dep.Replace('/','-'))+'-LICENSE.txt'))
}
$lines=Get-ChildItem -LiteralPath $out -File -Recurse | ForEach-Object { 'Delete "$INSTDIR\'+$_.FullName.Substring($out.Length+1)+'"' }
$lines+=Get-ChildItem -LiteralPath $out -Directory -Recurse | Sort-Object FullName -Descending | ForEach-Object { 'RMDir "$INSTDIR\'+$_.FullName.Substring($out.Length+1)+'"' }
$lines | Set-Content -Encoding ascii build/uninstall.nsh
& build/makensis.exe /V2 setup.nsi
if($LASTEXITCODE){throw 'NSIS'}
Get-FileHash release/Sherex-Setup.exe,release/win-x64/Sherex.exe | Format-List

