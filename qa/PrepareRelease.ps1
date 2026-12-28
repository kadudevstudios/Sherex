# Prepare public files locally without tagging, pushing or creating a release.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/..").Path
$version = (Get-Content "$root/package.json" -Raw | ConvertFrom-Json).version
if ($version -notmatch '^\d+\.\d+\.\d+-alpha\.[1-9]\d*$') {throw 'Expected Alpha version'}
& "$PSScriptRoot/Payload.ps1"
$bundle = Join-Path $root "release/$version"
$setup = Get-Item "$bundle/Sherex-Setup.exe"
if ($setup.VersionInfo.ProductName -ne 'SHEREX Alpha' -or $setup.VersionInfo.CompanyName -ne 'KaduDev Studios') {throw 'Wrong product'}
if (Get-ChildItem "$bundle/win-x64" -Filter 'ffmpeg.exe' -Recurse) {throw 'FFmpeg cannot be included'}
if (!(Select-String -LiteralPath "$root/RELEASE_NOTES.md" -SimpleMatch "# SHEREX $version")) {throw 'Notes out of date'}
$expected = (Get-Content "$bundle/SHA256SUMS.txt" | Where-Object {$_ -match '  Sherex-Setup.exe$'}).Split(' ')[0]
if ($expected -ne (Get-FileHash $setup.FullName).Hash) {throw 'Unexpected installer checksum'}
$upload = Join-Path $bundle 'GitHub'
if (Test-Path $upload) {
    Move-Item -LiteralPath $upload -Destination (Join-Path $root ('build/prior-upload-'+[guid]::NewGuid()))
}
New-Item -ItemType Directory -Path $upload | Out-Null
Copy-Item -LiteralPath $setup.FullName,"$bundle/win-x64/Recording.txt" -Destination $upload
$sums = Get-FileHash "$upload/Sherex-Setup.exe","$upload/Recording.txt"
if ($sums[0].Hash -ne $expected) {throw 'Copy mismatch'}
$sums | ForEach-Object {$_.Hash+'  '+[IO.Path]::GetFileName($_.Path)} | Set-Content -Encoding ascii "$upload/SHA256SUMS.txt"
Copy-Item -LiteralPath "$root/RELEASE_NOTES.md" -Destination $bundle
"PASS v$version pre-release assets at $upload"
