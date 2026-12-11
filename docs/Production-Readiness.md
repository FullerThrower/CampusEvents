# CEMS — Production Readiness

Working review: 2026-12-10. Repository application is CampusEvents (existing .NET 10 solution; the supplied test project targets net10.0). Production host, policy owners and final deployment configuration have not been confirmed. Do not record secrets or actual participant information here. Owners below are responsibilities to be assigned, not claims of institutional approval.

## Operational controls

| Control ID | Owner / responsible follow-up | Environment and artifact | Check / observation | Status | Decision or next action |
| --- | --- | --- | --- | --- | --- |
| OPS-ACCOUNT | Application maintainer | Program.cs, AccountController.cs | Source changes: account-post fixed-window policy, 5 POSTs/minute per path and remote IP, no queue; HTTP 429 with generic response and Retry-After when available. Login retains lockoutOnFailure: false. | NOT VERIFIED | Execute allowed, rejected and replenished requests with valid anti-forgery tokens; verify denied create does not persist a user; repeat login/logout. Review shared-NAT, route aliases, trusted proxy, multi-instance enforcement and production limits. |
| OPS-HTTP-LOG | Application maintainer / host operator | Program.cs and restricted logging category | Source: method, path, response status, duration; combined log; middleware before exception handler. E9/E9d observed entries for 200, 302, 400, 500; focused 429 and redaction pending. | NOT VERIFIED | Merge category Information in Development and isolated test host; capture HTTP 429 and check exclusion of sensitive data; final sink verification remains pending. |
| OPS-HTTP-LOG-HOST | Host operator / privacy owner | Production sink | Host, access and retention undecided. | BLOCKED—HOST NOT SPECIFIED | Approve provider/sink, access, retention, redaction and storage. Request path may include IDs; keep logs restricted. |
| OPS-SQL | Deployment operator / DBA | Runtime and migration identities | No production principal provisioned or tested in supplied evidence. | BLOCKED—HOST NOT SPECIFIED | Separate identities and test permitted runtime queries/writes with restricted account. |
| OPS-RECOVERY | Backup operator / DBA | Isolated SQL recovery | No recovery rehearsal supplied. | NOT VERIFIED | Approve recovery target and verify restore using isolated data. |
| OPS-KEYS | Deployment operator / key custodian | Data Protection and Identity cookies | Local key persistence and production cookie/key-ring policy not demonstrated. | BLOCKED—POLICY UNDECIDED | Define key storage, encryption, access, sharing, backups and rotation; review cookie security and restart behavior. |
| OPS-NETWORK | Infrastructure operator | Production TLS, proxy and SQL network | Host configuration not known. | BLOCKED—HOST NOT SPECIFIED | Restrict ports and SQL access; configure only trusted forwarding sources; verify TLS and HSTS. |
| OPS-STATIC | Application maintainer / host operator | Program.cs, release asset inspection | MapStaticAssets and WithStaticAssets present; inherited UseStaticFiles also present. | NOT VERIFIED | Determine whether additional file-serving is required and inspect actual published URLs, cache and compression; no measured optimization claimed. |
| OPS-TIME | Application/policy owner | Application wall-clock time and DST | Existing TimeProvider local-time convention; approved zone/DST rule not supplied. | BLOCKED—POLICY UNDECIDED | Obtain approved zone and policy; validate configuration, test boundaries and different host zone. |
| OPS-DATA | Data/privacy and security owners | Data inventory, security-event metadata | Inventory prepared below; capture/redaction checks not executed. | NOT VERIFIED | Approve disclosure, retention, restricted sink/access; implement and test bounded security events. |
| OPS-DEPS | Application maintainer | SDK, NuGet graph and release inputs | 2026-12-10 solution audit completed; three distinct advisories affect Pkcs and ASP.NET Core Identity packages. E9 Release publish still reports Pkcs 10.0.0 NU1902/NU1903. See audit below. | NOT VERIFIED | Apply reviewed .NET 10 patch updates, update runtime, restore/build/retest and re-audit. Approve release inventory and SHA-256. |

## Configuration and environment inventory

