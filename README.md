# JobFit

A small web API for saving and browsing developer job listings.
I built it to refresh my C# and learn ASP.NET Core, coming from Express.

## Tech stack
- C# / ASP.NET Core (.NET 8)
- Entity Framework Core
- SQL Server (LocalDB)
- Swagger

## Endpoints
| Method | Route | Description |
|---|---|---|
| GET | `/jobs` | List all jobs |
| GET | `/jobs/{id}` | Get one job |
| POST | `/jobs` | Add a job |

Invalid input returns `400`, and a missing job returns `404`.

## Getting started
You need the .NET 8 SDK and SQL Server LocalDB (Windows).

```
git clone https://github.com/mbulja/JobFit.git
cd JobFit
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef database update
dotnet run --launch-profile https
```

Then open https://localhost:7293/swagger.

## Planned
- Import job listings from public APIs
- Search and delete jobs
- Compare a CV with a job listing using AI