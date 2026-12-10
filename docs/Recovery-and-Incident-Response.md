# CEMS — Recovery and Incident Response

These are proposed classroom procedures. The institution/host must approve operators, targets, retention, notification, RPO and RTO. No live restore is authorized by this document.

## Runbook: unexpected HTTP 500, SQL outage, schema mismatch, unavailable catalog

1. Record UTC time, affected route and generic user-visible response, safe correlation/trace ID, scope and current release identifier. Do not collect cookies, passwords, full rosters or connection strings.
2. Inspect non-destructively: service startup and health, approved host status, recent deployment ID and checksum, restricted application/error logs, and SQL reachability. Check whether failure affects all requests or a single workflow. Confirm the actual SQL server and database name through approved operator tools.
3. With approved read-only access, inspect migration history (`SELECT MigrationId, ProductVersion FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;`), compare expected migrations with the deployed code, and check database availability. Do not apply migrations during diagnosis or guess at missing rows. Determine whether the issue is connection, identity/permissions, schema incompatibility, code, or another infrastructure failure.
4. Escalate evidence to the host operator, application maintainer and DBA. Keep users informed through the approved channel; give generic errors. Do not expose exception internals.
5. Agree on response: restore service connectivity or permissions with least privilege, redeploy a reviewed fixed artifact, or roll back to a compatible release. Binary rollback does not restore deleted data or reverse schema changes. If migration state is uncertain, pause mutations/promotion until the DBA verifies it.
6. Verify backend startup, schema history, catalog, Details, authenticated role/owned workflows, capacity and current Registration records. Record recovery timestamps, observed symptoms, outcome and follow-up owner.

## Isolated backup and restore rehearsal

Only the authorized DBA/backup operator may choose and approve a backup target. Use disposable or sanitized test data; do not use a valuable live database as an exercise.

- Identify source DB, target **distinct** isolated database, allowed operator, encryption/protected backup storage and data handling approval. Confirm target is not the existing CEMS database.
- Establish a recovery point and record safe baseline counts and sampled IDs for Events, Registrations, Accounts/Roles, Categories and migration history; keep any personally identifying evidence restricted. Take the approved backup and verify it using the DBA's tools.
- Restore to the separate database through the approved facility. Do not overwrite the source or existing database; do not start a production application pointed at the restored copy.
- Verify schema history, identity/role memberships, sample Events, Category references, Registration associations/counts, uniqueness, and capacity against the baseline. Run a disposable instance using the restored database only if approved.
- Record actual elapsed recovery time and observed recovery point; compare against approved RTO/RPO. Dispose of copies using the approved sensitive-data policy.
- If backup/restore access is unavailable, conduct a tabletop with a designated operator walking through each step, authorization, input, evidence and expected outcome. Record it as a tabletop, not a completed SQL restore.

| Recovery control | Status |
| --- | --- |
| Approved RPO (maximum tolerable recent data loss) | BLOCKED—POLICY UNDECIDED; data owner/DBA |
| Approved RTO (target time to usable service) | BLOCKED—POLICY UNDECIDED; service owner |
| Isolated backup/restore authorization | Pending |
| Rehearsal type, environment, operator and date | NOT EXECUTED |
| Recovery point and time observed | NOT EXECUTED |
| Fresh database verification and disposal | NOT EXECUTED |

## Incident playbook: unauthorized privileged identity / foreign roster

Scenario: an Administrator unexpectedly grants their own account Organizer membership, then accesses a foreign Event roster using the dual-role exception. This can be technically authorized after the grant while still being an incident under institutional approval policy.

1. **Detect and triage:** identify UTC time, server-resolved actor ID, action, target ID/type, outcome and trace IDs for the grant and roster operation. Correlate approved limited records, not the roster itself. Distinguish possible misuse from a legitimate approved change.
2. **Contain:** security owner and authorized identity administrator decide whether to restrict the implicated account, revoke affected sessions/security stamp, remove unauthorized role membership and prevent further access. Record authorization and impact; preserve evidence before changing it where practical.
3. **Preserve evidence:** restrict audit log access; preserve relevant original metadata, release and time context in approved protected storage. Do not paste full participant data, credentials, tokens or technical exception contents in broad communications.
4. **Investigate:** designated security/operations owner reviews actor/session history, grant approval, role state, authorized Event scope and access history. DBA verifies protected state only with necessary authority. Assess whether information was accessed or exported without assuming disclosure from role membership alone.
5. **Coordinate privacy/security response:** escalate to the institution's designated data/privacy owner; the authorized owner determines notification recipients/timing, retention and any legal/institutional process. Decide credential rotation, token/session revocation and Data Protection key response with key custodian; do not rotate/delete keys indiscriminately.
6. **Recover:** restore permitted roles and secure sign-in, verify Organizer/Administrator access matrix, inspect database invariants, confirm restricted logs and monitor for recurrence.
7. **Review:** document timeline, root cause, controls, remaining risk and accountable follow-up. Update authorization process, audit/alert policy, tests and operations documentation after approval.

## Rehearsal evidence worksheet

| Item | Observation |
| --- | --- |
| Environment / target database (sanitized) | Pending |
| Responsible operators / approvals | Pending |
| Scenario and expected response | Pending |
| Actual action sequence / safe trace identifiers | NOT EXECUTED |
| Results and state comparison | NOT EXECUTED |
| Elapsed recovery time and recovery point | NOT EXECUTED |
| Next action / owner | Pending |

Never mark a deployment or restore successful based solely on this procedure.
