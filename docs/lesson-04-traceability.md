# CEMS Lesson 04 — Identity, Authentication, Roles, and Protected Access

SRS baseline: Lesson 00, CEMS SRS v1.4.0. Lesson source: Lesson 04 - Project 1 - Identity, Authentication, Roles, and Protected Access v4.1.17.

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
| UC-002, FR-ACC-001–002 | Register action and Identity store | Registration and duplicate email | AuthenticationHttpTests includes DuplicateRegistration_IsRejectedWithoutCreatingSecondAccount; later cumulative E6–E8 passed. Original registration browser evidence pending. | PARTIAL |
| FR-ACC-003–004 | Login and SignInManager | Valid and invalid credentials | AuthenticationHttpTests includes UnknownEmail_AndWrongPassword_ShowSameGenericLoginError and valid authenticated session checks; later cumulative suite passed (E6–E8). | VERIFIED FOR LESSON SLICE |
| FR-ACC-005, NFR-SEC-003 | Logout POST | Logout and CSRF protection | Logout_RejectsMissingToken_ThenEndsSignedInSession is authored in AuthenticationHttpTests; later cumulative suite passed (E6–E8). | VERIFIED FOR LESSON SLICE |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | Protected endpoints | Anonymous and role access | Anonymous_ParticipantRequest_RedirectsToLoginWithLocalReturnUrl, AuthenticatedParticipant_RoleProtectedProbe_IsDenied and OrganizerRole_AllowsTestOnlyProtectedEndpoint are authored; later cumulative suite passed (E6–E8). | VERIFIED FOR LESSON SLICE |
| FR-ACC-007 | Local return URL processing | Local and external return URL | ExternalReturnUrl_FallsBackToLocalEventsPage and anonymous local-return-url test are authored; later cumulative suite passed (E6–E8). | VERIFIED FOR LESSON SLICE |
| NFR-SEC-001–002 | Identity configuration and roles | Migration and protected access | Later migrated database/Identity HTTP suites pass; original user key and Event FK upgrade comparison not retained. | PARTIAL |
| NFR-SEC-004–005 | Secrets and safe error responses | Source review and UI errors | Generic login error tested in later suite; sanitized configuration and secret/error source review pending. | PARTIAL |
| AC-002, AC-010 | Account and regression suites | HTTP, database and browser checks | Later full regression passed (E6–E8); original Lesson 4 build/test summary and manual account walkthrough not retained. | PARTIAL |

## Evidence context

- Application/test target: .NET 10.0, Windows; integration test environment: Testing, xUnit, SQL Server through EF Core migrations and fixture-owned GUID-named databases. Fixture defaults to Windows LocalDB (MSSQLLocalDB); the exact test override value was not recorded. Development database observed separately: CampusEventsDb on LocalDB.
- Organizer HTTP test clock: 2026-04-15 16:00 UTC / 12:00 UTC−04; this is a test dataset clock, not the execution date.
- Commit SHA / branch: **Pending** (capture from the repository, do not invent). Original per-lesson execution dates not recorded where no run is available.

Original lesson run: **Not retained**. Subsequent evidence references E6, E7 and E8 below; original lesson verification dates and commit references remain pending.

**E6 — Retained report shared 2026-12-08.** 51 total, 51 passed, 0 failed, 0 skipped, 173.6 s; build succeeded with 8 warnings. Evidence: Pasted text(20261208-180315).txt. Original command not visible in excerpt.

**E7 — Retained report shared 2026-12-08.** 64 total, 64 passed, 0 failed, 0 skipped, 219.2 s; build succeeded. Evidence: Pasted text(20261208-203717).txt. Registration migration applied (20261208184222_AddParticipantRegistrations), SQL output confirmed 4 columns, two NO ACTION FKs, EventId index and unique UserId/EventId index; application build succeeded. SQL Object Explorer screenshots show zero initial Registration rows and 58 Event rows after migration.

**E8 — Reports shared 2026-12-09 (Puerto Rico).** Initial 79 total, 74 passed, 5 failed, 0 skipped (276.7 s); all five failed obtaining form token from /Admin/Events (HTTP 500). User identified missing Views/Admin/Events.cshtml and created it. Targeted rerun: 6/6 passed, 0 failed/skipped (23.0 s); full rerun: 79/79 passed, 0 failed/skipped (272.8 s), build succeeded with 8 warnings. Sources: Pasted text(2).txt, Pasted text(3).txt, Pasted text(4).txt. No new run after subsequent layout-placement correction was supplied.

Identity migration upgrade comparison: **Not retained**; verify the prior and current user IDs and Event OrganizerId references.

## Pending follow-up

- Record the actual branch and SHA for the committed snapshot using `git branch --show-current` and `git rev-parse HEAD`.
- Execute remaining manual checks identified in the table, recording date, sanitized environment/dataset, expected vs. observed response and result.
- Keep any historical failed results alongside corrected reruns. Do not copy credentials, tokens, participant information or connection-string secrets into evidence.
