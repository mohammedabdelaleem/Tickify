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

