# CampusEvents — Initial Administrator Bootstrap

Status: Successfully compiled, rehearsed using an isolated LocalDB
database, and executed against the authorized production database.
The production Administrator account and Identity roles were verified
on December 11, 2026.

## Scope

This is a standalone .NET 10 console project. It references the existing web
project but never starts its HTTP host and does not invoke its Development
seeders. It creates the two Identity roles using RoleManager and an initial
Administrator using UserManager. Existing accounts are never promoted, passwords
are never reset, and no schema migrations are applied. An existing Administrator
causes apply to stop. A transaction wraps role/user creation. Only these intended
targets are supported:

- Production: campusevents-neithan-sql.database.windows.net / CampusEventsDb
- Isolated local rehearsal: (localdb)\MSSQLLocalDB / CemsBootstrapTest

It verifies the four-migration release history against the application's
migration assembly, including the latest reviewed migration
20261210024945_EnforceCategoryNameUniqueness. If the history differs, stop and
review rather than modifying the target. Passwords are read without echo and
never passed on the command line or written to configuration files. Production
SQL uses encrypted transport with certificate verification.

## Install

Extract the ZIP at the CampusEvents repository root (the folder containing
CampusEvents.slnx). It creates tools/CampusEvents.Bootstrap/ only. No existing
source files or workflows need to be changed.

From Windows CMD at the repository root:

    dotnet restore tools\CampusEvents.Bootstrap\CampusEvents.Bootstrap.csproj
    dotnet build tools\CampusEvents.Bootstrap\CampusEvents.Bootstrap.csproj -c Release --no-restore

Do not proceed if either fails.

## Rehearse on isolated LocalDB

Ensure the SQL LocalDB instance is running:

    sqllocaldb start MSSQLLocalDB

Use a fresh database named CemsBootstrapTest, never the normal development
database. If that name already exists and is not known to be a disposable
rehearsal database, stop. Do not delete or reset existing databases.

Create its schema with the repository's existing EF tooling:

    dotnet tool restore

    set "ConnectionStrings__DefaultConnection=Server=(localdb)\MSSQLLocalDB;Database=CemsBootstrapTest;Trusted_Connection=True;TrustServerCertificate=True"

    dotnet ef database update --project src\CampusEvents\CampusEvents.csproj --startup-project src\CampusEvents\CampusEvents.csproj --connection "Server=(localdb)\MSSQLLocalDB;Database=CemsBootstrapTest;Trusted_Connection=True;TrustServerCertificate=True" -- --environment Production

    set "ConnectionStrings__DefaultConnection="

Inspect:

    dotnet run --project tools\CampusEvents.Bootstrap\CampusEvents.Bootstrap.csproj -c Release --no-build -- --check --local-test

Expected: no Administrators on a fresh rehearsal database, no changes made.

Apply locally (enter CemsBootstrapTest at the target prompt and use temporary,
unique rehearsal credentials that are NOT your production credentials):

    dotnet run --project tools\CampusEvents.Bootstrap\CampusEvents.Bootstrap.csproj -c Release --no-build -- --apply --local-test

Run the read-only check again. Expected: both roles exist, one Administrator,
zero Organizers (unless other authorized operations have occurred).
Run local apply a second time: the tool must refuse before creating another
Administrator. Check again to confirm counts remain unchanged.

## Production (only after course approval)

1. Document approval, verified deployed commit, approved SQL principal and target,
   migration history, and recovery plan. Use a separately approved DML principal
   with the necessary Identity table permissions and migration-history read access.
   Do not broaden runtime credentials or grant DDL to the website. Never open a
   broad firewall rule. If temporary client access is approved, remove it after use.
2. Run the read-only check:

       dotnet run --project tools\CampusEvents.Bootstrap\CampusEvents.Bootstrap.csproj -c Release --no-build -- --check

   Enter the approved SQL login and password privately. Confirm the target and
   migration history. No role or user is created by this command.
3. If the initial Administrator is absent, the procedure is approved, and the
   rehearsal passed, run:

       dotnet run --project tools\CampusEvents.Bootstrap\CampusEvents.Bootstrap.csproj -c Release --no-build -- --apply

   Enter the SQL login/password privately, the authorization confirmation, the
   exact database name, a NEW Administrator email you control, display name,
   and unique strong password (at least 16 characters). Never reuse Development
   passwords or provide credentials in chat. Do not record credential entry.
4. Run --check again. Verify both roles exist and exactly one Administrator
   is assigned. If an error occurs, check current state rather than blindly
   retrying. A network interruption around commit can make the outcome uncertain.
5. Sign in on the deployed site as the Administrator, verify the admin dashboard
   and user management. Register ordinary disposable demo accounts through the
   website and grant Organizer using the existing Administrator page. Log out
   and back in as each Organizer to refresh role claims. Participants are
   ordinary authenticated accounts; no Participant role is required by CEMS.
6. Record only nonsecret evidence in the release documentation. Remove temporary
   SQL access and retire any temporary bootstrap principal according to approval.
   The website itself remains in Production.

## Source control

The bootstrap project is included in CampusEvents.slnx and is compiled
during the CI Release build.

Final local verification: all three projects built successfully,
79 tests passed, and no vulnerable packages were reported.

Never commit binaries, secrets, passwords, real participant data,
database files or generated artifacts.