# CEMS Lesson 02 — Relational Data and the Public Event Catalog

SRS baseline: Lesson 00, CEMS SRS v1.4.0. Lesson source: Lesson 02 - Project 1 - Relational Data and the Public Event Catalog v4.2.0.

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
| UC-001 | `EventsController.Index`, `Details`; Events Razor Views | Catalog and Details browser scenarios | Later catalog/Details tests passed (E7/E8); Lesson 2 browser walkthrough not retained. | PARTIAL |
| FR-SRH-001 / BR-EVT-005 | `EventsController.Index`; `Views/Events/Index.cshtml` | migrated SQL Server catalog test output and public-list browser observation. | Later regression: Index_ReturnsPublishedUpcomingEventsInChronologicalOrder passed (E7/E8). Original manual list observation pending. | VERIFIED FOR LESSON SLICE |
| FR-SRH-002 | `EventsController.Index` | ordering assertion output and visible order. | Same named ordering regression passed (E7/E8); no original manual ordering record. | VERIFIED FOR LESSON SLICE |
| FR-SRH-003 | `EventsController.Details`; `Views/Events/Details.cshtml` | Required manual Published Details browser scenario; authored automated Draft/missing-ID 404 test. Positive Details automated test is optional. | Details_DraftOrMissing_ReturnsEventNotFoundWith404 and Details_PublishedEvent_ProvidesCurrentAvailabilityModel passed later (E7/E8); original browser check pending. | PARTIAL |
| FR-SRH-004 | `Views/Events/Details.cshtml` | Displayed Event fields and configured capacity | Later availability-model test passed (E7/E8); initial Details display observation not retained. | PARTIAL |
| FR-SRH-008 | Published-only `Details` query | Direct-link Cancelled Event scenario | Deferred at Lesson 2; direct-link behavior implemented in Lesson 6, see Lesson 6 record. | DEFERRED |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | `ApplicationDbContext`; `InitialCemsCatalog` migration | Required applied-schema check-constraint and FK inspection; optional invalid-write integration test. | Subsequent migration-backed test runs passed (E6–E8); original constraint inspection pending. | PARTIAL |
| BR-CAT-001 | Category relational mapping | Category-name uniqueness scenario | Deferred at Lesson 2; addressed by Lesson 8 Category migration and tests. | DEFERRED |
| BR-CAT-002 | Event–Category restricted-delete mapping | Required migration FK inspection; optional rejected-delete test. | Later CategoryDelete_ReferencedRefusedAndUnusedSucceeds covered referenced deletion in cumulative E8; original FK inspection not retained. | PARTIAL |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration and 404 handling; `Views/Events`; `wwwroot/css/site.css` | safe-config review, keyboard/focus inspection, error-page observation, and viewport checks. | Controlled 404 tested in E7/E8; config, keyboard and narrow-viewport manual records pending. | PARTIAL |
| NFR-PER-001–002 | Composed public query in `EventsController.Index` | generated SQL and executed database-command logs. | E8 SQL log shows database-side Published and upcoming predicate, ordering and OFFSET/FETCH; original unbounded-query observation not retained. | PARTIAL |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Relational models, queries, migrations, tests, and setup workflow | actual migration/restart observations, test output, browser checks, and setup/repository references. | E6–E8 later successful builds/tests; original Lesson 2 migration and browser/README evidence pending. | PARTIAL |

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
