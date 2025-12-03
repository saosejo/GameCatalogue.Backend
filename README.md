# VideoGames Backend

## Overview
This project is the **backend API** for the VideoGames application.  
It is built with **ASP.NET Core** and follows a clean architecture pattern with layered design, including **Domain**, **Application**, and **Infrastructure** layers.

The backend provides endpoints for:

- Managing video games (CRUD operations)

---

## Technologies

- **.NET 8 / .NET 7 / .NET 6** (depending on your setup)  
- **C#**  
- **Entity Framework Core** for data access  
- **xUnit + Moq + FluentAssertions** for unit testing  

---

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (version used in the project)  
- SQL Server LocalDB (already configured in connection string)  

---

## Getting Started

1. **Clone the repository**

git clone <your-backend-repo-url>
cd VideoGames.Backend

2. **Run the application**
dotnet run

 -By default, the API will run on:
 http://localhost:5017

 -You can view the API documentation using Swagger:
 http://localhost:5017/swagger

 -The database connection is already configured in appsettings.json:
 
 "ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=VideoGamesDb;Trusted_Connection=True;TrustServerCertificate=True"
}

