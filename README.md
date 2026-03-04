# Full-Stack Desktop E-Commerce Management System
NOTE : 🛠️ Project Status
Please note that this is a practice project created for learning purposes. It serves as a demonstration of my ability to build full-stack desktop applications. Because it was built to explore specific technical concepts, it may contain minor bugs or unhandled edge cases that would typically be addressed in a professional, fully-tested production environment.
A high-performance desktop application built with C# and .NET, designed to manage a retail perfume business. This project demonstrates a complete end-to-end flow from user shopping to administrative business intelligence.

## 🚀 Key Features

### 🛍️ Customer Experience
- **Dynamic Product Browsing:** View categorized products (Men, Women, Unisex) with real-time stock status.
- **Interactive Shopping Cart:** Thread-safe cart management with automated UI updates and quantity controls.
- **Secure Checkout:** Transaction-safe checkout process that updates inventory and sales counts simultaneously.
- **Guest Mode:** Allows users to browse products without creating an account.

### 🔒 Security & Authentication
- **Secure Login:** Industry-standard password hashing using **BCrypt**.
- **Email Verification:** Automated SMTP integration to verify new user accounts via unique codes.
- **Role-Based Access:** Distinct interfaces for Customers and Administrators.

### 📊 Admin Analytics Dashboard
- **Sales Intelligence:** Track Total Revenue, Top Selling Products, and Category Performance.
- **Inventory Management:** Real-time "Low Stock" alerts and automated brand/product management.
- **User Management:** Full visibility into registered customer accounts and order history.

## 🛠️ Tech Stack
- **Language:** C#
- **Framework:** .NET (Windows Forms)
- **Database:** SQL Server
- **ORM:** Entity Framework Core (Code First)
- **Libraries:** BCrypt.Net, Microsoft.EntityFrameworkCore.SqlServer
- **Integration:** SMTP for Email Services

## 📸 Screenshots
in screenshot folder 

## ⚙️ Setup & Installation
1. Clone the repository.
2. Ensure SQL Server is running.
3. Update the connection string in `dbManager` (Class1.cs).
4. Run `Update-Database` in the Package Manager Console to create the schema.
5. Set the `EMAIL_APP_PASSWORD` environment variable for email features.
