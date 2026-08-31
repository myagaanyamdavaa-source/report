# Тээврийн бүртгэлийн систем 🚚

Excel дээр суурилсан тээврийн бүртгэлийн системийг ASP.NET Core MVC болгон хувиргасан full-featured MVP.

---

## Нэвтрэх эрх

- Admin: admin / admin123
- Manager: manager / manager123

## ⚡ Эхлүүлэх

### Batch файл ажиллуулна
```batch
C:\TransportApp_Setup.bat
```

### PowerShell скрипт ажиллуулна
```powershell
powershell -ExecutionPolicy Bypass -File "C:\TransportApp_Setup.ps1"
```

### Гарын авлага
```powershell
mkdir C:\TransportApp
robocopy "C:\Users\myagmarsuren.n\OneDrive - monos\Тайлангууд\AI хичээл\report\TransportSystemMVP" "C:\TransportApp\TransportSystemMVP" /E
cd C:\TransportApp\TransportSystemMVP
dotnet restore
dotnet build
dotnet run
```

## 🔓 Нэвтрэх

http://localhost:5000

| Эрх | Username | Password |
|-----|----------|----------|
| Admin | admin | admin123 |
| Manager | manager | manager123 |

---

## ✨ Онцлог

✅ Dashboard  
✅ CRUD - Байгууллага, жолооч, машин, гэрээ, тариф, нэхэмжлэх  
✅ Тайлан (огноо + статусаар шүүлэх)  
✅ Админ хэрэглэгчийн удирдлага  
✅ Search / Filter  
✅ CSV export  

---

## 📋 Системийн шаардлага

- .NET 8.0 SDK
- SQL Server LocalDB
- Windows 10+

---

**Ready! 🚀**
