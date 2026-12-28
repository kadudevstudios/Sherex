param([switch]$SkipTests)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force build,release | Out-Null
if (!(Test-Path build/makensis.exe)){
  Invoke-WebRequest https://github.com/electron-userland/electron-builder-binaries/releases/download/nsis-3.0.4.1/nsis-3.0.4.1.7z -OutFile build/nsis.7z
  if((Get-FileHash build/nsis.7z).Hash -ne '9877DF902530F96357D13A7A31AE2B9DF67F48B11FFC9A1700A7C961574EC5FA'){throw 'NSIS SHA256'}
  tar -xf build/nsis.7z -C build
}
if((Get-FileHash build/makensis.exe).Hash -ne 'F2B2B7726AC0D4E720DFF52BFCA11A5518D550FC75ED34A48DC47921527293F0'){throw 'NSIS binary mismatch'}
$ff=(Get-Command ffmpeg.exe).Source
if((Get-FileHash $ff).Hash -ne '589E50B766D251AFDF181DD664D40BD94407E200B019989FD7468C7D118A28D0'){throw 'FFmpeg build differs from approved QA input. Review version, provenance and licenses.'}
dotnet restore native --locked-mode
if($LASTEXITCODE){throw 'NuGet lock'}
Copy-Item -LiteralPath $ff build/ffmpeg.exe -Force
npm run build
if($LASTEXITCODE){throw 'UI'}
if(!$SkipTests){npm test; if($LASTEXITCODE){throw 'Tests'}}
# Publishing pulls in ILLink. Keep its dependency graph separate from ordinary builds.
$publishLock=Join-Path $PSScriptRoot 'native/packages.publish.lock.json'
dotnet restore native --locked-mode -r win-x64 -p:SelfContained=true -p:PublishSingleFile=true "-p:NuGetLockFilePath=$publishLock"
if($LASTEXITCODE){throw 'NuGet publish lock'}
$out=Join-Path $PSScriptRoot 'release\2.0.0-alpha.1\win-x64'
if(Test-Path $out){Move-Item -LiteralPath $out -Destination (Join-Path $PSScriptRoot ('build\previous-'+[guid]::NewGuid()))}
dotnet publish native --no-restore "-p:NuGetLockFilePath=$publishLock" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o $out
if($LASTEXITCODE){throw 'Publish'}
if(Test-Path "$out\libSkiaSharp.pdb"){Remove-Item -LiteralPath "$out\libSkiaSharp.pdb"}
if(Test-Path "$out/ffmpeg.exe"){throw 'Unexpected FFmpeg in distribution'}
Copy-Item packaging/Recording.txt,packaging/THIRD-PARTY.txt $out
$notices=New-Item -ItemType Directory -Force "$out\licenses"
$runtimeVersion=(Get-Content native/obj/project.assets.json -Raw | ConvertFrom-Json -AsHashtable).libraries.Keys | Where-Object {$_ -like 'Microsoft.NETCore.App.Runtime.win-x64/*'} | Select-Object -First 1
$runtimeVersion=($runtimeVersion -split '/')[-1]
if (!$runtimeVersion){$runtimeVersion=(dotnet --list-runtimes | Where-Object {$_ -like 'Microsoft.NETCore.App 10.*'} | Select-Object -Last 1).Split(' ')[1]}
$core="$HOME/.nuget/packages/microsoft.netcore.app.runtime.win-x64/$runtimeVersion"
Copy-Item "$core/LICENSE.TXT" "$notices/DotNet-MIT.txt"
Copy-Item "$core/THIRD-PARTY-NOTICES.TXT" "$notices/DotNet-Third-Party.txt"
Copy-Item "$HOME/.nuget/packages/microsoft.windowsdesktop.app.runtime.win-x64/$runtimeVersion/LICENSE" "$notices/WindowsDesktop-MIT.txt"
Copy-Item node_modules/detect-libc/LICENSE "$notices/SQLitePCLRaw-Apache-2.0.txt"
Copy-Item node_modules/dijkstrajs/LICENSE.md "$notices/dijkstrajs-LICENSE.md"
Copy-Item node_modules/scheduler/LICENSE "$notices/scheduler-LICENSE.txt"
Copy-Item build/COPYING "$notices/NSIS-COPYING.txt"
"SQLite is Public Domain — https://sqlite.org/copyright.html" | Set-Content "$notices/SQLite-LICENSE.txt"
$deps=(Get-Content $publishLock -Raw | ConvertFrom-Json -AsHashtable).dependencies.Values
foreach($target in $deps){foreach($key in $target.Keys){
 $pkg=Join-Path "$HOME\.nuget\packages" ($key.ToLower()+'\'+$target[$key].resolved)
 if(Test-Path $pkg){Get-ChildItem -LiteralPath $pkg -File | Where-Object Name -Match '^(license|notice|third-party-notices)(\.|$)' | ForEach-Object {Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $notices ($key+'-'+$_.Name))}}
}}
Get-ChildItem -LiteralPath $out -Filter 'Microsoft.Web.WebView2.*.xml' -File | Remove-Item
Copy-Item $publishLock "$notices/packages.lock.json"
Copy-Item package-lock.json $notices
foreach($dep in 'react','react-dom','lucide-react','qrcode','@fontsource-variable/inter'){
 $file=Get-ChildItem "node_modules/$dep/LICENSE*" | Select-Object -First 1
 Copy-Item $file.FullName (Join-Path $out (($dep.Replace('/','-'))+'-LICENSE.txt'))
}
$lines=Get-ChildItem -LiteralPath $out -File -Recurse | ForEach-Object { 'Delete "$INSTDIR\'+$_.FullName.Substring($out.Length+1)+'"' }
$lines+=Get-ChildItem -LiteralPath $out -Directory -Recurse | Sort-Object FullName -Descending | ForEach-Object { 'RMDir "$INSTDIR\'+$_.FullName.Substring($out.Length+1)+'"' }
$lines | Set-Content -Encoding ascii build/uninstall.nsh
& build/makensis.exe /V2 setup.nsi
if($LASTEXITCODE){throw 'NSIS'}
$dir=Split-Path $out
$hashes=Get-FileHash "$dir/Sherex-Setup.exe","$out/Sherex.exe"
$hashes | ForEach-Object {$_.Hash+'  '+[IO.Path]::GetRelativePath($dir,$_.Path)} | Set-Content "$dir/SHA256SUMS.txt"
$hashes | Format-List

