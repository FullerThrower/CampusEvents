# Campus Events Management System — Project 1 traceability

Reconstructed on 2026-12-10 from the course SRS v1.4.0 and retained project evidence. The approved SRS is unchanged.

## Lesson records

- [Lesson 00](docs/lesson-00-traceability.md)
- [Lesson 01](docs/lesson-01-traceability.md)
- [Lesson 02](docs/lesson-02-traceability.md)
- [Lesson 03](docs/lesson-03-traceability.md)
- [Lesson 04](docs/lesson-04-traceability.md)
- [Lesson 05](docs/lesson-05-traceability.md)
- [Lesson 06](docs/lesson-06-traceability.md)
- [Lesson 07](docs/lesson-07-traceability.md)
- [Lesson 08](docs/lesson-08-traceability.md)
- [Lesson 09](docs/lesson-09-traceability.md)

## Cumulative regression results

| Evidence | Date shared (Puerto Rico) | Total | Passed | Failed | Skipped |
| --- | --- | ---: | ---: | ---: | ---: |
| E6 | 2026-12-08 | 51 | 51 | 0 | 0 |
| E7 | 2026-12-08 | 64 | 64 | 0 | 0 |
| E8 initial | 2026-12-09 | 79 | 74 | 5 | 0 |
| E8 targeted rerun | 2026-12-09 | 6 | 6 | 0 | 0 |
| E8 final | 2026-12-09 | 79 | 79 | 0 | 0 |
| E9 local | 2026-12-10 | 79 | 79 | 0 | 0 |

The initial E8 failure was caused by a missing Admin Events Razor view; after it was created, the targeted and complete reruns passed. Subsequent layout issue was reported separately; E9 now records a passing cumulative run, but manual layout observation remains pending. See lesson records for requirements and pending manual observations. Do not claim final project acceptance based solely on the passing suite.


## Lesson 09 — final acceptance review

