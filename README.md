# Cinema Booking System

CMPS202 Database project, Team 7. A cinema booking system for customers, booking clerks and administrators.

**Stack:** SQL Server + C# WinForms (.NET Framework 4.8), built like the labs: Form → `Controller` → `DBManager` → SQL Server. Parameterized SQL and small stored procedures, no ORM.

## Folders

| Folder | What's in it |
|---|---|
| `docs/` | [project-guide.md](docs/project-guide.md) (requirements, ER design, schema, checklist, team split, TA feedback) and the course PDFs in `references/` |
| `sql/` | The database scripts, run in order: `00_create_database` → `01_tables` → `02_views` → `03_triggers` → `04_procedures` → `05_reports` → `06_seed` |
| `src/` | The Visual Studio solution `CinemaBooking.sln` |

## Getting started

1. Install SQL Server (Express is fine) and SSMS, and Visual Studio 2022 with the ".NET desktop development" workload.
2. In SSMS, open and run `sql/00_create_database.sql`, then the other `sql/` files in order with `CinemaDB` selected.
3. Open `src/CinemaBooking.sln`. In `DBManager.cs`, set `Data Source` to the server name you use in SSMS (for example `.` or `.\SQLEXPRESS`).
4. Press F5.

## How we work

- **Who does what:** [team split](docs/project-guide.md#team-split).
- **Git:** commit and push straight to `main`. Run `git pull` before you start working and before you push, so you have everyone's latest changes.
- **SQL:** add your objects to the right `sql/` file under a comment with the feature name. Table changes go through the owner of `01_tables.sql`, so there is one version.
- **C#:** your Controller functions go in your own file in `src/CinemaBooking/Controllers/` (see the README there). Always pass values as `@parameters` (see `DBManager.cs`), never glue them into the query string.
- **Forms:** show names in ComboBoxes, never ask the user to type an ID; check the input before calling the Controller; organize menus by task, not by table.
- **Connection string:** if your `Data Source` is different, change it locally but don't commit that change.
