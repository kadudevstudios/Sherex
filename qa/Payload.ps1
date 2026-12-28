# Compare the NSIS payload with the publish tree without installing anything.
param([string]$SevenZip = "$env:ProgramFiles\7-Zip\7z.exe")
$ErrorActionPreference = 'Stop'
$version = (Get-Content "$PSScriptRoot/../package.json" -Raw | ConvertFrom-Json).version
if ($version -notmatch '^\d+\.\d+\.\d+(-(rc|alpha)\.\d+)?$') { throw 'Invalid version' }
$bundle = (Resolve-Path "$PSScriptRoot/../release/$version").Path
$root = Join-Path $bundle 'win-x64'
$installer = Join-Path $bundle 'Sherex-Setup.exe'
if ((Get-Item $installer).VersionInfo.FileVersion -ne $version) { throw 'Installer version mismatch' }
if (((Get-Item "$root/Sherex.exe").VersionInfo.ProductVersion -split '\+')[0] -ne $version) { throw 'Application version mismatch' }
$stage = [IO.Directory]::CreateTempSubdirectory('SherexPayload-').FullName
try {
    & $SevenZip x -y "-o$stage" $installer | Out-Null
    if ($LASTEXITCODE) { throw 'NSIS extraction failed' }
    $files = Get-ChildItem -LiteralPath $root -File -Recurse
    foreach ($file in $files) {
        $relative = [IO.Path]::GetRelativePath($root,$file.FullName)
        $copy = Join-Path $stage $relative
        if ((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath $copy).Hash) {
            throw "Payload mismatch for $relative"
        }
    }
    "PASS $version metadata and $($files.Count) file hashes"
} finally {
    if ((Split-Path $stage -Parent) -eq [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath()) -and (Split-Path $stage -Leaf) -like 'SherexPayload-*') {
        Remove-Item -LiteralPath $stage -Recurse -Force
    }
}
