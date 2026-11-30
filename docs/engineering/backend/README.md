# Backend and database

**Owner:** Rafi Busthami, backend and database.
**Covers:** the schema, the pickup state machine and how every change is guarded, concurrency, ownership,
accounts and passwords, the database login and row-level security, the hosted database and how to operate it.

## Shape of the backend

There is no separate API server yet. The WPF app talks to PostgreSQL directly through Npgsql with
parameterised SQL (`@p0`, `@p1`, …), logged in as a limited role, `abah_app`. Because of that, **the database
itself is the guard**: every rule that matters is written into the SQL statement or the schema, not only into
the UI. Moving these rules behind an API is the first item under *Room for improvement* in the README.

```
ABAH.exe ── Npgsql over TLS ──▶ Supabase session pooler ──▶ PostgreSQL
            (login: abah_app)                                 tables + RLS + 3 account functions
```

## Schema

Created by one idempotent script, [`database/supabase_setup.sql`](../../../database/supabase_setup.sql).

| Table | Key columns | Purpose |
| --- | --- | --- |
| `waste_listings` | `listing_id`, `producer_id` → `accounts`, `mode`, `reserved` | What a producer offers. `producer_id` is empty for the shared demo producer. |
| `collectors` | `collector_id`, `demo_key`, `name` | Waste banks and collectors. `demo_key` marks the demo collector (Melati). |
| `workflow_offers` | `id`, `listing_id`, `collector_id`, `status`, `rate`, `fee`, `actual_kg`, `evidence` | One offer, and later one pickup: the whole lifecycle in one row. |
| `accounts` | `account_id`, `username`, `role`, `collector_id`, `password_salt`, `password_hash` | Sign-up accounts. A collector account owns one `collectors` row. |
| `offers` | | Module 8 table, kept for the original domain model; the app no longer uses it. |

**One pickup is one row.** `workflow_offers.status` carries the lifecycle, Pending → Scheduled → Collected →
Review ⇄ Correction → Verified → Recorded → Completed (a donation goes Review → Completed), so no two tables can
disagree about where a pickup is.

## Every state change is a guarded UPDATE

Each button in the app runs one statement whose `WHERE` clause only matches the expected state, the right
collector and the right producer. If anything changed in between, it updates 0 rows and the app shows *This
action is no longer available. Press Refresh.* The statements are in
[`MainWindow.xaml.cs`](../../../src/ABAH.Desktop/MainWindow.xaml.cs) (`AddActions`, `AddWeightForm`,
`PublishForm`, `OfferForm`).

| Action | Guard in the statement |
| --- | --- |
| Send offer | listing not reserved, and `fee <= estimated kg × rate` |
| Accept | offer still Pending, pickup time in the future, listing not reserved, caller owns the listing |
| Mark collected | status Scheduled and the caller is the offer's collector |
| Submit weight | status Collected or Correction, caller is the collector, and `kg × rate >= fee` (no negative payout) |
| Confirm / Request correction | status Review and the caller owns the listing |
| Record payment | status Verified and the caller is the collector |
| Acknowledge receipt | status Recorded and the caller owns the listing |

## Concurrency: one pickup per listing

Two producers' windows, or two clicks, can try to accept competing offers at the same moment. Two things make
that safe:

1. **Accept is one statement.** A CTE reserves the listing (`UPDATE waste_listings SET reserved=true … AND NOT
   reserved`) and schedules the offer in the same statement, so there is no gap between checking and writing.
2. **A partial unique index** backs it up: `workflow_one_pickup ON workflow_offers(listing_id) WHERE status <>
   'Pending'` allows at most one active pickup per listing, whatever the app does.

The SQL checks run two accepts in parallel on separate connections and expect exactly one to succeed.

## Ownership and scoping

Every list query takes the same scope, `Scope` in `MainWindow.xaml.cs`:

```sql
(@p0 = 0 OR o.collector_id = @p0) AND (@p1 < 0 OR coalesce(l.producer_id, 0) = @p1)
```

`@p0` is the acting collector (0 for a producer). `@p1` is the owning producer: the account id for a signed-in
producer, 0 for the demo producer, and -1 for collectors, who may browse every listing. Producer actions add
the same ownership check, so another producer cannot accept, confirm or acknowledge someone else's pickup even
by editing the request.

## Accounts and passwords

- The app hashes the password itself with **PBKDF2-SHA256, 210,000 iterations and a random 16-byte salt**
  ([`Data/AccountService.cs`](../../../src/ABAH.Desktop/Data/AccountService.cs)). Only the salt and hash reach the
  database; the plain password never leaves the PC.
- `abah_app` has **no access to the `accounts` table**. It can only call three `SECURITY DEFINER` functions:
  `abah_sign_up`, `abah_password_salt` and `abah_sign_in`. So the login inside the EXE cannot list users or read
  hashes.
- Usernames are 3 to 32 characters (`a-z`, `0-9`, `.`, `_`), unique regardless of capitals, enforced both in the
  app and by a `CHECK` and a unique index on `lower(username)`.
- Signing up as a collector creates the `collectors` row in the same function, so the two can't drift apart.
- [`Models/Account.cs`](../../../src/ABAH.Desktop/Models/Account.cs) holds the result as a `Session`, which can
  only be made through `Session.Demo()` or `Session.ForAccount(...)`.

## Database login and row-level security

| Role | Can |
| --- | --- |
| `abah_app` (used by the EXE) | `SELECT`, `INSERT`, `UPDATE` on listings and pickups; `SELECT` on collectors; call the three account functions |
| `abah_app` cannot | delete rows, create, change or drop tables, read `accounts` or `offers` |
| `anon`, `authenticated` (Supabase REST) | nothing: RLS is on for all five tables with policies only for `abah_app`, and the account functions are revoked from them |

## Connection

[`Data/ConnectionConfig.cs`](../../../src/ABAH.Desktop/Data/ConnectionConfig.cs) finds the connection in this
order: the `ABAH_POSTGRES_CONNECTION` environment variable, the connection embedded into the EXE at publish
time, then `abah.connection.txt` next to the EXE. Any non-local host is forced to `SSL Mode=Require`.
[`Data/Db.cs`](../../../src/ABAH.Desktop/Data/Db.cs) keeps one connection pool for the whole app.

## Operating the hosted database

- **Set up or upgrade:** run `database/supabase_setup.sql` in the Supabase SQL Editor. It only adds what is
  missing, so it is also the upgrade path; it never changes data or the `abah_app` password.
- **Release login:** `scripts/supabase.local.txt` (ignored by Git) holds the session-pooler connection for
  `abah_app`; `scripts/Publish-ABAH.ps1` embeds it into the EXE.
- **If the EXE or password leaks:** `ALTER ROLE abah_app PASSWORD '<new>';`, update the local file, publish again
  and replace the release ZIP. Old EXEs stop connecting.
