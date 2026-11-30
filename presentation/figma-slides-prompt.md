# Prompt: ABAH class presentation in Figma

Build a 12-slide class presentation on a **new page named `ABAH - Class presentation`** in the same Figma
design file used for the Human Mobility deck (`ThEWqyjZTgXyducCv9UThA`). Don't touch the Human Mobility page.

This is **Group 3** presenting its project in **Junior Project IUP** class. It is not a pitch deck. Every fact below comes from the repo (github.com/akhnafyooga/ABAH-junpro) or
from tests we ran. Do not invent, round differently or add numbers. Items marked **[TEAM]** must be filled
in or confirmed by the team before presenting.

The talk is **10 minutes maximum, excluding Q&A**. Follow the timing in section 5.

---

## 1. Voice

- Write like a student explaining their own work to classmates and a lecturer: "we", plain verbs, short sentences.
- Each slide gets **one headline, and that headline is the point**, written as a sentence. Examples:
  "One pickup goes from offer to receipt on a single page." / "Every check passes on the current release."
- No label headlines such as "Introduction", "Tech Stack", "ERD", "OOP Implementation", "Testing", "Conclusion"
  or "Agenda". The required topics are covered, but the headline says something about them.
- No eyebrow labels, kickers or subtitles unless the slide plan asks for one.
- Body text: at most 3 short lines or 3 bullets per slide. If a screenshot or diagram already says it, leave it out.
- Banned words: leverage, seamless, robust, unlock, insights, journey, delve, powerful, cutting-edge,
  comprehensive, revolutionize, "in today's world", "let's dive in".
- No emoji, no icons standing in for words, no "Thank you!" slide and no "Questions?" slide.
- What we say out loud goes into **speaker notes**, not onto the slide. Notes are 2 to 4 sentences in the same
  student voice, and they name who speaks.
- Use plain hyphens, not en dashes or em dashes, in all slide text.

## 2. Visual style: modern "Truk Abah" brand

ABAH has its own brand, built around a mascot, **Truk Abah**, a small garbage truck that picks up
recyclables. The look is **modern and polished**: smooth flat vectors, soft depth and one clean typeface.
It must not look pixelated, retro, cartoon-outlined or like generic AI art.

### 2.1 Brand elements

- **Wordmark:** `abah` in lowercase, Plus Jakarta Sans ExtraBold, tight letter spacing, followed by a round
  emerald recycling badge (gradient emerald circle, white three-arrow loop).
- **Mascot, Truk Abah:** a short, rounded garbage truck seen from the side, facing right.
  - Cargo bin in an emerald gradient (`#3FC78D` to `#22936A`) with a white recycling disc and a small
    `ABAH` label. Cab in a forest gradient (`#1C5C45` to `#0E3B2C`) with a pale blue glass window.
  - Warm headlight with a soft glow, an amber beacon `#FFC857`, dark tyres with light hubs.
  - A soft blurred ground shadow under the wheels.
  - One Figma component set with variants: `driving` (soft speed lines), `loading` (rear door open,
    a box and a bottle in the air), `parked`, `on scale` (on a weighbridge with a dial).
- **The cast:** a kraft cardboard box, a PET bottle, an aluminium can, a cooking-oil jerrycan and a
  newspaper bundle, each in two or three flat tones with one highlight. No faces.
- **Places:** a kampung house, the Melati Waste Bank (white building, emerald striped awning, forest sign
  with editable text), a landfill heap and a weighbridge dial.
- **Progress track:** a slim 6 px track along the bottom with 12 stops. The finished part is emerald and the
  small `driving` truck sits at the current stop. Bottom-left `abah · Aplikasi Penukar Limbah`, bottom-right
  `03 / 12`, both small and muted.

### 2.2 Illustration rules

- Flat vector shapes with **no outlines**. Soft vertical gradients for the main bodies, one lighter
  highlight shape, and soft blurred shadows only.
- Rounded, friendly proportions, all from the palette below.
- Drawn as Figma vectors (SVG paths imported as editable layers). No raster or stock art.
- At most one large scene per slide. The ERD and OOP slides have none.

### 2.3 Palette, type and layout

- **Canvas:** 1920x1080. Background `#F6F8F4`. Two dark slides only, the title and the demo accounts slide,
  in forest `#0E3B2C`.
