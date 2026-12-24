# Start Ben Note silently in the background, then let it appear after a delay
# with a surprise note: "اناااااس"
param([int]$Delay = 8)

$install = Join-Path $env:LOCALAPPDATA 'Programs\Ben Note'
$exe = Join-Path $install 'BenNote.exe'
if (-not (Test-Path $exe)) { throw 'Ben Note is not installed. Run install-desktop.ps1 first.' }

$note = -join [char[]](0x0627,0x0646,0x0627,0x0627,0x0627,0x0627,0x0627,0x0633)

Get-Process BenNote -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600

Start-Process -FilePath $exe -WorkingDirectory $install -ArgumentList @("--delay=$Delay", "--note=$note")
Write-Output ('STARTED hidden, appears after ' + $Delay + 's')
