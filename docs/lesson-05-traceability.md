# CEMS Lesson 05 — Organizer Event Forms, Validation, and Ownership

SRS baseline: Lesson 00, CEMS SRS v1.4.0. Lesson source: Lesson 05 - Project 1 - Organizer Event Forms, Validation, and Ownership v3.2.0.

## Status and evidence conventions

- **VERIFIED FOR LESSON SLICE**: bounded automated or directly observed behavior; not a claim of complete SRS acceptance.
- **PARTIAL**: other required checks or wider scope remain.
- **IMPLEMENTED—UNVERIFIED**: code is reported implemented; relevant observed check remains outstanding.
- **DEFERRED**: outside the original lesson scope; later implementation is tracked separately.
- **NOT EXECUTED**: no retained execution evidence. **FAILED**: an observed run failed; retain the historical result even if later corrected.

This record was reconstructed on 2026-12-10 from the lesson instructions, supplied source excerpts and retained results. Later regression results are labeled as later evidence, not dated as original lesson executions. No commit SHA or manual result is inferred.

## Requirement traceability

| Requirement / Reference | Implementation / Artifact | Planned verification | Observed evidence | Status |
| --- | --- | --- | --- | --- |
| `UC-005`, `FR-EVT-001–003` | `EventsController.Create`, `EventInputModel`, `Create.cshtml` | Create POST/Manage GET; persisted owner, Draft status, and created timestamp | Create_ValidPost_ForcesAuthenticatedOwnerAndDraft is in the inherited HTTP suite; later cumulative E6–E8 pass. Manual Create/Manage and timestamp record pending. | PARTIAL |
| `FR-EVT-005`, `BR-AUT-002` | `Manage`, `Manage.cshtml` | Unauthorized requests denied; owned list excludes foreign Events | Manage_RealRoleAndOwnerScoping_IsEnforced is authored; later cumulative E6–E8 pass. | VERIFIED FOR LESSON SLICE |
| `FR-EVT-004`, `BR-EVT-001`, `BR-EVT-003–004` | `EventInputModel`, Category lookup, Create/Edit POST | Rejected required/whitespace, chronology, capacity and Category inputs; unchanged Event rows | Create_InvalidInput_RedisplaysFormWithoutWrite and Edit_OwnedDraft_ValidAndInvalidPosts_PreserveBoundaries are authored; later cumulative suite passed. Broader lifecycle/capacity scope tracked separately. | PARTIAL |
| `FR-EVT-006`, `BR-AUT-004` | Edit GET/POST with ownership and Draft predicates | Owned Draft edit persists approved fields; foreign/Published/Cancelled GET/POST leave rows unchanged | Edit_ForeignOrIneligibleEvent_DoesNotMutate and owned-Draft Edit tests are authored; later cumulative suite passed. Published editing evolved in Lesson 6. | PARTIAL |
| `NFR-SEC-003`, `NFR-REL-001–002` | Antiforgery, guarded assignments and save | Tokenless POST rejected; valid write persists; rejected mutations leave rows unchanged | LifecyclePosts_RequireRoleAndAntiforgery and guarded write tests in later cumulative E6–E8 passed. | VERIFIED FOR LESSON SLICE |
| `NFR-USA-002`, `NFR-ACC-001–003`, `NFR-COM-002` | Organizer Razor views and stylesheet | Keyboard focus, responsive layouts, labels, error feedback, and retained input values | Manual keyboard/focus, narrow viewport, validation feedback and retained values pending. | IMPLEMENTED—UNVERIFIED |
| `FR-SRH-009`, `FR-ACC-001–007`, `AC-010` | Inherited catalog, Identity and cumulative test suite | Search/pagination and authentication regression outcomes | Cumulative regression E6–E8 pass; original Lesson 5 run not retained. | PARTIAL |

## Evidence context

- Application/test target: .NET 10.0, Windows; integration test environment: Testing, xUnit, SQL Server through EF Core migrations and fixture-owned GUID-named databases. Fixture defaults to Windows LocalDB (MSSQLLocalDB); the exact test override value was not recorded. Development database observed separately: CampusEventsDb on LocalDB.
- Organizer HTTP test clock: 2026-04-15 16:00 UTC / 12:00 UTC−04; this is a test dataset clock, not the execution date.
- Commit SHA / branch: **Pending** (capture from the repository, do not invent). Original per-lesson execution dates not recorded where no run is available.

Original lesson run: **Not retained**. Subsequent evidence references E6, E7 and E8 below; original lesson verification dates and commit references remain pending.

**E6 — Retained report shared 2026-12-08.** 51 total, 51 passed, 0 failed, 0 skipped, 173.6 s; build succeeded with 8 warnings. Evidence: Pasted text(20261208-180315).txt. Original command not visible in excerpt.

**E7 — Retained report shared 2026-12-08.** 64 total, 64 passed, 0 failed, 0 skipped, 219.2 s; build succeeded. Evidence: Pasted text(20261208-203717).txt. Registration migration applied (20261208184222_AddParticipantRegistrations), SQL output confirmed 4 columns, two NO ACTION FKs, EventId index and unique UserId/EventId index; application build succeeded. SQL Object Explorer screenshots show zero initial Registration rows and 58 Event rows after migration.

**E8 — Reports shared 2026-12-09 (Puerto Rico).** Initial 79 total, 74 passed, 5 failed, 0 skipped (276.7 s); all five failed obtaining form token from /Admin/Events (HTTP 500). User identified missing Views/Admin/Events.cshtml and created it. Targeted rerun: 6/6 passed, 0 failed/skipped (23.0 s); full rerun: 79/79 passed, 0 failed/skipped (272.8 s), build succeeded with 8 warnings. Sources: Pasted text(2).txt, Pasted text(3).txt, Pasted text(4).txt. No new run after subsequent layout-placement correction was supplied.

## Pending follow-up

- Record the actual branch and SHA for the committed snapshot using `git branch --show-current` and `git rev-parse HEAD`.
- Execute remaining manual checks identified in the table, recording date, sanitized environment/dataset, expected vs. observed response and result.
- Keep any historical failed results alongside corrected reruns. Do not copy credentials, tokens, participant information or connection-string secrets into evidence.
