# Stock Management System (C# WinForms + SQL)

Simple stock tracking application developed with C# Windows Forms and SQL Server.

## Features
- Add product
- List products
- Update product
- Delete product
- Search product by name or category
- Sell product and decrease stock automatically

## Technologies
- C#
- Windows Forms
- SQL Server

## Database Setup
1. Open SQL Server Management Studio.
2. Run `SQL_StokTakip.sql`.
3. Open the project in Visual Studio.
4. If needed, update the connection string inside `Form1.cs`.

## Connection String
Default:
```csharp
Data Source=.;Initial Catalog=StokTakipDB;Integrated Security=True;TrustServerCertificate=True
```

If you use LocalDB, change it to:
```csharp
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=StokTakipDB;Integrated Security=True
```
