# CEMS Lesson 03 — Search, Filtering, Pagination, and View-Specific Models

SRS baseline: Lesson 00, CEMS SRS v1.4.0. Lesson source: Lesson 03 - Project 1 - Search, Filtering, Pagination, and View-Specific Models v3.1.0.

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
| UC-001 | Events Index and retained Details | Browser catalog and Details scenarios | Catalog and Details tests pass in later E7/E8; original walkthrough pending. | PARTIAL |
| FR-SRH-001–002 | EventsController.Index | SQL Server eligibility and ordering regression | Index_ReturnsPublishedUpcomingEventsInChronologicalOrder passed (E7/E8). | VERIFIED FOR LESSON SLICE |
| FR-SRH-003 | Details action and View | Details 404 test and link walk | Details_DraftOrMissing_ReturnsEventNotFoundWith404 and later positive Details test passed (E7/E8); browser link walk pending. | PARTIAL |
| FR-SRH-004 / FR-SRH-008 | Details scope | Availability and Cancelled direct-link behavior pending | Availability and Cancelled direct-link work remained open at Lesson 3; implemented in later lessons. | PARTIAL |
| FR-SRH-005–006 | Index predicates and GET form | Combined-filter test and browser criteria | Index_SearchAndCategory_ReturnsOnlyMatchingPublicEvents passed (E7/E8); browser combined-filter observation pending. | VERIFIED FOR LESSON SLICE |
| FR-SRH-007 | Index empty state | Zero-match assertion and HTTP 200 browser check | No separately identifiable zero-match result in retained excerpts; verify empty-state message and HTTP 200. | IMPLEMENTED—UNVERIFIED |
| FR-SRH-009 | Count, bounds, and navigation | Page cases and navigation checks | Index_Pagination_UsesAllowedSizesAndStablePageBoundaries passed for 10, 25 and 50 (E7/E8); verify carried criteria manually. | VERIFIED FOR LESSON SLICE |
| SRS §11 | Page normalization | Boundary tests and malformed GET | Unsupported page-size and malformed query HTTP cases passed (E8); no separate manual link evidence. | VERIFIED FOR LESSON SLICE |
| NFR-PER-002 | Database query | Query inspection and bounded-row assertions | E8 log shows SQL OFFSET/FETCH and count; no performance measurement. | PARTIAL |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and site.css | Keyboard and narrow-viewport inspection | Keyboard, focus, responsive and accessibility observations not recorded. | PARTIAL |
| AC-001 / AC-010 | Catalog and automated checks | Full acceptance evidence: Not available | Later cumulative test suites pass; complete manual and final acceptance still pending. | PARTIAL |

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
