VideoGames Backend
Overview

This project is the backend API for the VideoGames application. It is built with ASP.NET Core and follows a clean architecture pattern with layered design, including Domain, Application, and Infrastructure layers.

The backend provides endpoints for:

Managing video games (CRUD operations)



Technologies

.NET 8 / .NET 7 / .NET 6 (depending on your setup)

C#

Entity Framework Core for data access

xUnit + Moq + FluentAssertions for unit testing

Prerequisites

.NET SDK
 (version used in the project)

SQL Server LocalDB (already configured in connection string)


Getting Started

Clone the repository

git clone <your-backend-repo-url>
cd VideoGames.Backend


Run the application

dotnet run


By default, the API will run on:
http://localhost:5017

If want to see the API use:
http://localhost:5017/swagger

The database connection is already configured in appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=VideoGamesDb;Trusted_Connection=True;TrustServerCertificate=True"
}


No additional setup or migration is needed.

License

This project is licensed under the MIT License.

If you want, I can also make a matching, concise README for your Angular client so both parts of your project have professional documentation. Do you want me to do that?
