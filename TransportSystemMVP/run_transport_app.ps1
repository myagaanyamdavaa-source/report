$ErrorActionPreference = "Stop"

$source = "C:\Users\myagmarsuren.n\OneDrive - monos\Тайлангууд\AI хичээл\report\TransportSystemMVP"
$target = "C:\TransportApp\TransportSystemMVP"

New-Item -ItemType Directory -Force -Path "C:\TransportApp" | Out-Null

if (Test-Path $target) {
    Remove-Item -Recurse -Force $target
}

Copy-Item -Recurse -Force $source $target

Set-Location $target
Write-Host "Restoring packages..."
dotnet restore
Write-Host "Building project..."
dotnet build
Write-Host "Starting application..."
dotnet run --urls "http://localhost:5000"
