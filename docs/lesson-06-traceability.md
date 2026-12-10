# CEMS Lesson 06 — Event Lifecycle, Business Rules, and Protected Mutations

SRS baseline: Lesson 00, CEMS SRS v1.4.0. Lesson source: Lesson 06 - Project 1 - Event Lifecycle, Business Rules, and Protected Mutations v2.4.0.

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
| `UC-005`, `FR-EVT-007`, `BR-EVT-002` | `EventsController.Publish`, Manage POST form, injected clock | Publish success, status mismatch, exact/past start, own/foreign ID tests; SQL snapshots | Publish_OwnedFutureDraft_UpdatesStateAndPublicDiscovery and Publish_RejectedStatesOrTimes_NeverWrite in suite; E6 full pass. | VERIFIED FOR LESSON SLICE |
| `FR-EVT-008`, `BR-EVT-005`, `FR-SRH-001–002`, `FR-SRH-009` | Inherited Index `search/categoryId/page/pageSize` query | Search/filter/page-size tests before/after Publish and Cancel; browser records | Publish discovery and inherited search/pagination cases in E6 suite passed; separate browser comparison pending. | VERIFIED FOR LESSON SLICE |
| `FR-EVT-009`, `BR-EVT-006` | `EventsController.Cancel`, Manage POST form | Cancel success, repeated request, exact/past start, ownership tests | Cancel_RefusesIneligibleStateOrStart and Lifecycle_ForeignOwnerCannotMutate in E6 suite passed; separate manual SQL comparison pending. | VERIFIED FOR LESSON SLICE |
| `FR-EVT-010`, `FR-SRH-008`, `BR-EVT-007` | Persisted Cancelled state; Details accepts Published/Cancelled only | Direct link HTTP 200, visible cancellation notice, catalog exclusion, republish refusal | Publish/cancel lifecycle and Details scope in cumulative suite; separate direct Cancelled Details notice and catalog exclusion browser record pending. | PARTIAL |
| `FR-EVT-011`, `BR-EVT-008` | Delete confirmation GET; guarded `DeleteConfirmed` POST | GET-no-write, valid Draft POST, wrong-state and foreign-ID checks | Delete_ConfirmationGetIsSafe_AndPostDeletesDraft and Delete_RefusesPublishedCancelledAndForeign in E6 pass; Registration count guard deferred to Lesson 7. | PARTIAL |
| `FR-EVT-004`, `FR-EVT-006`, `BR-EVT-009–010` | Draft/Published Edit GET/POST; original input/Category validation; Cancelled rejection | Valid Published update, forged fields, invalid Category, Cancelled Edit tests | Edit_Published_ValidAndInvalidChanges and Edit_CancelledIsRefused in E6 suite pass; Registration capacity floor deferred to Lesson 7. | PARTIAL |
| `FR-EVT-005`, `FR-ACC-006`, `BR-AUT-001–002`, `BR-AUT-004` | Owned Manage and per-action role/ownership checks | Real HTTP auth, ownership and direct POST tests | Manage and lifecycle authorization cases in E6 pass; wider role scope remains open. | PARTIAL |
| `NFR-SEC-001`, `NFR-SEC-003` | Role and owner guards; POST antiforgery | Missing-token, anonymous, non-Organizer, forged-ID requests | LifecyclePosts_RequireRoleAndAntiforgery and Lifecycle_ForeignOwnerCannotMutate in E6 suite pass. | VERIFIED FOR LESSON SLICE |
| `NFR-USA-003–004`, `NFR-ACC-001–003` | Confirmation View; error/status messages; semantic controls and CSS | Keyboard, focus, viewport, accessibility and feedback observations | Manual focus, announcement and confirmation/usability observations pending. | IMPLEMENTED—UNVERIFIED |
| `NFR-REL-001–002`, `AC-003`, `AC-005`, `AC-009–010` | Guarded mutations, persisted Event entity, cumulative test suite | Test output, SQL row comparisons, manual browser observations | E6 cumulative 51/51 tests pass; Registration-specific reliability and manual row comparisons remain pending. | PARTIAL |

## Evidence context

- Application/test target: .NET 10.0, Windows; integration test environment: Testing, xUnit, SQL Server through EF Core migrations and fixture-owned GUID-named databases. Fixture defaults to Windows LocalDB (MSSQLLocalDB); the exact test override value was not recorded. Development database observed separately: CampusEventsDb on LocalDB.
- Organizer HTTP test clock: 2026-04-15 16:00 UTC / 12:00 UTC−04; this is a test dataset clock, not the execution date.
- Commit SHA / branch: **Pending** (capture from the repository, do not invent). Original per-lesson execution dates not recorded where no run is available.

**E6 — Retained report shared 2026-12-08.** 51 total, 51 passed, 0 failed, 0 skipped, 173.6 s; build succeeded with 8 warnings. Evidence: Pasted text(20261208-180315).txt. Original command not visible in excerpt.

## Pending follow-up

- Record the actual branch and SHA for the committed snapshot using `git branch --show-current` and `git rev-parse HEAD`.
- Execute remaining manual checks identified in the table, recording date, sanitized environment/dataset, expected vs. observed response and result.
- Keep any historical failed results alongside corrected reruns. Do not copy credentials, tokens, participant information or connection-string secrets into evidence.
