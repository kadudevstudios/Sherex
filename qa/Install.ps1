# Smoke test only on a machine with no existing Alpha installation.
$ErrorActionPreference='Stop'
$bundle=Join-Path $PSScriptRoot '..\release\2.0.0-alpha.1'
$installer=(Resolve-Path "$bundle\Sherex-Setup.exe").Path
$root=(Resolve-Path "$bundle\win-x64").Path
$destination="$env:LOCALAPPDATA\Programs\SHEREX Alpha"
$key='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\SHEREXAlpha'
$link="$env:APPDATA\Microsoft\Windows\Start Menu\Programs\SHEREX Alpha.lnk"
if((Test-Path $destination) -or (Test-Path $link) -or (Test-Path $key) -or ((Get-ItemProperty -Path HKCU:\Software\Microsoft\Windows\CurrentVersion\Run -ErrorAction SilentlyContinue).SherexAlpha)){throw 'Existing Alpha installation'}
function Confirm-QAResult([bool]$ok,[string]$label){if(!$ok){throw $label};"PASS $label"}
$p=Start-Process -FilePath $installer -ArgumentList '/S' -WindowStyle Hidden -PassThru -Wait
Confirm-QAResult ($p.ExitCode -eq 0) "installer exit $($p.ExitCode)"
$metadata=Get-ItemProperty -LiteralPath $key
Confirm-QAResult (($metadata.Publisher -eq 'KaduDev Studios') -and ($metadata.DisplayVersion -eq '2.0.0-alpha.1')) 'publisher and version'
Confirm-QAResult (Test-Path $link) 'Start menu'
$files=Get-ChildItem -LiteralPath $root -File -Recurse
foreach($file in $files){
 $copy=Join-Path $destination $file.FullName.Substring($root.Length+1)
 if((Get-FileHash -LiteralPath $file.FullName).Hash -ne (Get-FileHash -LiteralPath $copy).Hash){throw $copy}
}
"PASS $($files.Count) installed file hashes"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
$exe=Join-Path $destination 'Sherex.exe'
# The interactive window must be visible for the UI Automation and tray assertions.
$app=[Diagnostics.Process]::Start($exe)
New-Item -ItemType Directory -Force "$PSScriptRoot/results" | Out-Null
$app.Id | Set-Content "$PSScriptRoot\results\preview-test.pid"
$watch=[Diagnostics.Stopwatch]::StartNew()
do{
 Start-Sleep -Milliseconds 400
 $app.Refresh()
 if($app.HasExited){throw 'Unexpected preview exit'}
 if($app.MainWindowHandle -eq 0){continue}
 $element=[System.Windows.Automation.AutomationElement]::FromHandle($app.MainWindowHandle)
 $nodes=$element.FindAll([System.Windows.Automation.TreeScope]::Descendants,[System.Windows.Automation.Condition]::TrueCondition)
 $ready=$nodes | Where-Object {$_.Current.Name -in 'Boas-vindas ao SHEREX.','Welcome to SHEREX.'}
}while(!$ready -and $watch.Elapsed.TotalSeconds -lt 25)
Confirm-QAResult ($ready.Count -gt 0 -and $app.Responding) 'installed dashboard'
"Observed ready_ms $($watch.ElapsedMilliseconds)"
$guard=Start-Process -FilePath $installer -ArgumentList '/S' -WindowStyle Hidden -PassThru -Wait
Confirm-QAResult ($guard.ExitCode -eq 3) 'installer rejects active Alpha'
$element.GetCurrentPattern([System.Windows.Automation.WindowPattern]::Pattern).Close()
Start-Sleep -Milliseconds 700
$app.Refresh()
Confirm-QAResult (!$app.HasExited -and $app.MainWindowHandle -eq 0) 'close to tray'
$second=Start-Process -FilePath $exe -PassThru -WindowStyle Hidden
Confirm-QAResult ($second.WaitForExit(5000)) 'second launch delegated'
Start-Sleep -Milliseconds 800
$app.Refresh()
Confirm-QAResult ($app.MainWindowHandle -ne 0 -and $app.Responding) 'restore'
if($app.Path -ne $exe -or $app.MainWindowTitle -ne 'SHEREX Alpha'){throw 'Unexpected state, preserve process'}
$null=$app.CloseMainWindow()
if(!$app.WaitForExit(1500)){
 $app.Refresh()
 if($app.Path -ne $exe -or $app.MainWindowHandle -ne 0){throw 'Unexpected preview state'}
 Stop-Process -InputObject $app
 $null=$app.WaitForExit(4000)
}
$un=Start-Process -FilePath "$destination\Uninstall.exe" -ArgumentList '/S' -PassThru -WindowStyle Hidden -Wait
Start-Sleep -Seconds 2
Confirm-QAResult ($un.ExitCode -eq 0) 'uninstall exit zero'
Confirm-QAResult (!(Test-Path $link) -and !(Test-Path $key) -and !(Test-Path $destination)) 'Alpha files shortcut and registry removed'
Confirm-QAResult (Test-Path "$env:LOCALAPPDATA\KaduDev\Sherex-Alpha\library.db") 'profile retained'
