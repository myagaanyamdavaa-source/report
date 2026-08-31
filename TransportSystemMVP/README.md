# Тээврийн бүртгэлийн систем (Transport System MVP)

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-blue)
![License](https://img.shields.io/badge/License-Apache%202.0-green)
![Status](https://img.shields.io/badge/Status-Active-brightgreen)

Modern professional transport management web application built with ASP.NET Core MVC, designed for comprehensive fleet and logistics management.

## 📋 Features

- ✅ **Dashboard** - Real-time metrics and analytics
- ✅ **Master Data Management**
  - Offices (Байгууллага)
  - Drivers (Жолооч)
  - Vehicles (Машин)
  - Contracts (Гэрээ)
  - Tariffs (Тариф)
- ✅ **Financial Management**
  - Invoice Management (Нэхэмжлэх)
  - Revenue Tracking (Орлогын бүртгэл)
  - Expense Tracking (Зардлын бүртгэл)
- ✅ **Reporting & Analytics** - Date range & status filtering
- ✅ **Admin Features** - User management, role-based access
- ✅ **Search & Filter** - Advanced search on all entities
- ✅ **CSV Export** - Export data in CSV format
- ✅ **Responsive UI** - Bootstrap 5.3.3 with Mongolian localization

---

## 🛠️ Tech Stack

| Component | Technology |
|-----------|-----------|
| Framework | ASP.NET Core MVC 8.0 |
| Database | SQL Server LocalDB + EF Core 8.0.10 |
| Authentication | Cookie-based + Role-based Authorization |
| Frontend | Bootstrap 5.3.3 + Responsive Design |

---

## 📦 Prerequisites

- ✅ .NET 8.0 SDK
- ✅ SQL Server LocalDB
- ✅ Windows 10+
- ✅ Git

---

## 🚀 Quick Start

### Option 1: Automated (Recommended)

```batch
C:\SETUP_NOW.bat
```

### Option 2: Manual

```powershell
git clone https://github.com/myagaanyamdavaa-source/TransportSystemMVP.git
cd TransportSystemMVP
dotnet restore
dotnet build
dotnet run
```

### Option 3: Visual Studio

1. Open `TransportSystemMVP.sln`
2. Press `F5`

---

## 🌐 Access

```
http://localhost:5000
```

### Default Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | admin | admin123 |
| Manager | manager | manager123 |

---

## 📊 Database Schema

- **Offices** → Drivers, Vehicles
- **Contracts** → Drivers, Vehicles, Tariffs, Invoices
- **RevenueEntries, ExpenseEntries**
- **Users** (Authentication)

---

## 📁 Project Structure

```
TransportSystemMVP/
├── Controllers/      # Logic
├── Views/           # UI (Razor)
├── Models/          # Entities
├── Data/            # DbContext
├── Helpers/         # Utilities
├── Migrations/      # DB Migrations
├── Program.cs       # Startup
└── appsettings.json # Config
```

---

## 🔐 Security

- ✅ Cookie-based authentication
- ✅ Role-based authorization
- ✅ Password hashing
- ✅ Trusted database connection

---

## 🐛 Troubleshooting

**Connection refused:**
```powershell
sqllocaldb start mssqllocaldb
```

**Port in use:**
```powershell
netstat -ano | findstr :5000
```

---

## 📄 License

Apache License 2.0 - See [LICENSE](LICENSE) file

---

## 👤 Author

**Myagaar Yamdavaa**  
GitHub: [@myagaanyamdavaa-source](https://github.com/myagaanyamdavaa-source)

---

**Made with ❤️ in Mongolia**