- **Colours:** ink `#10241B`, muted `#5E6B65`, faint `#8A968F`, hairline `#E3E9E5`, forest `#0E3B2C`,
  emerald `#2EA373`, deep green `#1E7F57`, mint `#E3F4EC`, amber `#FFC857` (the one warm accent). Status
  colours appear only where a status is named, copied from the app's chips: Pending `#8A6D00` on `#FBF1D6`,
  Scheduled `#1D4ED8` on `#E6F0FF`, Weight review `#B45309` on `#FDEBD3`, Correction `#BE123C` on `#FDE4EA`,
  Completed `#43524C` on `#EAEFED`.
- **Type:** **Plus Jakarta Sans** for everything (it was designed in Jakarta). Headlines Bold 60 px, -2%
  tracking. Body Regular or Medium 24 to 28 px. Big numbers ExtraBold 120 to 170 px. **IBM Plex Mono** only
  for the code on the OOP slide (no programming ligatures, so `<=` and `=>` stay readable).
- **Surfaces:** white cards with 20 to 28 px corners, a 1 px `#E6ECE8` hairline and a soft shadow
  (forest at 10%, 16 px down, 40 px blur). Figures sit in summary cards: muted label on the left, bold value
  on the right, hairline dividers. Statuses and tags are rounded chips, as in the app.
- **Screenshots:** in a card frame with 20 px corners and the soft shadow. No device mockups or window
  chrome (the title bar is already cropped off). Callouts are a 2.5 px emerald leader with a ring dot and a
  white label chip.
- **Diagrams:** soft mint ellipses and white table cards, emerald relationship lines with crow's feet, grey
  dashed lines for the Module 8 table.
- **Do not use:** thick outlines, hard offset shadows, dotted receipt leaders, monospace body text, pixel or
  retro effects, glassmorphism, glow blobs, 3-card or 4-card icon grids, stock photos, realistic or 3D
  illustrations, mixed illustration styles, drawn human characters (UML stick-figure actors are fine), or
  centred text everywhere.
- Layouts are asymmetric. Keep 120 px side margins and keep content above the progress track.

## 3. Assets (upload these, do not recreate them)

Real screenshots of the release build, captured at 1791x977 with synthetic demo data, in
`presentation/screenshots/`:

| File | What it shows |
| --- | --- |
| `01_home_producer.png` | Home as Producer: welcome bar, 4 totals, "Needs your action" list of 3 |
| `02_activity_review_producer.png` | Activity, Needs me tab, Aluminium cans in Weight review: timeline, "Your turn", Confirm weight |
| `03_publish_geocoding_producer.png` | Publish form with a live Open-Meteo result for "Sleman" |
| `04_offer_form_collector.png` | Collector's offer form: Rp 4,000/kg, Rp 5,000 fee, live payout Rp 35,000 |
| `05_correction_collector.png` | Collector sees the producer's correction reason, amber "!" on the Weighed step |
| `06_completed_receipt_collector.png` | Completed Newspaper pickup: all 7 steps ticked, 19.4 kg, payout Rp 25,100 |
| `07_impact.png` | Impact: 34 kg recovered, 2 completed pickups, per-material bars |

Crop screenshots to the part the slide is about. Don't upscale them past 100%.

## 4. Facts

**The app.** Windows desktop app that connects waste producers with local collectors. A producer lists
recyclable material (Trade or Donation), a collector proposes a pickup, and both follow one shared pickup to a
verified weight and a receipt. Theme: Climate Action (SDG 13).

**Team and roles.**
- Akhnaf Fawzan Yogatrisna, project lead and frontend: architecture and design docs, the WPF pages and pickup
  flow, area lookup, the release.
- Rafi Busthami, backend and database: the PostgreSQL schema, the workflow SQL and state rules, the Supabase
  setup, accounts.
- Akmal Rafli Fauzan, app foundation and QA: the WPF project and dashboard (MVVM, theme), the contribution guide,
  black-box testing.

**Tech stack.**
- C# on .NET 10 with WPF (`net10.0-windows`)
- Npgsql 10.0.3 with parameterised SQL
- PostgreSQL hosted on Supabase: session pooler, TLS required, limited role `abah_app`, row-level security on all 5 tables
- Open-Meteo Geocoding API (GeoNames data) and an OpenStreetMap preview
- Released as one self-contained `ABAH.exe` (62.5 MB, no install), on GitHub release `v1.0.0`
- Git and GitHub with feature branches and pull requests

**Database (ERD).**
- `waste_listings`: `listing_id` PK, `demo_key`, `material_type`, `estimated_weight_kg`, `mode`,
  `pickup_area`, `pickup_instructions`, `reserved`
- `collectors`: `collector_id` PK, `demo_key`, `name`
- `workflow_offers`: `id` PK, `listing_id` FK, `collector_id` FK, `rate`, `fee`, `scheduled_at`, `status`,
  `actual_kg`, `evidence`, `correction`, `payment_reference`, `completed_at`