Review date: 2026-12-10. The Lesson 09 source files and deployment documentation have been prepared. E9 records a passing local cumulative test run and Release archive digest; Later HEAD 4c5de2fac13937f98c1c0aba27d1201b0f5a41c5 was reported; artifact-to-commit linkage, CI output and live host remain pending. The existing Lesson 1–8 evidence remains historical. The following acceptance matrix reproduces the required coverage; each status is provisional until actual evidence is recorded.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001, FR-SRH-001–FR-SRH-009, AC-001 | Public EventsController, EventSearchViewModel, Index/Details Razor, SQL query | E9 cumulative tests passed; SQL paging observed; manual and deployed checks pending | PARTIAL | Reconcile existing observed tests and live browse evidence; do not replace paging with fixed ten rows. |
| UC-002, FR-ACC-001–FR-ACC-007, AC-002 | Identity controllers, login/registration/Logout, cookie configuration | E9 cumulative tests passed; login redirect observed; deployed login pending | PARTIAL | Use generic invalid-login messages and local return behavior. |
| UC-005, FR-EVT-001–FR-EVT-011, BR-EVT-001–BR-EVT-010, AC-003 | Event forms, owner-scoped actions, lifecycle transitions | Inherited lifecycle tests; local browser scenarios: NOT EXECUTED; deployment deferred to Lesson 10 | PARTIAL | Preserve eligible Edit, Publish, Cancel, Draft delete, and time rules. |
| UC-003, UC-004, FR-REG-001–FR-REG-008, AC-004 | Registration service/controller, My Registrations | Inherited service/HTTP tests; final refresh and live test: NOT EXECUTED | PARTIAL | Includes duplicate, status, start-time, and cancellation refusal. |
| BR-REG-002–BR-REG-004, BR-EVT-009, BR-CAT-001–BR-CAT-002, AC-005 | SQL Server constraints, Registration transaction, Category migration and guard | E9 cumulative tests passed; separate forced-contention observation pending | PARTIAL | Record separate forced-contention evidence if performed. |
| UC-006, FR-REG-009, FR-REG-010, AC-006 | Organizer Registration view and authorized Event-first query | Owner/foreign/dual-role HTTP test; final browser checks: NOT EXECUTED | PARTIAL | Explicit SRS dual-role exception. |
| UC-007, UC-008, FR-ADM-001–FR-ADM-007, AC-007 | Administrator Events, user-role, and Category modules | Existing admin tests; local checks: NOT EXECUTED; deployed checks deferred to Lesson 10 | PARTIAL | Confirm case-insensitive uniqueness, role refresh, owner retained. |
| NFR-REL-001, AC-008 | EF Core persisted state and migration history | Refresh/restart or approved redeploy persistence: NOT EXECUTED | PARTIAL | Record the database-backed result across refresh or approved restart. |
| SRS §11, NFR-SEC-005, AC-009 | Controlled form/business/authorization responses; shared Error view/handler | E9c/E9d local Production fault returned generic HTTP 500; server logged fault, normal Development restored; final source diff and remaining negative checks pending | PARTIAL | Separate expected refusals from unexpected exceptions. |
| AC-010 | tests/CampusEvents.Tests/ cumulative critical tests | E9: 79 executed, 79 passed, 0 failed/skipped (274.7 s) | VERIFIED FOR OBSERVED LOCAL SUITE | Actual execution mandatory; include capacity and authorization-sensitive cases. |
| NFR-SEC-001 | Role and owner guards on protected endpoints | Direct HTTP and browser role/owner tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Enforce server role and ownership checks on every protected route. |
| NFR-SEC-002 | ASP.NET Core Identity password handling | Framework/config review and authentication tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | No plaintext password persistence. |
| NFR-SEC-003 | Anti-forgery form/tag-helper validation | Missing-token mutation tests/audit: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Check all applicable state-changing forms. |
| NFR-SEC-004 | User secrets, ignored local configuration, host-provided production settings | Repository and deployment secret review: NOT EXECUTED | PARTIAL | No credential values in source control/evidence. |
| NFR-PER-001 | Normal public browse/Details routes | Approved dataset up to 500 Events/2,000 Registrations; elapsed measurements: NOT EXECUTED | PARTIAL | Approximately two seconds under specified single-user conditions. |
| NFR-PER-002 | Database-composed filtered/paged public query | E9 SQL shows future Published filter, stable ordering and OFFSET/FETCH before materialization; source review also retained | PARTIAL | Page size 10/25/50, filtering before materialization. |
| NFR-USA-001–NFR-USA-004 | Role navigation, validation and operation feedback, confirmation forms | Actor/browser task matrix: NOT EXECUTED | PARTIAL | Observe actual usability and clear feedback. |
| NFR-ACC-001–NFR-ACC-003 | Semantic Razor labels/headings and paging controls | Markup + keyboard focus/operation checks: NOT EXECUTED | PARTIAL | Include public page state and keyboard pagination. |
| NFR-REL-002, NFR-REL-003 | Validation/authorization guards and transactional capacity | SQL/HTTP negative cases and final-seat evidence: NOT EXECUTED | PARTIAL | Rejected changes must be atomic; count must not exceed capacity. |
| NFR-COM-001, NFR-COM-002 | Razor responsive pages and project-owned CSS | Two browsers and mobile/laptop viewport check: NOT EXECUTED | PARTIAL | Record versions and widths. |
| AC-011 | Security, usability, accessibility, reliability, compatibility checks above | Final combined NFR results: NOT EXECUTED | PARTIAL | Mark this criterion met after the corresponding quality checks have been observed. |
| AC-012 | Release artifact and approved deployment | Local release archive and digest observed; dependency warnings remain; actual CI, live URL, migration, startup and smoke checks pending | PARTIAL | Complete deployed verification in Lesson 10. |
| AC-013 | Root README.md, repository layout and test/database instructions | README readability, commands/path review: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Validate actual prerequisites, TargetFramework, and setup steps. |

## Lesson 09 execution and evidence log

| Check | Actual result | Evidence / next action |
| --- | --- | --- |
| SDK and dependency audit | Repeat audit confirms same unresolved vulnerabilities in both projects | Production-Readiness.md; patched restore and audit pending |
| Compilation and cumulative tests | E9: build succeeded; 79 passed, 0 failed, 0 skipped, 274.7 s | Confirm source revision at execution and test discovery output |
| Controlled SQL last-seat lock gate | NOT EXECUTED in Lesson 09 | Preserve prior dated evidence if supplied; use a disposable database |
| Cross-workflow ordered lock tests | NOT EXECUTED | Run both orders of all five pairs; record holder, observed blocking, release and persisted outcome |
| Rate limiter, request logs, safe security events | PARTIAL — metadata entries for 200/302/400/500 observed | Test 429 and negative disclosure; security events pending |
| Local usability/accessibility and browser matrix | NOT EXECUTED | Record actor, browser/version, viewport and actual outcome |
| Performance (browse and Details) | NOT EXECUTED | Approved dataset/scale and repeat timing required |
| CI failure gate and successful CI run | NOT EXECUTED | Record workflow URL and test-result counts |
| Release archive and SHA-256 | Local artifacts/CampusEvents-Release.tar; 77601a3148a695cb39d115f1a7ad7471c044fb4791291f7f378df2bde121189e | Record commit and replace artifact/digest after security remediation |
| Local persistence | NOT EXECUTED in Lesson 09 | Compare data after refresh/restart |
| Production deployment and live acceptance | PENDING — LESSON 10 | Host, SQL identity and recovery approval required |

