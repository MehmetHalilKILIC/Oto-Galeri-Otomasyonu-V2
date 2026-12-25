[CmdletBinding()]
param([switch]$Demo,[switch]$Test,[switch]$BuildOnly)
$ErrorActionPreference='Stop'
$build=Join-Path $PSScriptRoot 'build'
New-Item -ItemType Directory -Force $build | Out-Null
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$package=Join-Path $build 'sqlite.zip'
if(!(Test-Path $package)){
    [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
    Invoke-WebRequest -UseBasicParsing -Uri 'https://api.nuget.org/v3-flatcontainer/stub.system.data.sqlite.core.netframework/1.0.113.3/stub.system.data.sqlite.core.netframework.1.0.113.3.nupkg' -OutFile $package
}
if((Get-FileHash $package -Algorithm SHA256).Hash -ne '1483E72DE600665E14C2706BDB6A7653BA4177C1B36942B62EF22A4C76C2BB46'){throw 'SQLite package checksum mismatch.'}
Expand-Archive -LiteralPath $package -DestinationPath "$build\packages" -Force
Copy-Item "$build\packages\lib\net46\System.Data.SQLite.dll","$build\packages\build\net46\x64\SQLite.Interop.dll" -Destination $build -Force
$refs=@('/nologo','/codepage:65001','/platform:x64',"/reference:$build\System.Data.SQLite.dll","$PSScriptRoot\Galeri\Store.cs")
$refs += "$PSScriptRoot\Galeri\Tanitim.cs"
foreach($png in Get-ChildItem "$PSScriptRoot\Galeri\Slaytlar\*.png"){
    $refs += "/resource:$($png.FullName),Slayt$($png.Name)"
}
if($Test){
    & $csc "/out:$build\Tests.exe" @refs "$PSScriptRoot\Testler\Tests.cs"
    if($LASTEXITCODE){throw 'Test compilation failed.'}
    & "$build\Tests.exe"
    if($LASTEXITCODE){throw 'Tests failed.'}
    return
}
& $csc /target:winexe "/out:$build\OtoGaleriV2.exe" @refs "$PSScriptRoot\Galeri\MainForm.cs" "$PSScriptRoot\Galeri\Program.cs"
if($LASTEXITCODE){throw 'Compilation failed.'}
if($BuildOnly){return}
if($Demo){& "$build\OtoGaleriV2.exe" --demo}else{& "$build\OtoGaleriV2.exe"}