- `offers` (Module 8): `offer_id` PK, `listing_id` FK, `collector_id` FK, `proposed_price`, `pickup_fee`,
  `pickup_schedule`, `status`
- Relationships: `waste_listings` 1 to many `workflow_offers`, `collectors` 1 to many `workflow_offers`, and the
  same for `offers`.
- Rules: the partial unique index `workflow_one_pickup` allows at most one non-Pending pickup per listing.
  `estimated_weight_kg > 0`, `actual_kg > 0`, `rate >= 0`, `fee >= 0`, and `status` is one of 8 values.

**Use cases.**
- Actors: Producer, Collector (Melati Waste Bank), and Open-Meteo as an external system.
- Producer: Publish listing (includes Look up pickup area, which uses Open-Meteo), Accept offer, Confirm weight,
  Request correction, Acknowledge receipt.
- Collector: Browse and search listings, Send offer, Mark collected, Submit weight with scale photo,
  Record payment reference.
- Both: View Activity, View Impact, Switch demo role.
- Donation extends Confirm weight: it completes the pickup directly, with no payment steps.

**Pickup states.** Pending → Scheduled → Collected → Weight review (⇄ Correction requested) → Verified →
Payment recorded → Completed. Donation goes Weight review → Completed.

**OOP.**
- **Encapsulation:** `WasteListing.CreateOffer(...)` (`Models/WasteListing.cs`) validates the collector, the price
  (positive, 2 decimals), the fee (0 to price) and a future time before it returns an `Offer`. `Offer` is a
  nested `sealed` class with an `internal` constructor and get-only properties, and `Status` is always
  `"Pending"`, so an invalid offer can't be created. `Models/Session` has a private constructor, so a session
  only exists through `Session.Demo()` or `Session.ForAccount(...)`, which validates the role and collector (the
  slide uses this in place of ConnectionConfig). `ConnectionConfig` is an `internal static` class that hides
  where the database login comes from (`Source` has a `private set`).
- **Inheritance:** `abstract class ObservableObject : INotifyPropertyChanged` is the base of
  `DashboardViewModel`. `MainWindow : Window` is split into `partial` classes (`MainWindow.Geocoding.cs`).
- **Polymorphism and interfaces:** three `IValueConverter` implementations (`StatusToBrushConverter`,
  `IncomeToBrushConverter`, `PercentToStarConverter`). The `DemoRole` record overrides `ToString()` so screen
  readers read the role name.
- **Design model (Module 8):** `User`, `UserRole` enum, `WasteListing`, `Offer`, `WeightVerification` and
  `Transaction` in `program.cs`. The release merged pickup, verification and transaction into one
  `workflow_offers` record with a status, so one pickup is one row.

**Testing.**
- **Automated SQL checks:** 26 checks of the app's exact SQL against a real PostgreSQL 16, all passing. Features
  not built yet (cancel/decline, correction history, password reset, database CHECKs) are listed as limitations.
- **Pages:** in the v1.1.0 EXE on the hosted database, all 8 pages load (Home, Listings, Activity and Impact for
  both the producer and the collector).
- **Accounts:** 12 of 12 checks pass (sign-up, sign-in, duplicate usernames, private listings).
- **Expected values:** estimate 12.50 kg x Rp 4,000 - Rp 5,000 = Rp 45,000. Measured 12.20 kg gives Rp 43,800.
- **Concurrency:** two producers accepting different offers at the same time gives exactly 1 pickup.
- **Permissions:** as `abah_app`, DELETE, DROP TABLE, INSERT into collectors and reading `offers` are all
  blocked (4 of 4).
- **Release test:** `ABAH.exe` extracted from the ZIP into an empty folder, with no environment variable,
  connects to Supabase. Settings shows "Built into this release".
- **Black-box sheet:** 11 cases, BB01 to BB11, in `docs/Module-10-Black-Box.md`. **[TEAM]** run them and fill in
  pass/fail before presenting. Don't show results that weren't run.

**Accounts.** The app opens on a sign-in screen. **Create account** makes a Producer or Collector / waste bank
account (username, 8+ character password, PBKDF2-hashed); a producer sees only their own listings.
**Try the demo** needs no account, and **Acting as** at the top right switches between the demo roles:

| Account | Type | Password | Can do |
| --- | --- | --- | --- |
| Producer | Waste producer | none | Publish listings, accept offers, confirm or correct weight, acknowledge payment |
| Melati Waste Bank | Collector | none | Browse listings, send offers, collect, submit weight and photo, record payment |

