# JobFit

A small web API that collects developer job listings in one place.
I built it to refresh my C# and learn ASP.NET Core, coming from Express.

## Tech stack
- C# / ASP.NET Core (.NET 8)
- Entity Framework Core
- SQL Server (LocalDB)
- Swagger

## Endpoints
| Method | Route | Description |
|---|---|---|
| GET | `/jobs?search=engineer` | List jobs, optionally filtered by title |
| GET | `/jobs/{id}` | Get one job |
| POST | `/jobs` | Add a job |
| POST | `/jobs/import/{company}` | Import jobs from a Greenhouse job board |
| DELETE | `/jobs/{id}` | Delete a job |

Example: `POST /jobs/import/stripe` saves Stripe's open positions and skips the ones already stored.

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

## Design decisions
- **Separate request model:** clients cannot set the job ID, the database does.
- **Import skips known URLs:** running it twice does not create duplicates.
- **Migrations in the repo:** anyone can create the same database with one command.

## Planned
- React frontend
- Compare a CV with a job listing using AI