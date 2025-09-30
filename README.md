# 🎟️ Tickify

Tickify is a full-stack **movie ticket booking & e-commerce system** built with **ASP.NET Core MVC** and **Entity Framework Core**.  
It allows users to browse movies, manage shopping carts, and place orders, while providing an **admin panel** for managing movies, actors, producers, and sales invoices.

---

## 📌 Features

### 👥 User Features
- 🔐 **Authentication & Authorization** with ASP.NET Identity (Register, Login, Logout, Roles).
- 🎬 Browse and search for **movies, actors, and producers**.
- 🛒 **Shopping cart** with quantity updates and real-time cart summary.
- 💳 Place orders & checkout.
- 📜 View personal order history.

### 🛠️ Admin Features
- 🎭 Manage **Actors, Producers, Movies, and Cinemas**.
- 👤 Manage **Users & Roles** (lock/unlock accounts, assign roles).
- 🧾 Manage **Sales Invoices** and order statuses.
- 🗑️ AJAX-based **deletion with SweetAlert2 confirmation**.
- 📊 Role-based **dashboard and reporting**.

### ⚙️ Technical Features
- **Entity Framework Core** Code-First with migrations.
- **View Components** (e.g., ShoppingCartSummary).
- **Seed Data** for roles, users, and default entities.
- **Soft delete** & audit fields (CreatedBy, UpdatedBy).
- **Cascade delete** & historical preservation for invoices.
- **AutoMapper / Mapster** for DTOs and mapping.
- Responsive **Bootstrap 5 UI** with **Toastr** and **SweetAlert2** integration.

---

## 🏗️ Tech Stack

- **Backend:** ASP.NET Core MVC 8.0, C#
- **Database:** SQL Server + EF Core (Code-First)
- **Frontend:** Razor Pages, Bootstrap 5, jQuery, Toastr, SweetAlert2
- **Authentication:** ASP.NET Identity
- **Mapping:** Mapster
- **Containerization (optional):** Docker
- **Other:** Dependency Injection, Repository Pattern

---

## 📂 Project Structure
Tickify/
│── Tickify.sln
│
├── Tickify.Mvc/ # ASP.NET Core MVC project
│ ├── Controllers/ # Controllers (Movies, Actors, Users, Admin, etc.)
│ ├── Models/ # Entity models (Movie, Actor, Producer, Cinema, etc.)
│ ├── ViewModels/ # View Models & DTOs
│ ├── Views/ # Razor Views
│ ├── Migrations/ # EF Core migrations
│ ├── Data/ # DbContext, Seed Data
│ ├── Services/ # Business logic (Repositories, Managers)
│ ├── wwwroot/ # Static assets (CSS, JS, images)
│ └── Program.cs / Startup.cs
│
└── README.md # Project documentation


---

## 🚀 Getting Started

### ✅ Prerequisites
Make sure you have installed:
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or Dockerized SQL Server)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Rider](https://www.jetbrains.com/rider/)

### ⚙️ Setup & Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/your-username/tickify.git
   cd tickify/Tickify.Mvc

🚀 Getting Started
✅ Prerequisites

Make sure you have installed:

.NET 8 SDK

SQL Server
 (or Dockerized SQL Server)

Visual Studio 2022
 or Rider

⚙️ Setup & Installation

Clone the repository

git clone https://github.com/your-username/tickify.git
cd tickify/Tickify.Mvc


Update database

dotnet ef database update


Run the application

dotnet run


Navigate to https://localhost:5001


### 🎮 Usage
#### 👥 User

Register / Login

Browse movies & actors

Add tickets to cart

Checkout with order summary

#### 🛠️ Admin

Manage actors, producers, movies, and cinemas

Assign/remove roles

Lock/unlock users

Manage invoices

#### 🛠️ Delivery Man

View assigned deliveries

Update order status

Confirm delivery completion


📜 License

This project is licensed under the MIT License.
You are free to use, modify, and distribute this project for personal or commercial purposes.
