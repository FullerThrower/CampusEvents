# CEMS Lesson 07 — Participant Registration, Capacity, and Reliability

SRS baseline: Lesson 00, CEMS SRS v1.4.0. Lesson source: Lesson 07 - Project 1 - Participant Registration, Capacity, and Reliability v2.6.0.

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
| `UC-003`; `FR-REG-001`–`FR-REG-005`; `BR-REG-001`–`BR-REG-004` | `Registration`, `RegistrationService`, protected Register POST, SQL Server indexes/transaction | Relational outcomes, successful and rejected HTTP POSTs, SQL rows | E7 64/64 passed; named service results CompetingRequests_ForLastSeat_OnlyOnePersists, SameUser_CannotRegisterTwice and DraftEvent_IsUnavailable; Register POST cases included in suite. Separate lock-gate observation not retained. | VERIFIED FOR LESSON SLICE |
| `UC-004`; `FR-REG-006`–`FR-REG-008`; `BR-REG-005`–`BR-REG-006` | Mine, owner-scoped Cancel, derived counts | HTTP ownership test, cancellation browser/SQL checks | OwnCancellation_DoesNotDeleteAnotherUsersRegistration explicitly passed (E7). Exact-start/Cancelled Event manual cases pending. | PARTIAL |
| `FR-SRH-004`; `FR-SRH-008` | Details view model and persisted counts; retained Cancelled visibility | Direct and HTTP Details tests, manual UI | Details_PublishedEvent_ProvidesCurrentAvailabilityModel and Draft/missing 404 explicitly passed (E7). Initial empty Registration table and 58 existing Event rows observed; direct Cancelled Details browser check pending. | PARTIAL |
| `FR-EVT-011`; `BR-EVT-008` | Transactional Draft Delete POST and Registration existence check | HTTP anomalous Draft test | DraftDelete_WithRegistration_IsRefused included in E7 passing suite. | VERIFIED FOR LESSON SLICE |
| `FR-EVT-004`; `FR-EVT-006`; `BR-EVT-009` | Owned Edit transaction and current Registration count floor | Published Capacity floor, ordered and competing Register/Edit HTTP tests | PublishedCapacity_BelowCurrentCount_IsRejected and RegisterAndCapacityEdit_CompetingPostsPreserveInvariant explicitly passed (E7); ordered-write cases included. | VERIFIED FOR LESSON SLICE |
| `NFR-REL-001`–`NFR-REL-003`; `AC-005`; `AC-009` | SQL Server persistence, constraints, coordinated writers, controlled rejections | Relational and contention procedures | Registration migration applied and table/FKs/indexes observed; E7 contention and persistence tests pass. Independent lock-gate check and wider reliability remain pending. | PARTIAL |
| `AC-004` | Participant Register, Mine, Cancel | End-to-end browser and database scenarios | Register and cancellation HTTP suite passed; SQL screenshots show empty table and subsequently one current Registration; complete manual workflow and forged foreign-ID POST record pending. | PARTIAL |
| `AC-010` | Existing cumulative test suite plus added registration tests | Full suite and independent discovery output | E7 64 discovered/executed/passed, zero failed/skipped; independent discovery output and final project acceptance pending. | PARTIAL |
| `FR-ACC-006` | Participant/Organizer authorization retained | Prior tests plus new role/ownership scenarios | E7 cumulative role and ownership tests pass; Administrator scope addressed in Lesson 8. | PARTIAL |

## Evidence context

- Application/test target: .NET 10.0, Windows; integration test environment: Testing, xUnit, SQL Server through EF Core migrations and fixture-owned GUID-named databases. Fixture defaults to Windows LocalDB (MSSQLLocalDB); the exact test override value was not recorded. Development database observed separately: CampusEventsDb on LocalDB.
- Organizer HTTP test clock: 2026-04-15 16:00 UTC / 12:00 UTC−04; this is a test dataset clock, not the execution date.
- Commit SHA / branch: **Pending** (capture from the repository, do not invent). Original per-lesson execution dates not recorded where no run is available.

**E7 — Retained report shared 2026-12-08.** 64 total, 64 passed, 0 failed, 0 skipped, 219.2 s; build succeeded. Evidence: Pasted text(20261208-203717).txt. Registration migration applied (20261208184222_AddParticipantRegistrations), SQL output confirmed 4 columns, two NO ACTION FKs, EventId index and unique UserId/EventId index; application build succeeded. SQL Object Explorer screenshots show zero initial Registration rows and 58 Event rows after migration.

## Pending follow-up

- Record the actual branch and SHA for the committed snapshot using `git branch --show-current` and `git rev-parse HEAD`.
- Execute remaining manual checks identified in the table, recording date, sanitized environment/dataset, expected vs. observed response and result.
- Keep any historical failed results alongside corrected reruns. Do not copy credentials, tokens, participant information or connection-string secrets into evidence.
