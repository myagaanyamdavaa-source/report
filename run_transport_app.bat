@echo off
mkdir C:\TransportApp 2>nul
xcopy "C:\Users\myagmarsuren.n\OneDrive - monos\Тайлангууд\AI хичээл\report\TransportSystemMVP" "C:\TransportApp\TransportSystemMVP" /E /I
cd /d C:\TransportApp\TransportSystemMVP
dotnet restore
dotnet build
dotnet run --urls "http://localhost:5000"