The hosted demo data starts with two listings (PET bottles 15.5 kg, Cardboard 30 kg) and the collector
Melati Waste Bank. The database login is built into the EXE and never shown.

## 5. Slide plan and timing (9:50 total, 10 s spare)

| # | Slide | Time | Speaker |
| --- | --- | --- | --- |
| 01 | Title | 0:20 | Akhnaf |
| 02 | Introduction | 1:00 | Akhnaf |
| 03 | Meet ABAH | 0:50 | Akhnaf |
| 04 | One pickup, one page | 0:50 | Akhnaf |
| 05 | Task distribution | 0:40 | Akhnaf |
| 06 | Tech stack | 0:50 | Rafi |
| 07 | ERD | 1:00 | Rafi |
| 08 | Use case diagram | 1:00 | Rafi |
| 09 | OOP implementation | 1:10 | Akmal |
| 10 | Testing | 1:10 | Akmal |
| 11 | Demo accounts | 0:30 | Akmal |
| 12 | Try it | 0:30 | Rafi |

Each person presents their own area: Akhnaf 3:40 (product and frontend), Rafi 3:20 (backend and database), Akmal 2:50 (OOP, testing and accounts). **[TEAM]** swap speakers as you like, but keep the times. If there is a live demo, take it from slide 03 and
keep it under 1:00.

**01 · Title (dark slide)**
- Large `abah` wordmark with the recycling badge. Headline: **ABAH: weigh it, agree on it, recycle it.**
- Amber chip `Junior Project IUP · Group 3`. Team: Akhnaf Fawzan Yogatrisna · Rafi Busthami · Akmal Rafli Fauzan
- Hero on the right: Truk Abah (`loading`) next to a kampung house, a box and a bottle in the air, on a soft
  dark hill. No small track truck on this slide.

**02 · Introduction**
- Headline (two lines, full width): **Recyclable waste ends up in landfill because producers and collectors
  can't find each other.**
- The highlight is the evidence: three white stat cards in a row, each with a big number (ExtraBold 112 px), one
  line of meaning and its source under a hairline:
  `33.7%` of Indonesia's 69.9 million tonnes of waste in 2023 was not managed properly (Minister of Environment
  and Forestry, SIPSN; Kontan, 16 July 2024) · `36.6%` of that waste is plastic, paper, metal or glass that can be
  sold (SIPSN national composition 2024; GoodStats, 20 April 2025) · `16,981` waste banks already exist to buy it
  (KLHK performance report 2023; GoodStats, 17 December 2024).
- Under the cards, `ABAH closes the gap:` and three items in a row, each with a cast item in a mint disc:
  Producers list recyclable material · Collectors propose a pickup · Both agree on a weighed receipt. On the
  right a small Truk Abah `on scale` captioned `With ABAH: weighed, agreed, paid`.

**03 · Meet ABAH**
- Headline: **Meet ABAH: one app where a producer and a collector agree on every kilo.**
- Left: `08_sign_in.png` in a screenshot card, captioned `The first screen: sign in, create an account, or try
  the demo`.
- Right: `What it solves`, three rows, each a cast icon in a mint disc, the problem in grey and the answer in ink:
  Producers and collectors can't find each other → Producers list material with a real pickup area. Collectors
  browse and send an offer with their price. · The weight and the price are argued over → The collector submits
  the measured kilos with a scale photo. The producer confirms or asks for a correction. · Nobody knows who acts
  next → Every pickup follows one line of eight steps, and the app tells each person when it is their turn.
- Bottom: eight step chips in a row, amber for the producer and mint for the collector: 1 Publish · 2 Offer ·
  3 Accept · 4 Collect · 5 Weigh · 6 Confirm · 7 Pay · 8 Done, with the legend `Amber: producer · Mint: collector`.

**04 · One pickup, one page**
- Headline: **One pickup goes from offer to receipt on a single page.**
- `02_activity_review_producer.png` large, with callout chips `7-step timeline`, `Who acts next`,
  `One main action`. A can peeks over the top-right corner.
- Right column crops: `04_offer_form_collector` (live payout preview) and `05_correction_collector`
  (with a `Correction requested` chip).

**05 · Task distribution**
- Headline: **Three of us, one area each.**
- One white row card per member, in the order Akhnaf, Rafi, Akmal: cast item in a mint disc, name, role chip,
  and one line of concrete work from section 4.

**06 · Tech stack**
- Headline: **C# and WPF on the desktop, PostgreSQL in the cloud.** Top-right: `62.5 MB` with
  `One EXE, nothing to install`.
