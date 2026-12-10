# Lesson 09 — Hardening, regression testing and release engineering

Working record, 2026-12-10. Preserve Lessons 00–08 as historical evidence. Lesson 09 local test and publish output was supplied; later observed HEAD is 4c5de2fac13937f98c1c0aba27d1201b0f5a41c5; exact artifact source linkage remains pending.

| Area | Expected verification | Status |
| --- | --- | --- |
| Generic non-Development error | HTTP 500 generic page, no exception details; restricted logs | E9c/E9d: local HTTP 500, generic page and server diagnostics VERIFIED; Development restored; final source diff pending |
| Account limiter | Valid-token allowed, 429, rejected create persists no user, replenishment, partition separation | NOT EXECUTED |
| Request diagnostics | GET/429/500 bounded metadata; no supplied secret/roster values | PARTIAL — GET/200, POST/302, GET/400 and GET/500 observed; 429 and dedicated redaction assertions pending |
| Registration and lifecycle locking | Shared Event-row lock; each writer reevaluates authoritative persisted state | 79/79 cumulative tests passed; parameterized UPDLOCK/HOLDLOCK SQL observed; forced interleavings pending |
| Application time | Exact start boundaries and alternate host zone, DST policy | BLOCKED—POLICY UNDECIDED |
| Security events / data exposure | Bounded actor/action/target/outcome/UTC/trace fields, denied disclosure test | NOT EXECUTED; code and policy review pending |
| Dependency audit | Both project graphs, advisory results, patched versions and clean rerun | Repeat audit confirms unresolved Pkcs and Identity 10.0.0 advisories; remediation/re-audit pending |
| Recovery and response | Approved isolated restore or tabletop; RPO/RTO | NOT EXECUTED |
| CI / release | Passing suite, failing-test gate, commit, archive, SHA-256 | Local publish/archive/digest observed; CI NOT EXECUTED; approval blocked by dependency warnings |
| Browser and accessibility | Actor workflows, keyboard, labels, visible focus, two browser/viewport contexts | NOT EXECUTED |
| Performance | Browse and Details separately, approved scale and repeated elapsed times | NOT EXECUTED |
| Persistence | Compare Event and Registration rows across refresh/restart | NOT EXECUTED |
| Live deployment | Host, migrations, role workflows, persistence and approved controls | PENDING — LESSON 10 |

## Ordered concurrency record

Each pair needs both observed lock orders, a bounded timeout, separate connections/scopes, fixed time, and a fresh database read. A simple Task.WhenAll does not prove a specific order. If blocking cannot be observed, mark INCONCLUSIVE. Always release/roll back in finally.

| Pair | First order | Reverse order | Persisted invariant |
| --- | --- | --- | --- |
| Edit start / Publish | NOT EXECUTED | NOT EXECUTED | Only an eligible current Draft may publish |
| Edit start / Organizer Cancel | NOT EXECUTED | NOT EXECUTED | Current future Published only; owner retained |
| Edit start / Admin CancelEvent | NOT EXECUTED | NOT EXECUTED | Admin-only; current eligibility and paging retained |
| Edit start / Participant Cancel | NOT EXECUTED | NOT EXECUTED | Owned current Registration, future Event; refusal retains row |
| Register / lifecycle cancellation | NOT EXECUTED | NOT EXECUTED | Future Published at locked decision; uniqueness and capacity retained |

Record test database identity (sanitized), clock, gate/hook, observed blocked/released state, both outcomes and fresh persisted rows. Preserve separate historical final-seat automated and manual SQL lock-gate evidence.

## Execution record (fill from actual output)

| Item | Observed |
| --- | --- |
| Revision and date | 2026-12-10; observed HEAD 4c5de2fac13937f98c1c0aba27d1201b0f5a41c5; clean tree and exact artifact revision unverified |
| SDK/runtime/EF tool | See Production-Readiness; current inventory pending |
| Build and discovered/executed cases | Test command reports Build succeeded; 79 executed, separate discovery count not supplied |
| Passed / failed / skipped / duration | 79 / 0 / 0; 274.7 s |
| Browser versions, widths and actor outcomes | NOT EXECUTED |
| Event/Registration dataset and repeated browse timings | NOT EXECUTED |
| Details URL and repeated timings | NOT EXECUTED |
| CI URL and test artifact | NOT EXECUTED |
| Release archive / SHA-256 / commit | artifacts/CampusEvents-Release.tar; 77601a3148a695cb39d115f1a7ad7471c044fb4791291f7f378df2bde121189e; artifact revision unverified; repeat audit still reports vulnerabilities |
| Manual evidence / next action / owner | Pending |

See [Project1 Traceability](Project1-Traceability.md) and [Production Readiness](Production-Readiness.md).

## Evidence E9 — supplied terminal output, 2026-12-10

