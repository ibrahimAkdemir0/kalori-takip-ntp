# KaloriTakip-Setup.exe dosyasını üretir. Çalıştırma: powershell -ExecutionPolicy Bypass -File Kurulum\setup-olustur.ps1
param([string]$Cikti = (Join-Path $PSScriptRoot 'cikti'), [string]$Sembol = '')
$ErrorActionPreference = 'Stop'
$kok = Split-Path $PSScriptRoot
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$gecici = Join-Path ([IO.Path]::GetTempPath()) ('kalorisetup_' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force $gecici, $Cikti | Out-Null
try {
    # .NET de pakete girer, kurulacak bilgisayarda .NET yüklü olması gerekmez.
    dotnet publish "$kok\KaloriTakip.Arayuz" -c Release -r win-x64 --self-contained true -p:DebugType=none -p:SatelliteResourceLanguages=tr -o "$gecici\program" -v q
    if ($LASTEXITCODE -ne 0) { throw 'Yayınlama başarısız.' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory("$gecici\program", "$gecici\program.zip", 'Optimal', $false)
    $ref = '/r:System.IO.Compression.dll', '/r:System.IO.Compression.FileSystem.dll', '/r:Microsoft.CSharp.dll', '/r:System.Core.dll'
    & $csc /nologo /codepage:65001 /target:winexe /platform:anycpu /define:KALDIR "/out:$gecici\kaldir.exe" $ref "$PSScriptRoot\Kurulum.cs"
    if ($LASTEXITCODE -ne 0) { throw 'Kaldırma programı derlenemedi.' }
    $tanim = if ($Sembol) { "/define:$Sembol" } else { '/define:KURULUM' }
    & $csc /nologo /codepage:65001 /target:winexe /platform:x64 $tanim "/out:$Cikti\KaloriTakip-Setup.exe" "/res:$gecici\program.zip,program.zip" "/res:$gecici\kaldir.exe,kaldir.exe" $ref "$PSScriptRoot\Kurulum.cs"
    if ($LASTEXITCODE -ne 0) { throw 'Kurulum programı derlenemedi.' }
}
finally { Remove-Item -Recurse -Force $gecici }
Get-Item "$Cikti\KaloriTakip-Setup.exe" | Select-Object FullName, Length