- Scene on a soft ground line: Truk Abah (`driving`) carrying three white crate cards `C# · .NET 10`, `WPF`,
  `Npgsql 10`. A dashed emerald line with the chip `Npgsql over TLS` leads to the waste bank signed
  `Supabase PostgreSQL`, with the chip `abah_app role · RLS on all tables`. A dotted `HTTPS` path goes up to
  an `Open-Meteo Geocoding` card.

**07 · ERD**
- Headline: **Every pickup is one row in workflow_offers.**
- Five table cards with PK/FK chips. `workflow_offers` is highlighted in mint with an emerald border.
  Emerald crow's-foot lines from `waste_listings` and `collectors`; grey dashed lines to `offers`, which is
  dimmed with the caption `Module 8 table, kept for the domain model`.
- `accounts` (account_id, username, display_name, role, FK collector_id, password_salt, password_hash) sits
  under `waste_listings`: one account owns many listings through the new FK `waste_listings.producer_id`, and a
  collector account links to zero or one `collectors` row.
- Chip under `workflow_offers`: `Unique index: at most 1 active pickup per listing`.

**08 · Use case diagram**
- Headline: **Producer and collector take turns until the receipt is done.**
- System boundary card `ABAH`. Producer (left, with the house) and Collector, Melati Waste Bank (right, with
  the parked truck), as stick-figure actors. Open-Meteo as a `«system»` actor linked to Look up pickup area.
  `«include»` from Publish listing to Look up pickup area. `«extend»` from Complete as donation to Confirm
  weight. Both actors link to the shared Sign up or sign in, View Activity, View Impact and Switch demo role
  along the bottom.

**09 · OOP implementation**
- Headline: **An offer can't exist unless CreateOffer says it's valid.**
- Left: a dark code card `Models/WasteListing.cs` in IBM Plex Mono with syntax colours, showing the shortened
  `WasteListing`, the 4 checks in `CreateOffer` (highlighted band) and the nested `sealed class Offer` with its
  `internal` constructor. 19 lines.
- Right: Encapsulation, Inheritance and Polymorphism, each with one sentence from section 4 and keyword chips.

**10 · Testing**
- Headline: **Every check passes on the current release.**
- Left: a mint card with `8 / 8` and `pages load for both roles in the v1.1.0 EXE: Home, Listings, Activity and
  Impact, on the hosted database.`, with Truk Abah `parked`. Only current results, no history.
- Right: summary card: SQL checks `26 / 26 pass`, Trade payout `Rp 43,800`, Two accepts at the
  same time `1 pickup`, abah_app permission tests `4 / 4 blocked`, Account checks `12 / 12 pass`, Release EXE from an empty folder
  `Connects`, Black-box run of the Trade flow by QA `11 / 11 pass`. One line under it lists what is not built yet (README limitations).

**11 · Demo accounts (dark slide)**
- Headline: **Sign up for your own account, or try the demo.**
- Two white account cards (Producer with the house, Melati Waste Bank with the bank): Username, Password
  `None`, How to sign in `Try the demo, then Acting as`, and Can do.
- Under them: `Own account: Create account → Producer or Collector / waste bank, a username and an 8+ character
  password. Producers see only their own listings.`

**12 · Try it**
- Headline: **Download the EXE and run the Trade scenario in five minutes.**
- Download card: `github.com/akhnafyooga/ABAH-junpro/releases/latest`, three numbered steps (download the ZIP, extract and double-click ABAH.exe, press Try the demo or create an
  account), a QR code to
  the release page (checked module by module against the encoder), and the credits
  `Open-Meteo Geocoding (GeoNames data) · © OpenStreetMap contributors · Supabase`.
- Right, top: `Our box's receipt` and the QA-run receipt card (Material (QA run) Kardus Bekas · Estimated 12.50 kg ·
  Rate Rp 4,000 / kg · Pickup fee Rp 5,000 · Measured 12.20 kg · Payout Rp 43,800 in green).
- Right, bottom: Truk Abah parked at the waste bank, whose sign reads `12.2 kg recovered`. No small track truck.

## 6. Before finishing

- Check every number against section 4.
- Check that no slide has more than one headline, no label headings and no more than 3 lines of body text.
- Check that the palette, Plus Jakarta Sans and the Truk Abah design are identical on every slide, that the
  track truck moves one stop per slide, and that nothing is centred by default.
- Check the speaker-note timings add up to 9:50 or less.
- List every **[TEAM]** item that is still open before handing over the deck.
