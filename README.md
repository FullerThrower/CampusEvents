# Campus Events Management System (CEMS)

Course Project #1 — server-rendered ASP.NET Core MVC/Razor application with Identity, EF Core, SQL Server, project-owned CSS and xUnit relational/HTTP tests. The existing application and solution use the name **CampusEvents**.

## Repository layout

- `CampusEvents.slnx` — solution
- `src/CampusEvents/` — MVC application
- `tests/CampusEvents.Tests/` — SQL Server relational and HTTP tests
- `docs/` — requirements, verification and operational handoff
- `.github/workflows/cems-ci.yml` — reusable CI quality gate

## Prerequisites

- .NET 10 SDK and patched .NET 10/ASP.NET Core runtime; both projects target `net10.0`. Developer's last supplied SDK was 11.0.100, with .NET 10 runtime 10.0.15; confirm current patched versions.
- SQL Server LocalDB for Windows Development and isolated tests, or an approved SQL Server test instance. Earlier observed LocalDB version: 15.0.4382.1.
- Local EF Core CLI tool (last supplied manifest: 10.0.13; verify against installed package family).
- Git, a terminal and a current browser.

From the solution root:

```cmd
dotnet --info
dotnet tool restore
dotnet ef --version
sqllocaldb info MSSQLLocalDB
dotnet restore .\CampusEvents.slnx
```

Review dependency advisories rather than indiscriminately updating major versions:

```cmd
dotnet package list --project .\CampusEvents.slnx --vulnerable --include-transitive
```

## Development configuration

Use an isolated Development database. Confirm target server and database before any schema changes. Instance startup if needed: `sqllocaldb start MSSQLLocalDB`.

If user secrets have not been initialized, run `dotnet user-secrets init --project src\CampusEvents`. Set the following keys with your own disposable Development values (replace placeholders; never commit secrets or paste them in evidence).

```cmd
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True;TrustServerCertificate=True" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Email" "YOUR_DEV_ORGANIZER_EMAIL" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Password" "YOUR_DEV_ORGANIZER_PASSWORD" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Email" "YOUR_DEV_ADMIN_EMAIL" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Password" "YOUR_DEV_ADMIN_PASSWORD" --project src\CampusEvents
```

LocalDB integrated authentication above is for Development only. The Development startup seeds sample data and accounts; do not use this configuration in Production. Back up valuable Development data before schema changes.

## Database and app

```cmd
dotnet ef migrations list -p src\CampusEvents -s src\CampusEvents -- --environment Development
dotnet ef database update -p src\CampusEvents -s src\CampusEvents -- --environment Development
dotnet build .\CampusEvents.slnx
dotnet dev-certs https --trust
dotnet run --project src\CampusEvents --launch-profile https
```

Trust the development HTTPS certificate once if needed. Open the printed URL. Use Ctrl+C to stop the app. Never use database recreation as a substitute for migrations.

## Automated tests

```cmd
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --list-tests
dotnet test .\CampusEvents.slnx
```

The inherited SQL Server fixture creates and removes only GUID-named test databases. By default it uses LocalDB. If an approved separate test server is required, `CEMS_TEST_SQLSERVER` must target its master catalog without an attached file; never use a live or valuable application database. The final-seat automated test checks competing requests and the database count. The distinct controlled SQL Server lock-gate exercise documents an observed blocking/release order and fresh database state; preserve separate evidence rather than treating the automated test as proof of that manual schedule.

## Roles and quality checks

- Public: browse Published future Events; view Published or Cancelled Details.
- Participant: manage own current registrations.
- Organizer: own Event forms and lifecycle; owned rosters.
- Organizer + Administrator: permitted foreign roster exception; Administrator-only cannot access this endpoint.
- Administrator: Event oversight, Organizer access and Categories.

Server-side authorization, ownership checks, antiforgery, controlled business refusals and a generic non-Development error page protect these workflows. Verify keyboard use, visible focus, labels, feedback and responsive layout in at least two approved browsers; record actual browser versions and viewport dimensions. Record the fixed-clock, lifecycle, capacity, security, performance and persistence checks in the traceability record.

## Release and deployment handoff

```cmd
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx -c Release --no-restore
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release --no-build -o .\artifacts\CampusEvents-Release
tar -cf .\artifacts\CampusEvents-Release.tar -C .\artifacts\CampusEvents-Release .
certutil -hashfile .\artifacts\CampusEvents-Release.tar SHA256
git rev-parse HEAD
```

Run from a reviewed revision and stop if any earlier step fails. Generated artifacts belong in the ignored artifacts directory. CI uses a Windows runner and real LocalDB tests, and packages only after the test gate succeeds. Record the actual CI URL, source commit, test results and SHA-256. Production host, configuration, SQL privileges, data protection, approved time zone and recovery decisions belong to Lesson 10; do not deploy or migrate a live database in Lesson 09.

- [Project traceability](docs/Project1-Traceability.md)
- [Lesson 09 verification](docs/lesson-09-traceability.md)
- [Production readiness](docs/Production-Readiness.md)
- [Operations SOP](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)

## Live Deployment

The Campus Events Management System is deployed to Azure App Service
and connected to Azure SQL Database.

[Open CampusEvents](https://campusevents-neithan-eqh5bggmf3evbbdr.chilecentral-01.azurewebsites.net)
- [Lesson 10 deployment verification](docs/lesson-10-traceability.md)