Source: Pasted text(9).txt. xUnit finished CampusEvents.Tests, net10.0, total 79, passed 79, failed 0, skipped 0, duration 274.7 seconds. SQL command excerpt includes parameterized Event-row UPDLOCK/HOLDLOCK query; public catalog SQL includes status/start filtering, deterministic order and OFFSET/FETCH. HTTP logging excerpt shows Method, PathBase, Path, StatusCode and Duration for 200/302/400 responses. Neither a 429 nor a handled 500 is shown. No explicit forced-lock order or negative-disclosure assertions were supplied. Release publish succeeded with 2 Pkcs vulnerability warnings; archive hash reported by CertUtil. The binary and commit were not independently verified. No clean audit, successful CI, deployment or production acceptance is claimed.

## E9b — repeated vulnerability audit and Git revision (2026-12-10)

Developer reported `dotnet package list --project .\CampusEvents.slnx --vulnerable --include-transitive` and `git rev-parse HEAD`. Restore/build completed with four NU1902/NU1903 warnings. NuGet sources: NuGet.org and local Visual Studio SDK packages. Findings remain: System.Security.Cryptography.Pkcs 10.0.0 (direct in both projects; GHSA-846f-f764-76mx high, GHSA-2fmv-rv2c-59x7 moderate); Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.0 (direct application, transitive tests) and Microsoft.Extensions.Identity.Core 10.0.0 (transitive tests), both GHSA-47j5-f64q-w7xc moderate. Observed HEAD: `4c5de2fac13937f98c1c0aba27d1201b0f5a41c5`. The output establishes HEAD at audit time, not that the earlier archive was built from a clean tree at that commit. Security remediation and a new audit, test run, Release artifact/digest, clean reviewed revision and CI evidence are required. No new manual error-boundary, browser, timing, or deployment evidence was supplied.

## Manual verification worksheet — next Lesson 09 checks

| Check | Observation to record | Result |
| --- | --- | --- |
| Unexpected error | Disposable local database, Production environment, GET HTTP 500, neutral heading and link, no visible exception detail | E9c/E9d observed; environment cleared, build and normal Development requests verified; final source diff pending |
| Expected refusal | AccessDenied and invalid form responses separately, unchanged persisted rows | NOT EXECUTED |
| Pagination | Selected category/search/page size 25, current/total, preserved criteria, keyboard focus, Last/Previous | NOT EXECUTED |
| Desktop browser 1 | Browser/version, actor, scenario, viewport, feedback, keyboard | Pending |
| Desktop browser 2 | Browser/version, actor, scenario, viewport, feedback, keyboard | Pending |
| Narrow viewport | Width, horizontal scroll, reachable required actions | Pending |
| Performance | Approved database counts, user condition/tool/version, warm-up; repeated browse and Details durations separately; approximate 2-second target | NOT EXECUTED |


## E9c — production-safe unexpected-error observation (2026-12-10)

Local, isolated run configured with Production environment and disposable LocalDB target CemsL9Err. Initially GET /Home/Index returned HTTP 200 because the temporary code had not been saved. After saving the deliberately throwing Index action, browser Network evidence showed GET /Home/Index, HTTP 500 Internal Server Error, the neutral heading “Something went wrong,” generic retry message, Return to Events link and correlation reference. Response headers showed no-cache/no-store. No exception text, stack trace, database credentials or internal filesystem paths appeared in the visible error page. This verifies the observed local error response only; it does not by itself verify the logging sink, complete response-body redaction or production deployment. The screenshot includes a request cookie, so retain only a cropped/redacted version as evidence. Cleanup (restore original Index, clear temporary environment variables, rebuild, confirm HTTP 200 and inspect diff) remains pending.

## E9d — Production fault logging and Development restoration (2026-12-10)

Sources: supplied terminal transcripts Pasted text(10).txt and Pasted text (2)(2).txt, with E9c browser evidence. The deliberately thrown InvalidOperationException was recorded by the local server in Production. The combined HTTP request log recorded GET /Home/Index, status 500, duration 114.0605 ms. The browser showed only the generic error response and reference, as recorded in E9c. This verifies the observed fault response and server-side diagnostics, not production sink permissions or exhaustive sensitive-data redaction.

After stopping the isolated run, the transcript shows clearing ASPNETCORE_ENVIRONMENT, DOTNET_ENVIRONMENT and ConnectionStrings__DefaultConnection, and a successful solution build (2.5 s). A subsequent normal launch using the https profile reported Development and listened on https://localhost:7205 and http://localhost:5218. Observed normal requests: Home 200, Events 200 (107.3811 ms server-side), Privacy 200 (10.9769 ms server-side), and HTTP-to-HTTPS 307. Normal operation was restored. Source cleanup is supported by successful Home requests; the supplied git diff was paginated/truncated, so a final unpaginated diff inspection and confirmation that the temporary throw is absent are outstanding.

E9c cleanup status is superseded by these observations. A 429 request and dedicated log redaction checks remain unverified. These isolated local timings are not the prescribed repeatable performance test. The successful build is not a substitute for a fresh explicit vulnerable-package audit, regression run or release verification of the final revision.
