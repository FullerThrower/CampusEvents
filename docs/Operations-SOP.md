# CEMS — Operations SOP

**Scope:** Lesson 09 prepares a tested release. Lesson 10 is the approved host deployment. No production migration or deployment is authorized by this document itself.

## Roles and approval

| Responsibility | Assigned owner |
| --- | --- |
| Change owner / release maintainer | Student application maintainer; named reviewer pending |
| Deployment operator / host owner | Pending host selection |
| Runtime database principal | Pending DBA approval; only normal application DML |
| Migration principal | Pending DBA approval; separate from runtime |
| Backup / recovery operator | Pending DBA assignment |
| Data/privacy and security owners | Pending institution approval |

## Repeatable change procedure

| Stage | Operator action | Required evidence / stop condition |
| --- | --- | --- |
| Approve | Review scope, PR, source revision, package audit, test results, artifact digest, deployment window and responsible operators. | Stop if reviewer, target or recovery authority is missing. |
| Preflight | Check current deployed version and database identity, migration history, connection configuration, runtime vs deployment privileges, runtime patch, TLS/proxy, cookie/key-ring protection, approved time zone and backup/recovery availability. | Verify server and database explicitly; do not log connection strings. Stop on unknown target, unapproved policy or failed gate. |
| Change | Use the approved migration identity to apply only reviewed migrations to the intended database; preserve migration and backup evidence. Promote the exact checked Release archive to the authorized host. | Do not use EnsureCreated, drop/recreate, ad hoc destructive SQL or unreviewed migrations. Stop on migration failure. |
| Verify | Start the app in Production with protected configuration; verify generic errors, HTTPS, startup logs, catalog/Details, authenticated roles, Register/Cancel, Organizer lifecycle, Administrator controls, database persisted rows and schema history. | Record results and trace IDs, never participant records or credentials in evidence. |
| Respond | Halt promotion when a gate or smoke test fails. Preserve logs, current release ID, database identity and migration state. Decide compatible binary rollback, corrected redeploy, isolated recovery or escalation. | DBA and release owner must agree on schema compatibility and recovery; never assume binary rollback restores data. |
| Close | Record approved result, operator, timestamps, artifact digest, test observations and unresolved issues. | Only mark verified after witnessed evidence. |

## Build and package (solution root, Windows CMD)

```cmd
git status --short
git rev-parse HEAD
dotnet restore .\CampusEvents.slnx
dotnet package list --project .\CampusEvents.slnx --vulnerable --include-transitive
dotnet build .\CampusEvents.slnx -c Release --no-restore
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release --no-build -o .\artifacts\CampusEvents-Release
tar -cf .\artifacts\CampusEvents-Release.tar -C .\artifacts\CampusEvents-Release .
certutil -hashfile .\artifacts\CampusEvents-Release.tar SHA256
```

Stop at any failure; review vulnerability findings and do not package an unapproved revision. Use a clean output directory specific to the revision to avoid stale files. Do not stage artifacts or database exports. Inspect tracked files with `git ls-files`; investigate potentially sensitive files without displaying their values.

CI: `.github/workflows/cems-ci.yml` is a reusable PR/manual/workflow-call gate. It must run actual LocalDB-backed tests. A failed test must prevent publishing and release upload; test TRX evidence can still upload. Verify this on a disposable feature branch, restore the deliberate test failure, and then record a successful run. Verify the digest of the downloaded inner Release ZIP (not the outer GitHub artifact wrapper). Host configuration is deferred.

## Release handoff record

| Item | Actual value |
| --- | --- |
| Release source commit / reviewed PR | HEAD observed: 4c5de2fac13937f98c1c0aba27d1201b0f5a41c5; working-tree cleanliness and artifact-to-commit linkage not verified; reviewed PR pending |
| CI URL and status | NOT EXECUTED |
| SDK/runtime and EF CLI | See Production-Readiness; refresh inventory |
| Regression counts / duration | 79 total, 79 passed, 0 failed, 0 skipped; 274.7 s (local developer output, 2026-12-10) |
| Artifact name and SHA-256 | Local artifacts/CampusEvents-Release.tar; SHA-256 reported: 77601a3148a695cb39d115f1a7ad7471c044fb4791291f7f378df2bde121189e |
| Host / target DB identity / migration history | PENDING — LESSON 10 |
| Approved configuration and secrets owner | PENDING — LESSON 10 |
| Backup point, RPO, RTO and restore authorization | BLOCKED—POLICY UNDECIDED |
| Change owner, reviewer, operator, approval and time | Pending |
| Smoke tests / persisted state | PENDING — LESSON 10 |
| Go/no-go decision | NO-GO — repeat audit reports vulnerable Pkcs and Identity 10.0.0; patch, re-audit, retest, regenerate artifact and obtain approvals |

For incident and rollback details see [Recovery and Incident Response](Recovery-and-Incident-Response.md). For operational evidence see [Production Readiness](Production-Readiness.md).

## Local Release observation — 2026-12-10

Developer-supplied terminal excerpt shows the full test summary succeeded, Release publish succeeded in 0.3 s with NU1902 and NU1903, TAR packaging completed, and CertUtil returned the digest above. The archive was not supplied for independent checksum verification, and artifact-to-commit linkage has not been demonstrated. This is local packaging evidence, not successful CI, an approved release, or proof of deployment. Retain the old digest as evidence only; a patched rebuilt package must receive a new digest.

## E9b — repeated vulnerability audit and Git revision (2026-12-10)

Developer reported `dotnet package list --project .\CampusEvents.slnx --vulnerable --include-transitive` and `git rev-parse HEAD`. Restore/build completed with four NU1902/NU1903 warnings. NuGet sources: NuGet.org and local Visual Studio SDK packages. Findings remain: System.Security.Cryptography.Pkcs 10.0.0 (direct in both projects; GHSA-846f-f764-76mx high, GHSA-2fmv-rv2c-59x7 moderate); Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.0 (direct application, transitive tests) and Microsoft.Extensions.Identity.Core 10.0.0 (transitive tests), both GHSA-47j5-f64q-w7xc moderate. Observed HEAD: `4c5de2fac13937f98c1c0aba27d1201b0f5a41c5`. The output establishes HEAD at audit time, not that the earlier archive was built from a clean tree at that commit. Security remediation and a new audit, test run, Release artifact/digest, clean reviewed revision and CI evidence are required. No new manual error-boundary, browser, timing, or deployment evidence was supplied.

See the Lesson 10 traceability record for the verified CI/CD deployment and production Administrator bootstrap.
