# Week4_CitizenQueue_Crud — Citizen Queue Management System

## 1. System Overview
A C# Windows Forms (`net10.0-windows`) desktop application connected to Microsoft SQL Server Express (`.\SQLEXPRESS`, database `Week4_CitizenQueue_Test`) for managing citizen service queue entries with modal authentication, salted PBKDF2 password verification, parameterized CRUD operations, CSV export, and local AppData logging.

## 2. Prerequisites
- Windows OS with .NET SDK supporting `net10.0-windows`
- Microsoft SQL Server Express (`.\SQLEXPRESS`) and `sqlcmd` (optional for CLI setup)
- NuGet package: `Microsoft.Data.SqlClient` (`8.0.0`)
- Git and GitHub access to `https://github.com/RaniDanTan/week4-citizen-queue-crud.git`

## 3. Installation and Database Setup
1. Clone the repository:
   ```powershell
   git clone [https://github.com/RaniDanTan/week4-citizen-queue-crud.git](https://github.com/RaniDanTan/week4-citizen-queue-crud.git)
   cd week4-citizen-queue-crud