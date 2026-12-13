param([switch]$Portable)
$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
function HasDesktop {
  $key = 'HKLM:\SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App'
  if (Test-Path $key) { return [bool]((Get-Item $key).GetValueNames() | Where-Object { $_ -match '^10\.0\.\d+$' }) }
  return $false
}
function HasWebView {
  $id = '{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}'
  foreach ($key in @("HKLM:\SOFTWARE\WOW6432Node\Microsoft\EdgeUpdate\Clients\$id", "HKLM:\SOFTWARE\Microsoft\EdgeUpdate\Clients\$id", "HKCU:\SOFTWARE\Microsoft\EdgeUpdate\Clients\$id")) {
    $v = (Get-ItemProperty $key -Name pv -ErrorAction SilentlyContinue).pv
    if ($v -and $v -ne '0.0.0.0') { return $true }
  }
  return $false
}
function Install-Microsoft($url,$arguments,$elevate,$hash) {
  $file = Join-Path $env:TEMP ('ZapDuo-' + [guid]::NewGuid() + '.exe')
  try {
    Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $file -TimeoutSec 300
    if ($hash -and (Get-FileHash $file -Algorithm SHA512).Hash -ne $hash) { throw 'Hash invalido.' }
    $sig = Get-AuthenticodeSignature $file
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch '(?i)(^|,\s*)O=Microsoft Corporation(,|$)') { throw 'Assinatura Microsoft invalida.' }
    $params = @{FilePath=$file; ArgumentList=$arguments; Wait=$true; PassThru=$true}
    if ($elevate) { $params.Verb='RunAs' }
    $p = Start-Process @params
    if ($p.ExitCode -in @(3010,1641)) { throw 'Reinicie o Windows e execute a instalacao novamente.' }
    if ($p.ExitCode -ne 0) { throw "Instalador retornou $($p.ExitCode)." }
  } finally { Remove-Item $file -Force -ErrorAction SilentlyContinue }
}
try {
  if (!$Portable -and !(HasDesktop)) {
    Write-Host 'Baixando .NET Desktop Runtime 10 x64...'
    $meta = Invoke-RestMethod 'https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json' -TimeoutSec 60
    $release = $meta.releases | Where-Object { $_.windowsdesktop.version -eq $meta.'latest-release' } | Select-Object -First 1
    $f = $release.windowsdesktop.files | Where-Object { $_.rid -eq 'win-x64' -and $_.url -match '^https://builds\.dotnet\.microsoft\.com/.*\.exe$' } | Select-Object -First 1
    if (!$f -or $f.hash -notmatch '^[a-fA-F0-9]{128}$') { throw 'Runtime oficial nao localizado.' }
    Install-Microsoft $f.url '/install /quiet /norestart' $true $f.hash
    if (!(HasDesktop)) { throw '.NET Desktop Runtime nao detectado apos instalacao.' }
  }
  if (!(HasWebView)) {
    Write-Host 'Baixando WebView2 Evergreen Runtime...'
    Install-Microsoft 'https://go.microsoft.com/fwlink/p/?LinkId=2124703' '/silent /install' $false $null
    if (!(HasWebView)) { throw 'WebView2 nao detectado apos instalacao.' }
  }
  exit 0
} catch { Write-Host $_.Exception.Message; exit 1 }