| Configuration / asset | Development source / known state | Production owner or source | Required review |
| --- | --- | --- | --- |
| ConnectionStrings:DefaultConnection | Read through configuration; local LocalDB observed earlier; exact secret source not inspected. | Hosting protected configuration / managed identity | Correct target, encrypted transport, least privilege. |
| SeedAccounts:* | Program.cs gates DbInitializer and IdentitySeedData to Development. | No Development seed credentials deployed | Inspect user secrets and tracked configuration without copying values. |
| ASPNETCORE_ENVIRONMENT | Local launch profile; earlier test environment Testing | Host deployment operator | Verify environment and generic error handling. |
| Application time zone | TimeProvider.System; earlier tests use UTC−04 fixed clock | Application/policy owner | Approve production zone and DST semantics; verify actual host. |
| Identity application cookie | Existing Identity setup and login/access-denied paths | Application/deployment owner | HTTPS-only, HttpOnly, SameSite, expiration/renewal, restart tests. |
| ASP.NET Core Data Protection key ring | Local profile behavior not inspected | Key custodian | Persistent protected storage, encryption, backup, multiserver sharing, rotation. |
| Proxy, TLS, ports, SQL access | Local development host | Infrastructure operator | Trusted proxies only, encrypted external transport, restricted SQL access. |
| Host process identity | Local developer | Host operator | Limit files, sockets, key ring, logs and process privileges. |

## Privilege separation matrix

| Authority | CEMS responsibility | Privileges that belong elsewhere |
| --- | --- | --- |
| Application runtime SQL principal | Normal EF Core/Identity reads and writes | Server admin, migration, unrestricted db_owner, sa |
| Migration/deployment SQL principal | Approved reviewed migrations | Everyday request processing |
| SQL Server DBA | SQL instance, accounts, backup/restore | Automatic runtime identity |
| Identity/security authority | Privileged account provisioning and role governance | Automatic equivalence with Organizer or Administrator |
| Data/privacy owner | Registration access, retention, disclosure, incident decisions | Authority just from knowing a DB credential |

Proposed boundaries require host approval and actual least-privilege tests. CEMS Administrator is an application role, not a SQL Server server role. Never put a real sa password, recovery key or SQL credential in this document.

## Source review: authorization and query scope

| Operation | Available source observation | Remaining verification |
| --- | --- | --- |
| Login/Register | Both POST actions retain AllowAnonymous and ValidateAntiForgeryToken; account-post applied; GETs unchanged; Login/Register views generate anti-forgery tokens and have labels/autocomplete. Logout retains authorized POST/token. | Isolated limiter/recovery and unchanged database check. |
| Public catalog | EventsController.Index filters Published and future before CountAsync; search and Category predicates compose in SQL; allowed 10/25/50, invalid explicit size 400, safe offset, normalized page, ordered StartDateTime then Id, bounded Skip/Take before ToListAsync. | Inspect actual generated SQL and browser navigation/filter links. |
| Details | Published/Cancelled lookup with Category/Organizer includes; count and current-user registration scoped by Event/user. | Check availability, draft 404, cancelled UI in browser. |
| Organizer | Manage scopes by current OrganizerId; mutating actions have Organizer role and anti-forgery attributes. Registrations GET requires Organizer plus owner or Administrator and projects participant records only after authorized Event lookup. | Manual role matrix (including Administrator-only denial and dual-role exception); concurrency coordination in subsequent lesson step. |
| Participant Registration / cancellation | Prior Lesson 07 automated suite passed; current service/controller source not supplied here. | Review current source, POST/token and owned cancellation. |
| Administrator Event/role/category operations | Prior Lesson 08 suite passed 79/79; current Administrator controller/view files not supplied for this review. | Inspect current sources, all-status/all-owner bounded paging, page retention, role-only scope and data protection. |

Lessons 06–08 runs remain historical. E9 local cumulative tests passed 79/79 in 274.7 s; Release publish succeeded with two Pkcs warnings. No post-remediation run or clean audit has been supplied.

## Pending execution evidence

| Scenario | Expected | Observed |
| --- | --- | --- |
| Valid allowed account POST | Normal inherited form response | NOT EXECUTED |
| Sixth same-partition account POST inside one minute | HTTP 429, generic retry message, Retry-After when available | NOT EXECUTED |
| Request after replenishment | Normal inherited form response | NOT EXECUTED |
| Rate-rejected account creation | No new ApplicationUser row | NOT EXECUTED |
| Normal GET, 429, handled 500 | Logged method/path/status/duration; tested secrets absent | PARTIAL: normal GET and 302/400/500 entries observed; 429 and dedicated redaction pending |
| Cookie/host/network and database permissions | Approved least-privilege configuration | NOT EXECUTED |

