# JobFit

A job search organizer. It finds job listings, saves the interesting ones and tracks every application on a drag and drop board.

I built it to refresh my C# and learn ASP.NET Core, coming from Express.

![JobFit board](docs/board.png)

## Features
- Search remote jobs online and save them to the board
- Import all open positions of a company that uses Greenhouse
- Add jobs from any other source manually
- Drag jobs between Saved, Applied, Interview and Rejected

## Tech stack
- C# / ASP.NET Core (.NET 8)
- Entity Framework Core and SQL Server (LocalDB)
- HTML, CSS and JavaScript
- xUnit

## Getting started
You need the .NET 8 SDK and SQL Server LocalDB (Windows).

```
git clone https://github.com/mbulja/JobFit.git
cd JobFit
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef database update
dotnet run --launch-profile https
```

- Board: https://localhost:7293
- API documentation: https://localhost:7293/swagger

Run the tests with `dotnet test JobFit.Tests`.

## Endpoints
| Method | Route | Description |
|---|---|---|
| GET | `/jobs?search=engineer&status=Applied` | List saved jobs, both filters are optional |
| GET | `/jobs/{id}` | Get one job |
| GET | `/jobs/stats` | Number of jobs for each status |
| GET | `/jobs/online?q=junior developer` | Search remote jobs online |
| POST | `/jobs` | Add a job |
| POST | `/jobs/import/{company}` | Import jobs from a Greenhouse job board |
| PATCH | `/jobs/{id}/status` | Change the application status |
| DELETE | `/jobs/{id}` | Delete a job |

## Design decisions
- **Only public APIs:** listings come from Greenhouse and [Himalayas](https://himalayas.app), without scraping.
- **Import skips known URLs:** running it twice does not create duplicates.
- **Separate request model:** clients cannot set the job ID, the database does.
- **Migrations in the repo:** anyone can create the same database with one command.

## Planned
- Notes and reminders for each application
- Compare a CV with a job listing using AI