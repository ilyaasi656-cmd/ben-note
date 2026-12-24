# Install "Ben Note" (WebView2 host) for the current user and put a shortcut on the Desktop.
$ErrorActionPreference = 'Stop'

$root  = 'C:\Users\DIABLO\.config\freebuff-desktop\local-projects\5595246b-914a-4fd5-98a5-a61ec4c4687f\paper-notes'
$hostDir = Join-Path $root 'host'
$install = Join-Path $env:LOCALAPPDATA 'Programs\Ben Note'

if (-not (Test-Path (Join-Path $hostDir 'BenNote.exe'))) { throw 'BenNote.exe not found. Compile the host first.' }

# stop a running copy (old Electron or new host)
Get-Process electron -ErrorAction SilentlyContinue | Stop-Process -Force
Get-Process BenNote -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600

if (Test-Path $install) { Remove-Item -Recurse -Force $install }
New-Item -ItemType Directory -Force -Path $install | Out-Null

foreach ($f in @('BenNote.exe','Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll','WebView2Loader.dll')) {
  Copy-Item (Join-Path $hostDir $f) (Join-Path $install $f) -Force
}

$appDir = Join-Path $install 'app'
New-Item -ItemType Directory -Force -Path $appDir | Out-Null
foreach ($f in @('index.html','styles.css','app.js','assistant-config.js')) {
  $src = Join-Path $root $f
  if (Test-Path $src) { Copy-Item $src (Join-Path $appDir $f) -Force }
}
Copy-Item (Join-Path $root 'assets') (Join-Path $appDir 'assets') -Recurse -Force

$desktop = [Environment]::GetFolderPath('Desktop')
$lnkPath = Join-Path $desktop 'Ben Note.lnk'
if (Test-Path $lnkPath) { Remove-Item -Force $lnkPath }
$ws = New-Object -ComObject WScript.Shell
$sc = $ws.CreateShortcut($lnkPath)
$sc.TargetPath = Join-Path $install 'BenNote.exe'
$sc.WorkingDirectory = $install
$sc.IconLocation = (Join-Path $appDir 'assets\icon.ico') + ',0'
$sc.Description = 'Ben Note'
$sc.Save()

Write-Output ('INSTALLED ' + $install)
Write-Output ('SHORTCUT ' + $lnkPath)