## Credential and key lifecycle

Deployment and security owners must define creation, access, rotation, revocation and incident recovery for runtime/migration credentials and data-protection keys. Production sink access/retention and hosting decisions remain pending. Keep secret values out of Git, screenshots and logs. Review tracked files, ignored files and history separately without displaying values. Establish source commit, execution dates, environment, responsible owner and sanitized outcomes before marking controls verified.


## Dependency audit — 2026-12-10

- Evidence: developer-supplied command output from the CampusEvents solution root, Windows x64.
- SDK: 11.0.100; application and tests target net10.0. Observed ASP.NET Core and .NET runtimes include 10.0.15 and 11.0.0. Later observed HEAD: 4c5de2fac13937f98c1c0aba27d1201b0f5a41c5; no evidence of clean tree at build/publish.
- NuGet sources reported: https://api.nuget.org/v3/index.json and the local Visual Studio SDK NuGetPackages folder.
- The direct and transitive package lists and vulnerable-package solution audit completed successfully; restore/build emitted NU1902 and NU1903. A successful build does not establish dependency security.

Commands executed:

```cmd
dotnet --info
dotnet package list --project .\src\CampusEvents\CampusEvents.csproj --include-transitive
dotnet package list --project .	ests\CampusEvents.Tests\CampusEvents.Tests.csproj --include-transitive
dotnet package list --project .\src\CampusEvents\CampusEvents.csproj --vulnerable --include-transitive
dotnet package list --project .\CampusEvents.slnx --vulnerable --include-transitive
```

