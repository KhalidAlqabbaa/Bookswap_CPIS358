# BookSwap

BookSwap is a website where university students buy and sell used books.
CPIS-358 Assignment 3, built with ASP.NET Core MVC (.NET 10), Entity Framework Core, ASP.NET Core Identity and SQL Server.

## Requirements

- Visual Studio with the "ASP.NET and web development" workload and .NET 10
- SQL Server 2022 Express and SQL Server Management Studio (SSMS)

The connection string is in `BookSwap/appsettings.json`:

```
Server=.\SQLEXPRESS;Database=BookSwapDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

## How to run

1. Open `BookSwap.sln` in Visual Studio.
2. Tools > NuGet Package Manager > Package Manager Console.
3. Type `update-database` and press Enter. This creates the `BookSwapDb` database (user tables and the Book table).
4. Press F5.
5. If Visual Studio asks to trust the development (HTTPS) certificate, click Yes.

To add, edit or delete a book: Register, click the confirm link on the next page, then Login.

## Team

- Khalid Alqabbaa (2441257)
- Yazan Mirza (2436740)
