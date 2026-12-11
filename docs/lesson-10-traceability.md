## Lesson 10 — deployed verification and acceptance update (2026-12-11)

This update supersedes the *pending* Lesson 09 deployment observations where evidence is explicitly recorded below. Earlier observations remain historical. Course SRS v1.4.0 is unchanged. Results are based on maintainer-supplied terminal, CI and browser evidence, not an independent production audit.

### Release provenance

- Deployment URL: https://campusevents-neithan-eqh5bggmf3evbbdr.chilecentral-01.azurewebsites.net
- Successful CI/CD run: [48700349452](https://github.com/FullerThrower/CampusEvents/actions/runs/48700349452), main, 2026-12-10 (Puerto Rico).
- Deployed source: `7907bb8d3b8951cdcb41a811f85ff301649c74f0`.
- CI: 79 executed, 79 passed, 0 failed, 0 skipped; CI job 7m17s. Deployment job 38s; HTTPS catalog smoke succeeded.
- Release: `cems-release-7907bb8d3b8951cdcb41a811f85ff301649c74f0`; inner `cems-release.zip` SHA-256 `270475b8f4083ab7ff13154c13387a5a4cee99810c5ed0950ee3f220dbfcf64b`. Maintainer recomputed and matched the CI artifact digest.
- Preliminary guarded run [48693909172](https://github.com/FullerThrower/CampusEvents/actions/runs/48693909172): CI succeeded and deployment was skipped; this is not a failing-test gate demonstration.
- Dependency remediation: the December 10 post-update direct/transitive solution audit reported no vulnerable packages in the application and test projects using the then-current sources. This supersedes the old 10.0.0 audit; rerun before final publication, including the bootstrap project if added to the solution.
- Deployment is hybrid: existing Azure App Service and Azure SQL target, separate GitHub-to-Azure OIDC deployment identity, website-scoped Website Contributor assignment, guarded main deployment, tested artifact digest verification and HTTPS smoke. Deployment is distinct from migration authority.
- Azure SQL schema read-only inspection verified four migrations, most recently `20261210024945_EnforceCategoryNameUniqueness`. Idempotent migration SQL and bundle were generated locally; automated production migration application was not demonstrated. Bicep and provisioning workflow are candidate artifacts, not evidence of successful IaC application.
- Historical CI action runtime deprecation warnings were non-blocking; review supported action versions separately.

### Live use-case evidence

All rows below describe the deployed Azure URL, observed on 2026-12-11. Account credentials, cookie values and participant identities are intentionally excluded.

| SRS reference | Observed evidence | Result |
| --- | --- | --- |
| UC-001 / AC-001 | Published future catalog and anonymous Details; search Unreal yielded Introduction to Unreal Engine; combining Unreal with Gaming yielded no results; Gaming alone yielded two matching Events at that stage. Page-size options 10/25/50; 25 selected; after additions, 10 of 14 Events on page 1 and 11–14 on page 2 with Next/Last and First/Previous navigation. | Verified for observed cases |
| UC-002 / AC-002 | Ordinary-account registration/login, protected access and logout; anonymous Details offers Login to Register. Role-specific navigation observed. | Verified for observed cases |
| UC-003 / AC-004 | Participant registered for Game Development Workshop (Event 3); confirmation appeared, current registrations changed from 0 to 1 and remaining capacity from 1 to 0. Details then showed existing registration rather than another Register button. | Successful registration verified; duplicate POST walkthrough separate |
| UC-004 / AC-004 | Participant viewed My Registrations, cancelled the registration, received confirmation and no longer had a current registration. Organizer roster returned to current 0 and remaining 1. | Verified |
| UC-005 / AC-003 | Organizer created and edited a draft, deleted an eligible draft, published future Events, and cancelled Basketball Tournament; cancelled Details disallowed registration. Separate Organizer account owned only its Private Demo Workshop draft (Event 18). | Verified for observed lifecycle and ownership cases |
| UC-006 / AC-006 | Organizer viewed populated Event 3 roster with current 1/remaining 0; after participant cancellation current 0/remaining 1. Owner of Event 18 could view its empty draft roster (capacity 20); unrelated Organizer received HTTP 404 on the same roster URL. | Verified for observed owner and foreign Organizer cases; other role matrix cases rely on inherited tests |
| UC-007 / AC-007 | Administrator role grant/removal workflow; Demo Category created, renamed and deleted. Earlier deletion was refused while a Category was referenced; draft removed before unused Category deletion. | Verified for observed cases |
| UC-008 / AC-007 | Administrator browsed event oversight page 2 (11–15 of 15 at that point), cancelled Robotics Workshop owned by another role account, saw Cancelled status and no further Cancel action. | Verified for observed cases |
| Foreign unpublished detail / NFR-SEC-001 | Ordinary Organizer requested another Organizer's draft directly at `/Events/Details/18`. Network tab returned GET HTTP 404, generic Event Not Found; no draft details disclosed. The same non-owner also received HTTP 404 at `/Events/Registrations/18`. | Verified on deployed host; preserve draft for video |
| AC-005 / NFR-REL-002–003 | Inherited 79-test suite including relational and authorization scenarios passed; successful/cancelled single-seat counts observed live. | Partial broader invariant verification: forced concurrency and duplicate POST evidence must be distinguished from UI behavior |
| AC-008 / NFR-REL-001 | State observed across separate requests and user sessions; registration and cancellation reflected in roster. | Partial: persistence through a subsequent successful redeployment/restart remains to be demonstrated |
| AC-009 / NFR-SEC-005 | Earlier isolated Production-mode fault returned generic HTTP 500 and server logged fault; deployed foreign-draft GET returned generic HTTP 404. | Verified for observed negative/error scenarios; exhaustive log redaction not established |
| AC-010 | Remote CI test result: 79/79 passed. | Verified for deployed revision's observed suite |
| AC-011 | Deployed desktop browsing, feedback, role restrictions and paging observed. | Partial: complete two-browser/mobile, keyboard accessibility, approved dataset timing, rate-limit and log checks not documented |
| AC-012 | CI tested exact Release ZIP, digest matched, guarded CD deployed to Azure, HTTPS smoke and live functional checks succeeded; production migration history checked. | Verified for observed hybrid release; final redeployment and recovery readiness remain separate |
| AC-013 | README includes live URL and setup instructions; historical and current traceability provided. | Final clean-clone restore/build/test and public link verification pending |

### Production Administrator bootstrap

The Development-only seed path was not enabled on the public host. A standalone .NET 10 bootstrap console tool, `tools/CampusEvents.Bootstrap/`, uses the application's Identity managers, validates the selected database and four-migration history, prompts privately for credentials, creates the Identity roles and initial Administrator transactionally, and refuses an existing Administrator instead of promoting or resetting an existing account.

- Local disposable CemsBootstrapTest rehearsal: schema created, read-only check showed no Administrator, apply succeeded, read-only check showed one Administrator/zero Organizers; repeat apply refused.
- Production read-only check verified target/history and no existing initial Administrator. Maintainer supplied explicit approval confirmation. First apply failed password validation; transaction rolled back and recheck showed no Administrator. Subsequent apply and read-only check succeeded (one Administrator and both roles, zero Organizers at bootstrap completion).
- Administrator then signed in and performed application-level role/category workflows; demo Organizers were assigned through the existing Administrator workflow.
- The observed bootstrap used the approved runtime DML login; this is not proof of a separate bootstrap identity or independent institutional approval. No database credentials or account passwords belong in Git or video.
- Corrected local rehearsal setup: before running the EF CLI in Production environment, set `ConnectionStrings__DefaultConnection` to the isolated LocalDB connection in the current CMD session, then clear it immediately after schema creation. Do not target the live database for rehearsal.

### Remaining checks and final delivery

- Re-register the controlled participant for an eligible Event; record event and registration counts, then run the final deployment and verify the same persisted registration, roles, events and schema afterward. Do not alter or publish the private draft used to demonstrate 404.
- Verify the new commit's CI/CD run, digest and Release test results. Record fresh vulnerability audit, secret scan of staged changes and full history, and tracked-file hygiene. Never publish screenshots containing headers, cookies, credentials or participant records.
- Recovery RPO/RTO, backup/restore rehearsal, production log retention/redaction, key custody, time policy and independent full quality matrix remain open unless separately evidenced. No IaC application, automated live migration, deliberate CI test failure or exhaustive production policy review is claimed.
- Record the 5–7 minute demo (all eight UCs on deployed URL), then the 10–15 minute code walkthrough (successful registration, actual duplicate POST rejection with unchanged count, foreign draft 404). Keep webcam visible and explain the visible code in one's own words. For the duplicate test, use controlled demo data with spare capacity and a second already-open form so the duplicate check, not a full-capacity refusal, is exercised.
- Publish the repository only after hygiene review, verify public clone and both public/unlisted videos in a signed-out browser, review/correct selectable closed captions, and submit the three links.

Final local verification - 2026-12-11: Three projects restored and built successfully. No vulnerable packages reported. All 79 tests passed, zero failed, zero skipped, in 273.9 seconds.

Final redeployment verification - 2026-12-11
CI/CD run 48734548456 succeeded for commit 73f3046. CI completed in 7m43s and deployment completed in 36s.
AC-008 VERIFIED: After redeployment, all 13 upcoming published Events remained available. Event 3 retained its registration, capacity of 1, current registrations of 1, remaining capacity of 0, and original registration timestamp.
