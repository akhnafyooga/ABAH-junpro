# ABAH — Aplikasi Penukar Limbah

ABAH is a Windows desktop app that connects **waste producers** (households, offices, small businesses)
with **local collectors** (waste banks, recyclers). A producer lists recyclable material, a collector
proposes a pickup, and both follow one shared pickup to a verified weight and a receipt. Every completed
kilogram is counted in a recycling impact total.

It ships as **one `ABAH.exe`**. It needs no installer, no .NET runtime and no local database: the
app connects over the internet to the team's hosted PostgreSQL database on Supabase.

| I want to… | Go to |
| --- | --- |
| Run the app | [Download and run](#download-and-run) |
| Evaluate the project as an instructor | [Instructor guide](#instructor-guide) |
| Check the submission items | [Deliverables](#deliverables) |
| Learn how to use the app | [User guide](#user-guide) |
| Build, set up the database or publish a release | [Maintainer guide](#maintainer-guide) |

---

## Contents

1. [About ABAH](#about-abah)
2. [Download and run](#download-and-run)
3. [Instructor guide](#instructor-guide)
4. [Deliverables](#deliverables)
5. [User guide](#user-guide)
6. [Pickup lifecycle](#pickup-lifecycle)
7. [Architecture](#architecture)
8. [Database](#database)
9. [Project structure](#project-structure)
10. [Maintainer guide](#maintainer-guide)
11. [Troubleshooting](#troubleshooting)
12. [Security and known limitations](#security-and-known-limitations)
13. [Room for improvement](#room-for-improvement)
14. [Team](#team)
15. [Credits](#credits)

---

## About ABAH

**The problem.** Recyclable waste often ends up in landfill because producers don't know who will collect
it, and collectors can't see where material is available. When a trade does happen, the weight and the
payment are agreed informally, so disputes are common and nobody can measure the impact.

**What ABAH does.**

| Feature | Description |
| --- | --- |
| Waste listings | Producers publish material, estimated weight, pickup area and **Trade** or **Donation** mode. |
| Pickup area lookup | Search Indonesian places by name (Open-Meteo Geocoding API) and preview the area on OpenStreetMap. |
| Offers | Collectors propose a rate (Rp/kg), a pickup fee and a pickup time, with a live estimated payout. |
| One shared pickup | Accepting an offer reserves the listing and creates one scheduled pickup, even if two people accept at once. |
| Verified weight | The collector submits the measured weight with a scale photo. The producer confirms it or asks for a correction. |
| Payment record | For a Trade, the collector records an external payment reference and the producer acknowledges receipt. |
| Activity | One page lists every pickup, split into **Needs me**, **Waiting on others** and **Completed**, each with a timeline. |
| Impact | Shows verified kilograms recovered, per material, from completed pickups. |

**Accounts and roles.** The app opens on a sign-in screen with three choices:

- **Create account** as a **Producer** or a **Collector / waste bank**. A producer's listings and pickups are
  visible only to that producer and the collector they work with. A collector account gets its own collector
  record, so offers and payments carry its name.
- **Sign in** with that username and password on any computer.
- **Try the demo** for presenting. It needs no account and opens the shared demo, where **Acting as** at the
  top right switches between the demo **Producer** and **Melati Waste Bank** to play both sides on one PC.

---

## Download and run

**You need** Windows 10 or 11 (64-bit) and an internet connection. Nothing else needs to be installed.

1. Open the [latest release](https://github.com/akhnafyooga/ABAH-junpro/releases/latest) and download
   **`ABAH-win-x64.zip`**.
2. Right-click the ZIP, choose **Extract All**, and open the extracted folder.
3. Double-click **`ABAH.exe`**.
4. If Windows SmartScreen says *"Windows protected your PC"*, click **More info → Run anyway**. The EXE is
   not code-signed because this is a student project.
5. The sign-in screen opens. Click **Try the demo**, or **Create account** to use your own. The first launch
   can take a few seconds while the app unpacks itself.

The ZIP also contains this README and the `docs` folder. `ABAH.exe` is the only file needed to run.

---

## Instructor guide

This section is a complete evaluation script. It takes about 15 minutes and needs no setup beyond
[Download and run](#download-and-run).

### Before you start

- Everyone shares the hosted database, so you may see other testers' records. To find your own, give your
  materials a unique name, such as `Cardboard - <your initials>`. The search box on **Activity** and
  **Listings** filters by name.
- Times are entered and shown in **WIB** (UTC+7).
- Decimal values use a dot, for example `12.50`.
- Use public place names and made-up data only. The demo roles are shared and are not private accounts.
- Scenarios A to D use **Try the demo** on the sign-in screen. Scenario E covers real accounts.

### Scenario A: Trade from listing to receipt (main flow)

| # | Acting as | Where | Do this | Expected result |
| --- | --- | --- | --- | --- |
| A1 | Producer | **My listings** | Material `Cardboard - XX`, weight `12.50`, mode **Trade**, area `Bandung` → **Find pickup area** → pick a result → **Publish listing**. | Green banner: *Listing published.* The listing appears in the list. |
| A2 | Melati Waste Bank | **Find material** | Select your listing. Rate `4000`, fee `5000`, pick tomorrow and a time → **Send offer**. | Preview shows **Rp 45,000**. Banner: *Offer sent.* |
| A3 | Producer | **Activity → Needs me** | Select the offer → **Accept offer and schedule pickup**. | Status **Scheduled**. It moves to *Waiting on others* and the meeting point becomes visible. |
| A4 | Melati Waste Bank | **Activity → Needs me** | **Mark collected**. | Timeline advances to *Collected*. |
| A5 | Melati Waste Bank | **Activity → Needs me** | Weight `12.20`, **Choose scale photo…** (any JPEG/PNG under 5 MB) → **Submit measured weight**. | Preview shows **Rp 43,800**. Status **Weight review**. |
| A6 | Producer | **Activity → Needs me** | **View scale photo**, then **Confirm weight**. | Status **Verified**. |
| A7 | Melati Waste Bank | **Activity → Needs me** | Reference `TEST-001` → **Record payment**. | Status **Payment recorded**. |
| A8 | Producer | **Activity → Needs me** | **Acknowledge receipt**. | Status **Completed**. It appears under *Completed*, and **Impact** grows by **12.2 kg**. |

### Scenario B: Donation

Publish a **Donation** listing, for example `PET - XX`, 5 kg. As Melati, the rate and fee fields are hidden;
send an offer. Accept, collect and submit `4.80` kg with a photo. When the producer confirms, the pickup is
**Completed** immediately, with no payment steps, and Impact grows by 4.8 kg.

### Scenario C: Weight correction

Take a new Trade pickup to **Weight review**. As Producer, type a reason such as
`Scale display is unreadable` and click **Request correction**. As Melati, the reason is shown under
*Your turn*. Submit `9.60` kg and confirm as Producer. The payout uses 9.60 kg.

### Scenario D: Validation and rules

| Try | Expected |
| --- | --- |
| Publish with weight `0` or `abc` | A red banner explains the error. Nothing is saved. |
| Offer with a fee larger than the estimated value | Rejected with the maximum allowed amount. |
| Submit a weight whose payout would be negative | Blocked with an explanation instead of saving. |
| Choose a non-image file as the scale photo | Rejected: *Choose a valid JPEG or PNG.* |
| Two offers on one listing; accept one | Only one pickup is created. The listing leaves *Find material*. |
| Close and reopen the app | All records, references and Impact totals are still there (stored in Supabase). |
| Disconnect from the internet and press **Refresh** | A readable *Can't reach the database* message. Reconnect and press Refresh to recover. |

### Scenario E: Sign-up and private listings

| # | Do this | Expected result |
| --- | --- | --- |
| E1 | **Exit demo** (top right). **Create account** → **Producer**, name `Producer XX`, username `producer.xx`, a password of 8+ characters twice. | Home opens with your name at the top right instead of **Acting as**. *My listings* is empty: demo listings are not yours. |
| E2 | Publish a listing `Cans - XX`, then **Sign out**. | Back on the sign-in screen. |
| E3 | **Create account** → **Collector / waste bank**, name `Bank XX`, username `bank.xx`. | **Find material** shows every producer's listings, including `Cans - XX`. Send an offer. |
| E4 | Sign out, **Sign in** as `producer.xx` with a wrong password, then the right one. | Wrong password: *Username or password is incorrect.* Right one: the offer from `Bank XX` is under **Activity → Needs me**. |
| E5 | Sign out and **Try the demo** as Producer. | The demo producer does not see `Cans - XX` or its offer. |
| E6 | Try to create `producer.xx` again, a 2-character username, or two different passwords. | Each is refused with a clear message. |

### What to look for when grading

| Course requirement | Where it is shown |
| --- | --- |
| Working application | `ABAH.exe` from the release, Scenarios A to D |
| Database integration | Hosted PostgreSQL on Supabase via Npgsql. Data persists across restarts and computers. |
| External web API | Pickup area lookup (Open-Meteo Geocoding) and map preview (OpenStreetMap) on **My listings** |
| OOP and domain model | [Release design](docs/ABAH-Release-Design.md), [class diagram background](docs/ABAH-Project-Background.md), [`WasteListing` offer model](src/ABAH.Desktop/Models/WasteListing.cs) |
| Testing | [Black-box test sheet](docs/Module-10-Black-Box.md) |
| Consistency rules | One pickup per listing (unique index plus a transactional accept), positive weights, no negative payouts |

The black-box sheet has one row per case, with expected results and space for actual results.

---

## Deliverables

| # | Deliverable | Location | How to verify |
| --- | --- | --- | --- |
| 1 | Application executable | [Release `ABAH-win-x64.zip`](https://github.com/akhnafyooga/ABAH-junpro/releases/latest) → `ABAH.exe` | Double-click and complete Scenario A |
| 2 | Source code | This repository, [`src/ABAH.Desktop`](src/ABAH.Desktop) | `dotnet build ABAH.sln` |
| 3 | Database scripts | [`database/supabase_setup.sql`](database/supabase_setup.sql) (all-in-one) | Run in the Supabase SQL Editor ([Maintainer guide](#maintainer-guide)) |
| 4 | Installation guide | [Download and run](#download-and-run) | Fresh Windows PC, no installs |
| 5 | User guide | [User guide](#user-guide) and [Instructor guide](#instructor-guide) | Follow the scenarios |
| 6 | External web API | [Pickup area lookup](#architecture), `MainWindow.Geocoding.cs` | Scenario A1 |
| 7 | Design and OOP model | [`docs/ABAH-Release-Design.md`](docs/ABAH-Release-Design.md), [`docs/ABAH-Project-Background.md`](docs/ABAH-Project-Background.md) | Read alongside the code |
| 8 | Black-box test results | [`docs/Module-10-Black-Box.md`](docs/Module-10-Black-Box.md) | Fill in actual results and evidence |
| 9 | Submission record | [`docs/Module-10-MVP.md`](docs/Module-10-MVP.md) | Links to every item above |

---

## User guide

### Screen layout

- **Sidebar (left):** the pages. Small numbers show how many items are waiting for you.
- **Header (top):** the page title, **Refresh** (reloads from the database) and either your account name with
  **Sign out**, or in the demo **Acting as** (switches the demo role) with **Exit demo**.
- **Banner:** appears under the header after every action. Green means success, red means a problem to fix,
  amber means you're waiting on someone else.
- **List and detail:** most pages show cards on the left. Select one to see its details and actions on the right.

### Pages

| Page | Producer | Collector |
| --- | --- | --- |
| **Home** | Welcome, totals and a *Needs your action* list. Click a card to open it. | Same, for the collector's tasks. |
| **My listings / Find material** | Publish new material and see available listings. | Browse and search listings and send an offer. |
| **Activity** | Every offer and pickup, in three tabs: **Needs me**, **Waiting on others**, **Completed**. | Same, filtered to this collector's pickups. |
| **Impact** | Verified kilograms recovered, per material. | Same. |
| **Settings** | Your account (or the demo role), database connection info (no password) and credits. | Same. |

### Reading a pickup

Selecting a pickup on **Activity** shows:

1. **Title and status label**, for example *Scheduled*, *Weight review* or *Completed*.
2. **Timeline.** Trade: Offer → Scheduled → Collected → Weighed → Verified → Paid → Done. Donation skips
   Verified and Paid. Green ticks are finished steps, and an amber **!** marks a requested correction.
3. **Next step.** A green **Your turn** with one main button, or an amber *Waiting for…* line saying who acts next.
4. **Details:** collector, pickup time, area, meeting point (after acceptance), rate, fee, estimated and
   measured weight, payouts and the payment reference.

### Optional: WhatsApp button

If the environment variable `ABAH_DEMO_COLLECTOR_WHATSAPP` holds an international number (digits only, for
example `628123456789`), a scheduled Melati pickup shows **Chat with Melati Waste Bank on WhatsApp**.
It opens the chat in the browser, and nothing is sent automatically.

---

## Pickup lifecycle

```
                 producer accepts          collector              collector submits
  Pending  ───────────────────────▶  Scheduled ──────▶ Collected ──────────────────▶ Weight review
 (offer)     reserves the listing                                 kg + scale photo        │
                                                                                         │
             ┌──────────────── producer requests correction (reason) ◀────────────────┤
             ▼                                                                         │ producer
   Correction requested ── collector resubmits ──▶ Weight review                       │ confirms
                                                                                         ▼
                        Donation ─────────────────────────────────────────────────▶ Completed
                        Trade ──▶ Verified ── collector records ──▶ Payment ── producer ──▶ Completed
                                              payment reference      recorded   acknowledges
```

| Status | Who acts next | Action |
| --- | --- | --- |
| Pending | Producer | Accept offer |
| Scheduled | Collector | Mark collected |
| Collected | Collector | Submit measured weight and photo |
| Weight review | Producer | Confirm weight, or request correction |
| Correction requested | Collector | Submit corrected weight |
| Verified (Trade) | Collector | Record payment reference |
| Payment recorded | Producer | Acknowledge receipt |
| Completed | — | Counted in Impact |

**Money:** estimated payout = estimated kg × rate − fee. Final payout = measured kg × rate − fee. Decimal
arithmetic is used throughout, and ABAH never records a negative payout. Payment itself happens outside
the app; ABAH stores only the reference.

---

## Architecture

```
┌────────────────────────── ABAH.exe (Windows, self-contained) ──────────────────────────┐
│  WPF UI (.NET 10)                                                                    │
│   MainWindow.xaml(.cs)      pages, list/detail, timeline, forms, banner                 │
│   MainWindow.Geocoding.cs   pickup area lookup                                          │
│   Styles/Theme.xaml         forest-green / mint design system                           │
│   Views/SignInWindow        sign in, create account, or try the demo                    │
│   Data/AccountService.cs    PBKDF2 password hashing, sign-up and sign-in calls          │
│   Data/ConnectionConfig.cs  finds the database login (embedded at publish time)         │
│   Models/                   WasteListing offer model (Module 8 OOP domain)              │
└───────────────┬──────────────────────────────────────────────┬───────────────────────────┘
                │ Npgsql over TLS (port 5432)                   │ HTTPS
                ▼                                              ▼
   Supabase PostgreSQL (hosted)                     Open-Meteo Geocoding API (GeoNames data)
   role abah_app · row-level security               OpenStreetMap (map preview in the browser)
```

| Layer | Technology |
| --- | --- |
| UI | WPF on .NET 10 (`net10.0-windows`), C# |
| Data access | Npgsql 10, parameterised SQL, transactional state changes |
| Database | PostgreSQL hosted on Supabase |
| External API | Open-Meteo Geocoding (`geocoding-api.open-meteo.com`), restricted to Indonesia |
| Maps | OpenStreetMap, opened in the default browser |
| Packaging | `dotnet publish` single-file, self-contained, win-x64 |

**Consistency rules enforced by SQL.** Every state change is a single guarded `UPDATE` that only succeeds
from the expected state. Accepting an offer reserves the listing and schedules the pickup in one statement,
and the unique index `workflow_one_pickup` guarantees at most one active pickup per listing. Weights must
be positive, and a weight that would produce a negative payout is refused.

---

## Database

Everything is created by [`database/supabase_setup.sql`](database/supabase_setup.sql).

| Table | Purpose |
| --- | --- |
| `waste_listings` | Material, estimated kg, mode (Trade/Donation), pickup area, meeting point, `reserved` flag |
| `collectors` | Collector organisations (demo: Melati Waste Bank) |
| `workflow_offers` | Offer and pickup: rate, fee, scheduled time (UTC), status, measured kg, scale photo, correction reason, payment reference |
| `offers` | Module 8 offer table, kept for the original domain model; not used by the app |
| `accounts` | Sign-up accounts: username, display name, role (Producer/Collector), linked collector, password salt and hash |

`waste_listings.producer_id` links a listing to the producer account that published it. It is empty for
the shared demo producer.

**Access control.** The EXE logs in as the limited role **`abah_app`**. It can read listings and collectors
and insert/update listings and pickups. It **cannot** delete rows, change tables or read other data.
Row-level security is enabled on every table, so Supabase's public REST API (the `anon` and
`authenticated` roles) returns nothing.

**Passwords.** The app hashes each password with PBKDF2-SHA256 (210,000 iterations, random 16-byte salt)
before sending it. `abah_app` has no access to the `accounts` table at all: it can only call the functions
`abah_sign_up`, `abah_password_salt` and `abah_sign_in`, which run with the table owner's rights. So the
embedded login can't list users or read password hashes.

---

## Project structure

```
ABAH-junpro/
├── README.md                     this guide
├── ABAH.sln                      solution (WPF app)
├── src/ABAH.Desktop/             the application
│   ├── MainWindow.xaml(.cs)      pages and workflow UI
│   ├── MainWindow.Geocoding.cs   Open-Meteo place search
│   ├── Views/SignInWindow.xaml   sign-in, sign-up and demo entry
│   ├── Data/AccountService.cs    password hashing and account calls
│   ├── Data/ConnectionConfig.cs  database login lookup
│   ├── Models/                   WasteListing (OOP offer model), Session (who is signed in)
│   ├── Styles/Theme.xaml         colours, buttons, inputs
│   └── ABAH.Desktop.csproj
├── database/supabase_setup.sql   one-time database setup (tables, demo data, role, RLS, accounts)
├── scripts/Publish-ABAH.ps1      builds ABAH.exe and the release ZIP
├── docs/                         design, background, black-box sheet and QA screenshots, submission record
└── presentation/                 class presentation script (the slides are in Figma)
```

---

## Maintainer guide

### 1. Set up Supabase (once)

1. Create a project at [supabase.com](https://supabase.com) and choose a region close to Indonesia, such as Singapore.
2. Open `database/supabase_setup.sql` and replace `CHANGE_ME_STRONG_PASSWORD` with a long random password.
   Don't commit that change.
3. In Supabase, go to **SQL Editor → New query**, paste the script and click **Run**. The last result
   should list five tables with `rowsecurity = true`. The script is safe to run again, and running it on
   an existing project adds what is missing (for example the `accounts` table) without touching data or
   the `abah_app` password.

### 2. Create the release login file

1. In Supabase, go to **Connect** (or *Project Settings → Database*) → **Session pooler**, and note the
   host, port and project reference. The session pooler works on IPv4 networks; the direct host is IPv6-only.
2. Create **`scripts/supabase.local.txt`** (ignored by Git) with one line:

   ```
   Host=aws-0-<region>.pooler.supabase.com;Port=5432;Database=postgres;Username=abah_app.<project-ref>;Password=<abah_app password>;SSL Mode=Require
   ```

   Note the username format, `abah_app.<project-ref>`. Never put the `postgres` password here.

### 3. Build the release

```powershell
powershell -NoProfile -File .\scripts\Publish-ABAH.ps1
```

This writes `artifacts/ABAH-win-x64/ABAH.exe` (about 63 MB) and `artifacts/ABAH-win-x64.zip`. Run the EXE
once to check that the sign-in screen opens and **Try the demo** loads Home. Bump `<Version>` in
`src/ABAH.Desktop/ABAH.Desktop.csproj`, then create a GitHub release with the same tag (the current one is
`v1.1.0`) and upload the ZIP.

### Develop locally

Install the .NET 10 SDK. The app reads its connection in this order:
`ABAH_POSTGRES_CONNECTION` environment variable → connection embedded at publish → `abah.connection.txt`
next to the EXE.

```powershell
dotnet build ABAH.sln
$env:ABAH_POSTGRES_CONNECTION = 'Host=127.0.0.1;Port=5432;Database=abah;Username=postgres;Password=YOUR_LOCAL_PASSWORD'
dotnet run --project src/ABAH.Desktop
```

For a local PostgreSQL, run `database/supabase_setup.sql` there too.

### Rotate the database password

If the EXE or the password leaks, run `ALTER ROLE abah_app PASSWORD '<new>';` in Supabase, update
`scripts/supabase.local.txt`, publish again and replace the release ZIP. Old EXEs stop connecting.

---

## Troubleshooting

| Symptom | What to do |
| --- | --- |
| *Windows protected your PC* | Click **More info → Run anyway**. The EXE is unsigned. |
| Nothing happens for a few seconds on first launch | Normal. The single-file EXE unpacks itself the first time. |
| *Can't reach the database* | Check the internet connection, then press **Refresh**. Some campus networks block port 5432; try a phone hotspot. |
| *The database rejected ABAH's login* | The release password was rotated. Download the latest release. |
| *The database is not set up* | A maintainer must run `database/supabase_setup.sql` on the Supabase project. |
| *ABAH has no database connection* | You're running a development build. Use the release EXE, or see [Develop locally](#develop-locally). |
| Supabase project paused | Free projects pause after a week without use. A maintainer restores it from the Supabase dashboard. |
| *Location lookup is unavailable* | Type the pickup area by hand. Publishing still works. |
| *This action is no longer available* | Someone else already acted on this item. Press **Refresh**. |
| Only *Producer* in **Acting as** | The collectors table is empty. Re-run the setup script, which re-adds Melati. |
| *Accounts are not set up in the database yet* | A maintainer must re-run `database/supabase_setup.sql`. |
| *Username or password is incorrect* | Usernames ignore capital letters; passwords don't. There is no password reset yet, so create a new account. |

---

## Security and known limitations

ABAH is a classroom MVP. These limits are known and documented on purpose:

- **The demo is shared.** Anyone can open **Try the demo** and act as the demo Producer or as Melati. Use
  an account for anything you want kept apart.
- **Accounts are checked by the app.** Sign-in is real, but the rule that a producer only sees and approves
  their own listings is applied in the app's SQL, not by database policies tied to each user. There is no
  password reset or email verification yet.
- **The database login is inside the EXE.** It is a limited role (no deletes, no table changes, RLS on), but
  a determined user could extract it and edit workflow rows directly. The fix is to move the rules into
  database functions or an API. If needed, [rotate the password](#rotate-the-database-password).
- **No cancel, decline or withdraw actions yet.** A stalled pickup keeps its listing reserved, and losing
  offers stay hidden as *Pending*.
- **Correction history is not kept.** A corrected weight replaces the earlier one.
- **Scale photos are stored in the database** (up to 5 MB each). Supabase Storage would scale better.
- **Payments happen outside ABAH.** Only the reference is stored.

---

## Room for improvement

What we would build next, grouped the same way as in our presentation. Each item answers one of the
limitations above or something our testing showed.

| Area | Improvement | Why |
| --- | --- | --- |
| Security and accounts | An API between the app and the database | The database login would no longer ship inside the EXE, and every rule would be checked on the server. |
| Security and accounts | Database rules per signed-in user | Row-level security tied to the account, instead of ownership checks in the app's SQL. |
| Security and accounts | Password reset and email verification | Real accounts need a way back in and proof of the owner. |
| Pickup workflow | Cancel, decline and withdraw | A stalled pickup would release its listing, and losing offers would be closed instead of staying *Pending*. |
| Pickup workflow | A full correction history | Every submitted weight and correction reason would stay on the timeline. |
| Pickup workflow | CHECK constraints in the database | Weights, fees and states would be valid even for rows written outside the app. |
| Scale | Scale photos in Supabase Storage | Photos would move out of the database, which keeps it small and fast. |
| Scale | A mobile app for collectors | Collectors could weigh and photograph at the pickup instead of later at a PC. |
| Scale | Payments through a licensed gateway | The payout would be paid and confirmed in the app instead of a reference typed by hand. |

---

## Team

| Member | Role | Main work |
| --- | --- | --- |
| Akhnaf Fawzan Yogatrisna | Project lead and frontend | Architecture and design docs, WPF pages and pickup flow, area lookup, release |
| Rafi Busthami | Backend and database | PostgreSQL schema, workflow SQL and state rules, Supabase setup, accounts |
| Akmal Rafli Fauzan | App foundation and QA | WPF project and dashboard (MVVM, theme), contribution guide, black-box testing |

Work happens on feature branches named after their owner (for example `feature/dashboard.rafi`,
`feature/be.akmal`, `feature/module-8-offers.akhnaf`) with pull requests into `main`.

## Credits

- Place search: [Open-Meteo Geocoding API](https://open-meteo.com/en/docs/geocoding-api), data from [GeoNames](https://www.geonames.org/) (CC BY 4.0).
- Map preview: © [OpenStreetMap](https://www.openstreetmap.org/copyright) contributors.
- Database hosting: [Supabase](https://supabase.com). PostgreSQL driver: [Npgsql](https://www.npgsql.org/).
