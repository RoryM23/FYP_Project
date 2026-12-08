# Legion Collegiate

Legion Collegiate is an ASP.NET Core MVC application for managing collegiate esports teams and competitions. It includes player accounts, college and team listings, team-join requests, team challenges, fixtures, and game-specific results pages.

## Requirements

- .NET 10 SDK
- No separate database server is required; the app uses SQLite.

## Run locally

Run these commands from the repository root:

```powershell
dotnet restore FYP_Project.sln
dotnet build FYP_Project.sln
dotnet run --project FYP_Project\FYP_Project.csproj --launch-profile FYP_Project
```

The `FYP_Project` launch profile runs the app in Development. Open <https://localhost:5001> or <http://localhost:5000>.

## Database

The SQLite database is stored at `FYP_Project\App_Data\EsportsData.db`. On startup, the app creates the database schema and the four supported games if they are missing. The database path is configured by the `ConnectionStrings:EsportsData` setting in [`appsettings.json`](./FYP_Project/appsettings.json).

When running in Development, an otherwise-empty database is populated with sample colleges, teams, players, results, join requests, and challenges. The seed runs in a transaction and skips databases that already contain application records; it does not overwrite existing data. Production startup does not create demo accounts or sample competition data.

### Demo accounts

All seeded demo accounts use the password `Demo123!`.

- Admin: `admin@demo.test`
- Team captains: `captain.rl1@demo.test`, `captain.rl2@demo.test`, `captain.valorant1@demo.test`, `captain.valorant2@demo.test`, `captain.lol1@demo.test`, `captain.lol2@demo.test`, `captain.csgo1@demo.test`, `captain.csgo2@demo.test`
- Unassigned player: `free.agent@demo.test`

The seed also creates roster accounts in the `player.*@demo.test` pattern. These credentials are for local development only; do not use them in a deployed environment.

## Project layout

- `FYP_Project\Controllers` — MVC request handlers
- `FYP_Project\Models` — application data models
- `FYP_Project\ViewModels` — data supplied to MVC views
- `FYP_Project\Views` — Razor pages
- `FYP_Project\wwwroot` — static assets
- [`FYP_Project\Helpers\DbHelper.cs`](./FYP_Project/Helpers/DbHelper.cs) — SQLite connection, schema creation, and development seed data

The project targets .NET 10 and uses Dapper for SQLite data access and BCrypt for password hashing.