See [Production Readiness](docs/Production-Readiness.md), [Operations SOP](docs/Operations-SOP.md), [Recovery and Incident Response](docs/Recovery-and-Incident-Response.md), and [Lesson 09 verification record](docs/lesson-09-traceability.md).

## E9b — repeated vulnerability audit and Git revision (2026-12-10)

Developer reported `dotnet package list --project .\CampusEvents.slnx --vulnerable --include-transitive` and `git rev-parse HEAD`. Restore/build completed with four NU1902/NU1903 warnings. NuGet sources: NuGet.org and local Visual Studio SDK packages. Findings remain: System.Security.Cryptography.Pkcs 10.0.0 (direct in both projects; GHSA-846f-f764-76mx high, GHSA-2fmv-rv2c-59x7 moderate); Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.0 (direct application, transitive tests) and Microsoft.Extensions.Identity.Core 10.0.0 (transitive tests), both GHSA-47j5-f64q-w7xc moderate. Observed HEAD: `4c5de2fac13937f98c1c0aba27d1201b0f5a41c5`. The output establishes HEAD at audit time, not that the earlier archive was built from a clean tree at that commit. Security remediation and a new audit, test run, Release artifact/digest, clean reviewed revision and CI evidence are required. No new manual error-boundary, browser, timing, or deployment evidence was supplied.


## E9c — production-safe unexpected-error observation (2026-12-10)

Local, isolated run configured with Production environment and disposable LocalDB target CemsL9Err. Initially GET /Home/Index returned HTTP 200 because the temporary code had not been saved. After saving the deliberately throwing Index action, browser Network evidence showed GET /Home/Index, HTTP 500 Internal Server Error, the neutral heading “Something went wrong,” generic retry message, Return to Events link and correlation reference. Response headers showed no-cache/no-store. No exception text, stack trace, database credentials or internal filesystem paths appeared in the visible error page. This verifies the observed local error response only; it does not by itself verify the logging sink, complete response-body redaction or production deployment. The screenshot includes a request cookie, so retain only a cropped/redacted version as evidence. Cleanup (restore original Index, clear temporary environment variables, rebuild, confirm HTTP 200 and inspect diff) remains pending.

## E9d — Production fault logging and Development restoration (2026-12-10)

Sources: supplied terminal transcripts Pasted text(10).txt and Pasted text (2)(2).txt, with E9c browser evidence. The deliberately thrown InvalidOperationException was recorded by the local server in Production. The combined HTTP request log recorded GET /Home/Index, status 500, duration 114.0605 ms. The browser showed only the generic error response and reference, as recorded in E9c. This verifies the observed fault response and server-side diagnostics, not production sink permissions or exhaustive sensitive-data redaction.

After stopping the isolated run, the transcript shows clearing ASPNETCORE_ENVIRONMENT, DOTNET_ENVIRONMENT and ConnectionStrings__DefaultConnection, and a successful solution build (2.5 s). A subsequent normal launch using the https profile reported Development and listened on https://localhost:7205 and http://localhost:5218. Observed normal requests: Home 200, Events 200 (107.3811 ms server-side), Privacy 200 (10.9769 ms server-side), and HTTP-to-HTTPS 307. Normal operation was restored. Source cleanup is supported by successful Home requests; the supplied git diff was paginated/truncated, so a final unpaginated diff inspection and confirmation that the temporary throw is absent are outstanding.

E9c cleanup status is superseded by these observations. A 429 request and dedicated log redaction checks remain unverified. These isolated local timings are not the prescribed repeatable performance test. The successful build is not a substitute for a fresh explicit vulnerable-package audit, regression run or release verification of the final revision.
