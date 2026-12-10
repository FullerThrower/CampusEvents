# CEMS Lesson 08 — Organizer Oversight and Administrator Workflows

SRS baseline: Lesson 00, CEMS SRS v1.4.0. Lesson source: Lesson 08 - Project 1 - Organizer Oversight and Administrator Workflows v2.4.0.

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
| `UC-006`, `FR-REG-009`, `FR-REG-010` | Registration projection, authorized Event lookup, read-only Razor view | New owner/foreign/dual-role HTTP cases and manual count | OrganizerOversight_OwnerForeignAndDualRoleScopesAreEnforced included in E8 final passing suite; manual roster/count comparison pending. | PARTIAL |
| `FR-ADM-001`, `BR-AUT-003`, `BR-AUT-004` | Three Administrator-protected controller classes | Non-admin/anonymous direct HTTP requests | AdminRoutes_RequireAdministrator four non-admin cases passed in E8 final suite; separate anonymous Administrator route checks pending. | PARTIAL |
| `FR-ADM-002`, `UC-007` | Existing-user Organizer grant/remove commands | Membership and fresh-session checks | OrganizerRole_GrantAndRemoveChangeMembershipOnly included in E8 passing suite; fresh-session role and retained owner assertions. | VERIFIED FOR LESSON SLICE |
| `FR-ADM-003`, `UC-008` | All-Event Administrator query and complete Razor view | Cross-owner/status HTTP and browser observations | Admin Events view was initially missing; created and cancellation tests passed afterward (E8). Home screenshot showed misplaced dashboard; separate all-status/owner pagination and corrected layout verification pending. | PARTIAL |
| `FR-ADM-004`, `FR-EVT-010`, `UC-008` | Cross-owner cancellation POST with `TimeProvider` | Eligible/ineligible state and unchanged owner tests | E8 targeted six AdminCancel cases passed; E8 final suite also passed, covering eligible, state/time refusals, tokenless POST and retained owner. | VERIFIED FOR LESSON SLICE |
| `FR-ADM-005`, `FR-ADM-006`, `BR-CAT-001` | Category forms, controller pre-check, explicit collation and unique index migration | SQL Server migration/duplicate-name tests | Category preflight queries returned zero conflicting rows; Categories_CaseVariantNamesConflict and CategoryDatabase_UniqueIndexRejectsCaseVariants passed in E8 final suite. Target migration/schema inspection record pending. | VERIFIED FOR LESSON SLICE |
| `FR-ADM-007`, `BR-CAT-002` | Confirmation GET, guarded POST, inherited Restrict foreign key | In-use and unused deletion tests | CategoryDelete_ReferencedRefusedAndUnusedSucceeds included in E8 final passing suite; manual confirmation GET and database comparisons pending. | VERIFIED FOR LESSON SLICE |
| `FR-ACC-006`, `AC-006`, `AC-007` | Participant and Organizer protection retained; Administrator operations added | Cross-role HTTP and ownership matrix | E8 cross-role regression passed; full manual role/ownership matrix and Administrator-only roster denial observation pending. | PARTIAL |
| `AC-005`, `AC-009`, `AC-010` | Database constraints, controlled refusals, new/retained tests | Migration and cumulative suite results | E8 final 79/79 passed, zero failed/skipped; final acceptance and manual schema/row evidence pending. | PARTIAL |

## Evidence context

- Application/test target: .NET 10.0, Windows; integration test environment: Testing, xUnit, SQL Server through EF Core migrations and fixture-owned GUID-named databases. Fixture defaults to Windows LocalDB (MSSQLLocalDB); the exact test override value was not recorded. Development database observed separately: CampusEventsDb on LocalDB.
- Organizer HTTP test clock: 2026-04-15 16:00 UTC / 12:00 UTC−04; this is a test dataset clock, not the execution date.
- Commit SHA / branch: **Pending** (capture from the repository, do not invent). Original per-lesson execution dates not recorded where no run is available.

**E8 — Reports shared 2026-12-09 (Puerto Rico).** Initial 79 total, 74 passed, 5 failed, 0 skipped (276.7 s); all five failed obtaining form token from /Admin/Events (HTTP 500). User identified missing Views/Admin/Events.cshtml and created it. Targeted rerun: 6/6 passed, 0 failed/skipped (23.0 s); full rerun: 79/79 passed, 0 failed/skipped (272.8 s), build succeeded with 8 warnings. Sources: Pasted text(2).txt, Pasted text(3).txt, Pasted text(4).txt. No new run after subsequent layout-placement correction was supplied.

## Pending follow-up

- Record the actual branch and SHA for the committed snapshot using `git branch --show-current` and `git rev-parse HEAD`.
- Execute remaining manual checks identified in the table, recording date, sanitized environment/dataset, expected vs. observed response and result.
- Keep any historical failed results alongside corrected reruns. Do not copy credentials, tokens, participant information or connection-string secrets into evidence.
