# HomeEasy

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9.0-blue?style=flat-square" alt=".NET 9" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-Razor%20Pages-blueviolet?style=flat-square" alt="Razor Pages" />
  <img src="https://img.shields.io/badge/Entity%20Framework%20Core-9.0-green?style=flat-square" alt="EF Core 9" />
  <img src="https://img.shields.io/badge/License-MIT-yellow?style=flat-square" alt="MIT License" />
</p>

---

# 🚀 HomeEasy: Professional Home Services Booking & Management Platform

> **Contact:** MohammadAlhamood20031010@gmail.com

---

## ✨ Why HomeEasy Stands Out

- **Clean, Scalable Architecture:**
  - Repository & UnitOfWork patterns for maintainability and extensibility.
  - Modular Areas for roles (Admin, Customer, Employee, Identity) for clear separation of concerns.
  - Strong, extensible domain models (Service, Booking, Review, Category, ApplicationUser).
- **Enterprise-Grade Security:**
  - Full ASP.NET Identity integration: user/role management, 2FA, password reset, and more.
  - Best practices in authentication & authorization for robust access control.
- **Modern User Experience:**
  - Responsive, interactive Razor Pages UI for all devices.
  - Built-in reviews and ratings for transparency and service quality.
  - Real-time notifications and alerts for a professional feel.
- **Developer & Business Ready:**
  - Smart data seeding: categories, users, and services for instant demo and testing.
  - EF Core Code First migrations for easy DB management.
- **Highly Customizable:**
  - Effortless addition of new services, categories, or business logic.
  - Easily adaptable for other service markets.

---

## 🏗️ Project Structure
HomeEasy/
│
├── Areas/           # Role-based modules (Admin, Customer, Employee, Identity)
├── DataAccess/      # Data layer, repositories, migrations
├── Models/          # Core entities (Service, Booking, Review, Category, ApplicationUser)
├── Utility/         # Helpers and constants
├── wwwroot/         # Static files (js, css, images)
└── Program.cs       # Application entry point
---

## 🛠️ Tech Stack
- **ASP.NET Core 9 (Razor Pages)**
- **Entity Framework Core 9 (Code First)**
- **SQL Server**
- **ASP.NET Identity**
- **jQuery Validation**
- **Repository/UnitOfWork Pattern**

---

## ⚡ Getting Started

1. **Prerequisites:** .NET 9 SDK & SQL Server installed.
2. **Clone the repository:**git clone <repo-url>3. **Configure the database connection:**
   - Edit `appsettings.json` and set your connection string under `DefaultConnection`.
4. **Apply migrations & seed the database:**dotnet ef database update5. **Run the project:**dotnet run --project HomeEasy/HomeEasy.csproj6. **Browse the app:**
   - Open your browser at `https://localhost:5001` or the URL shown in the terminal.

---

## 👤 Demo Accounts

| Role         | Email                        | Password       |
|--------------|------------------------------|---------------|
| Provider     | provider@example.com         | Provider@123  |
| Customer     | customer@example.com         | Customer@123  |
| Employee     | employee1@example.com        | Employee@123  |

> Use these accounts to explore all features by role.

---

## 💡 Expansion Opportunities
- Integrate online payment gateways (PayPal, Stripe, etc.)
- Email & SMS notifications
- Advanced admin dashboard
- Multi-language support (i18n)
- Mobile app integration

---

## 📄 License

This project is open-source and licensed under the MIT License.

---

## 🏆 Why Choose HomeEasy for Your Business or Team?

- **Production-ready for commercial launch or rapid customization.**
- **Architecture enables easy integration with other systems or SaaS transformation.**
- **Modern UX, robust security, and future-proof extensibility.**
- **Ideal for startups, dev teams, or as a strong portfolio project.**

---

<p align="center">
  <b>Ready to launch? Clone HomeEasy and start building your next-gen home services platform!</b>
</p>

---

<!-- TAGS: .NET9, ASP.NET Core, Razor Pages, Home Services, Booking Platform, Clean Architecture, Identity, EF Core, SaaS, Open Source, Professional, Modern UI, Repository Pattern, UnitOfWork, SQL Server, Admin Panel, Multi-role, Reviews, Ratings, Notifications, MIT License -->
