param([switch]$DatabaseOnly)

$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$store=Join-Path $env:LOCALAPPDATA 'Employee_System_Sample'
$data=Join-Path $store 'mysql'
$mysqlBase='C:\Program Files\MySQL\MySQL Server 8.0'
$url='http://127.0.0.1:5051'
if(!(Test-Path -LiteralPath (Join-Path $store 'connection.json')) -or !(Test-Path -LiteralPath (Join-Path $data 'mysql'))){
 throw 'The presentation database is not installed on this computer.'
}
if(!(Get-NetTCPConnection -LocalPort 33307 -State Listen -ErrorAction SilentlyContinue)){
 $argsList=@('--no-defaults',('--basedir="{0}"' -f $mysqlBase),('--datadir="{0}"' -f $data),'--mysqlx=OFF','--skip-log-bin','--bind-address=127.0.0.1','--port=33307',('--log-error="{0}"' -f (Join-Path $store 'mysql-network.log')))
 $mysql=Start-Process (Join-Path $mysqlBase 'bin\mysqld.exe') -ArgumentList $argsList -WindowStyle Hidden -PassThru
 for($i=0;$i -lt 40 -and !(Get-NetTCPConnection -LocalPort 33307 -State Listen -ErrorAction SilentlyContinue);$i++){
   if($mysql.HasExited){throw 'The isolated presentation database could not start.'}
   Start-Sleep -Milliseconds 250
 }
}
if($DatabaseOnly){ return }
if(!(Get-NetTCPConnection -LocalPort 5051 -State Listen -ErrorAction SilentlyContinue)){
 $out=Join-Path $env:TEMP 'Employee_System-Presentation-build'
 & dotnet build Employee_System.csproj --no-restore -o $out -p:UseAppHost=false --nologo -v quiet
 if($LASTEXITCODE -ne 0){throw 'Presentation build failed.'}
 $env:ASPNETCORE_ENVIRONMENT='Presentation'
 $dll=Join-Path $out 'Employee_System.dll'
 $web=Start-Process (Get-Command dotnet).Source -ArgumentList @(('"{0}"' -f $dll),'--urls',$url) -WorkingDirectory $PSScriptRoot -WindowStyle Hidden -PassThru
 for($i=0;$i -lt 30 -and !(Get-NetTCPConnection -LocalPort 5051 -State Listen -ErrorAction SilentlyContinue);$i++){
   if($web.HasExited){throw 'The presentation website could not start.'}
   Start-Sleep -Milliseconds 250
 }
}
Start-Process "$url/Employees"