| Observed package | Scope | Resolved | Severity | Advisory | Minimum patched .NET 10 package |
| --- | --- | --- | --- | --- | --- |
| System.Security.Cryptography.Pkcs | Direct in application and tests | 10.0.0 | High | [GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx) | 10.0.13 |
| System.Security.Cryptography.Pkcs | Direct in application and tests | 10.0.0 | Moderate | [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7) | 10.0.13 |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | Direct in application; transitive in tests | 10.0.0 | Moderate | [GHSA-47j5-f64q-w7xc](https://github.com/advisories/GHSA-47j5-f64q-w7xc) | 10.0.16 |
| Microsoft.Extensions.Identity.Core | Transitive in tests | 10.0.0 | Moderate | [GHSA-47j5-f64q-w7xc](https://github.com/advisories/GHSA-47j5-f64q-w7xc) | 10.0.16 |

Application direct EF Core Design and SqlServer references currently resolve to 10.0.13. Identity.EntityFrameworkCore 10.0.16 requires EF Core Relational and Identity Stores 10.0.16 or later, per [NuGet package metadata](https://www.nuget.org/packages/Microsoft.AspNetCore.Identity.EntityFrameworkCore/10.0.16).

Decision (planned, not applied): update the existing application Identity.EntityFrameworkCore, EF Core Design, EF Core SqlServer and Pkcs references to 10.0.16; update the tests' direct Pkcs reference to 10.0.16. Review MVC testing patch alignment and verify that the transitive Identity.Core resolves to a patched version. Keep the net10.0 target. Install the patched ASP.NET Core/.NET 10 runtime (10.0.16 or newer supported .NET 10 patch) on the execution and deployment hosts; the observed 10.0.15 runtime is below the Identity advisory fix. Check installed EF tool version against EF Core patch family.

Verification pending: confirm clean reviewed source revision and artifact-to-commit linkage, inspect the project-file diff, restore/build, run focused authentication and Organizer/Participant/Admin tests then the cumulative suite, rerun both package graphs and solution vulnerability audit, check runtime versions, and record actual outcomes. Investigate any remaining warnings; do not suppress them or mark OPS-DEPS VERIFIED based solely on the initial audit. Record a reviewed release-input inventory and SHA-256 when the release artifact exists. No exception to remediation has been approved.

## Data exposure, retention and bounded security events

No institutional retention period or data owner approval has been supplied. Responsibilities listed below are proposed and require assignment.

| Data/association | Purpose and authorized audience | Storage/exposure surfaces | Responsible owner / decision |
| --- | --- | --- | --- |
| ApplicationUser.DisplayName and Email | Account display/identity; account holder, permitted Organizer roster, relevant Administrator user management | Identity SQL rows, rendered account/roster/admin views, backups, test fixtures and screenshots; never raw values in security logs | Data/privacy owner: retention/disclosure pending |
| Identity roles and sign-in state | Authorization and account governance; server and authorized role administrators | Identity role tables, protected cookies, admin views, restricted logs, backups | Identity/security owner: session/role review and log retention pending |
| Event.OrganizerId | Ownership decisions; server and approved management workflows | Event SQL rows, authorized queries, backup and diagnostics identifiers | Application/data owner: retention and disclosure pending |
| Registration user–Event association and CreatedAt | Current capacity and My Registrations; owner, authorized roster audience | Registration SQL rows, own registration/authorized roster views, backups and sanitized tests | Data owner: post-Event retention/deletion undecided; no hidden history added |
| Organizer role grant/removal and Admin cancellation | Privilege governance; authorized administrators and incident reviewers | Restricted structured audit sink, approval and incident record | Security owner: review, access, tamper resistance and retention pending |
| Backups, diagnostic exports and student verification evidence | Recovery and verification; designated operators/reviewers | Protected backup location, approved log sink and sanitized evidence | DBA/security/privacy owner: encryption, access, disposal pending |

Organizer roster access remains owner-scoped for ordinary Organizers; dual-role Organizer/Administrator access may include foreign Events. Administrator-only access to the roster endpoint is denied. Security-event proposal: occurred_at_utc, actor_user_id, action, target_type, target_id, outcome, request_or_trace_id. Use server-resolved actor IDs; no roster, email, password, cookie, token, or connection detail. Log successful privilege changes only after successful persistence; log denied foreign-roster access with a bounded denial category, not raw account or participant details. IDs themselves require restricted access. No new security-event capture or negative-disclosure test has been evidenced.

## Application time and operational decision

The current project uses TimeProvider.GetLocalNow().DateTime and datetime2 wall-clock schedules. Approved application zone/DST handling is missing: BLOCKED—POLICY UNDECIDED. Do not infer approval from the developer's location or from fixed UTC−04 tests. On approval, validate a configured zone at startup, use the injected UTC clock converted to the zone, document ambiguous/invalid DST inputs, test exact start and differing host zone, and use UTC for security events.

## Final readiness decision

| Control | Responsible owner | Evidence / outstanding action |
| --- | --- | --- |
| Account abuse and request diagnostics | Application maintainer / host operator | Source prepared; tests, log capture and retention approval pending |
| Runtime/migration SQL privileges | Host operator / DBA | Privilege matrix; approval and scoped execution pending |
| Authentication sessions and key ring | Host security owner | Host config, restart, recovery and custody pending |
| Participant data and security events | Data/privacy owner | Inventory above; negative disclosure test, logging and policy pending |
| Database recovery | DBA/backup operator | Recovery procedure; approved RPO/RTO and actual rehearsal pending |
| Incident response | Security/operations owner | Playbook; owner and tabletop/incident exercise pending |
| Dependencies and release artifact | Application maintainer | Local test, archive and SHA-256 observed; post-update test/audit and replacement artifact pending |

See Operations-SOP.md and Recovery-and-Incident-Response.md. Release promotion is NO-GO until required gates and owner approvals are demonstrated. No host deployment is approved by this record.

## E9 local execution evidence — 2026-12-10

Source: developer-supplied terminal excerpt (Pasted text(9).txt), Testing host, net10.0. Test summary: total 79, passed 79, failed 0, skipped 0; 274.7 s. Test command reports Build succeeded. Release publish (Release, --no-build) reports succeeded in 0.3 s with NU1902 and NU1903 for System.Security.Cryptography.Pkcs 10.0.0. Local archive artifacts/CampusEvents-Release.tar hash reported by CertUtil: 77601a3148a695cb39d115f1a7ad7471c044fb4791291f7f378df2bde121189e. The exact artifact source revision and archive bytes are not independently established; digest is reported, not independently recomputed.

SQL trace shows parameterized Event-row UPDLOCK/HOLDLOCK and catalog OFFSET/FETCH. This supports source coordination and query composition but does not establish an observed competing lock order, complete accessibility, privacy, or performance verification. HTTP log entries show Method, PathBase, Path, StatusCode, Duration; observed 200, 302 and 400. Dedicated 429/500 and redaction tests remain pending.

Release decision: NO-GO for deployment. Resolve the previously identified advisories using compatible patches, verify runtime versions, rerun restore/Release build/tests and solution vulnerability audit, generate a new archive + checksum, record source commit and CI evidence. Do not substitute the historical digest for the patched artifact.

## E9b — repeated vulnerability audit and Git revision (2026-12-10)

Developer reported `dotnet package list --project .\CampusEvents.slnx --vulnerable --include-transitive` and `git rev-parse HEAD`. Restore/build completed with four NU1902/NU1903 warnings. NuGet sources: NuGet.org and local Visual Studio SDK packages. Findings remain: System.Security.Cryptography.Pkcs 10.0.0 (direct in both projects; GHSA-846f-f764-76mx high, GHSA-2fmv-rv2c-59x7 moderate); Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.0 (direct application, transitive tests) and Microsoft.Extensions.Identity.Core 10.0.0 (transitive tests), both GHSA-47j5-f64q-w7xc moderate. Observed HEAD: `4c5de2fac13937f98c1c0aba27d1201b0f5a41c5`. The output establishes HEAD at audit time, not that the earlier archive was built from a clean tree at that commit. Security remediation and a new audit, test run, Release artifact/digest, clean reviewed revision and CI evidence are required. No new manual error-boundary, browser, timing, or deployment evidence was supplied.


## E9c — production-safe unexpected-error observation (2026-12-10)

Local, isolated run configured with Production environment and disposable LocalDB target CemsL9Err. Initially GET /Home/Index returned HTTP 200 because the temporary code had not been saved. After saving the deliberately throwing Index action, browser Network evidence showed GET /Home/Index, HTTP 500 Internal Server Error, the neutral heading “Something went wrong,” generic retry message, Return to Events link and correlation reference. Response headers showed no-cache/no-store. No exception text, stack trace, database credentials or internal filesystem paths appeared in the visible error page. This verifies the observed local error response only; it does not by itself verify the logging sink, complete response-body redaction or production deployment. The screenshot includes a request cookie, so retain only a cropped/redacted version as evidence. Cleanup (restore original Index, clear temporary environment variables, rebuild, confirm HTTP 200 and inspect diff) remains pending.

## E9d — Production fault logging and Development restoration (2026-12-10)

Sources: supplied terminal transcripts Pasted text(10).txt and Pasted text (2)(2).txt, with E9c browser evidence. The deliberately thrown InvalidOperationException was recorded by the local server in Production. The combined HTTP request log recorded GET /Home/Index, status 500, duration 114.0605 ms. The browser showed only the generic error response and reference, as recorded in E9c. This verifies the observed fault response and server-side diagnostics, not production sink permissions or exhaustive sensitive-data redaction.

After stopping the isolated run, the transcript shows clearing ASPNETCORE_ENVIRONMENT, DOTNET_ENVIRONMENT and ConnectionStrings__DefaultConnection, and a successful solution build (2.5 s). A subsequent normal launch using the https profile reported Development and listened on https://localhost:7205 and http://localhost:5218. Observed normal requests: Home 200, Events 200 (107.3811 ms server-side), Privacy 200 (10.9769 ms server-side), and HTTP-to-HTTPS 307. Normal operation was restored. Source cleanup is supported by successful Home requests; the supplied git diff was paginated/truncated, so a final unpaginated diff inspection and confirmation that the temporary throw is absent are outstanding.

E9c cleanup status is superseded by these observations. A 429 request and dedicated log redaction checks remain unverified. These isolated local timings are not the prescribed repeatable performance test. The successful build is not a substitute for a fresh explicit vulnerable-package audit, regression run or release verification of the final revision.

### Production Administrator Bootstrap

Status: BLOCKED — Course approval pending.

The application is successfully deployed to Azure App
Service and connected to Azure SQL Database.

Public catalog access, account registration, login,
logout, Participant access, and elevated authorization
restrictions were verified successfully.

The Development-only Identity seeder remains disabled
in Production. No elevated Identity roles or initial
Administrator account currently exist.

An approved production Administrator bootstrap procedure
is required before completing Organizer and Administrator
acceptance tests.
See the Lesson 10 traceability record for the latest successful Azure deployment, dependency audit and regression evidence.
