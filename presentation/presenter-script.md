# ABAH class presentation: presenter script

Junior Project IUP, Group 3. Thirteen slides, 9:50 without Q&A. The slides and these notes live in the Figma
file, page *ABAH - Class presentation*; the speaker notes under each slide match this script word for word.

## How the talk works

- **One story.** We follow one real cardboard box, *Kardus Bekas*, 12.5 kg, from a house to a waste bank. It
  comes from our QA run: offer Rp 4,000/kg minus a Rp 5,000 fee, measured 12.2 kg, paid Rp 43,800. Every
  speaker points back to this box, so the audience never loses the thread.
- **Three voices, one mind.** Akhnaf explains *why* and *what the user sees*. Rafi explains *how it is built
  underneath*. Akmal proves *that it cannot go wrong and that it works*. Each speaker ends by handing over.
- **Pace.** About 110 to 125 words a minute. If you run long, say only the three column titles on slide 12.

| # | Slide | Speaker | Time | Requirement |
| --- | --- | --- | --- | --- |
| 01 | Title | Akhnaf | 0:20 | |
| 02 | Introduction | Akhnaf | 1:00 | 1. Brief introduction |
| 03 | Meet ABAH | Akhnaf | 0:50 | 1. Brief introduction (the app and what it solves) |
| 04 | One pickup, one page | Akhnaf | 0:50 | 1. Brief introduction (flow and function) |
| 05 | Task distribution | Akhnaf | 0:40 | 2. Task distribution |
| 06 | Tech stack | Rafi | 0:50 | 3. Tech stack |
| 07 | ERD | Rafi | 1:00 | 4. ERD |
| 08 | Use case diagram | Rafi | 0:50 | 4. Use case diagram |
| 09 | OOP implementation | Akmal | 1:00 | 5. OOP implementation |
| 10 | Testing | Akmal | 1:00 | 6. Application testing |
| 11 | Demo accounts | Akmal | 0:30 | 7. Demo accounts |
| 12 | Room for improvement | Akmal | 0:30 | |
| 13 | Try it | Rafi | 0:30 | |
| | **Total** | Akhnaf 3:40 · Rafi 3:10 · Akmal 3:00 | **9:50** | |

## Script

### 01 · Title (Akhnaf, 0:20)
**Cue:** stand left of the screen; gesture to the truck when you say "follow one box".

> Good morning. We are Group 3: I'm Akhnaf, with Rafi and Akmal. Today we will follow one cardboard box, twelve
> and a half kilos, from a house to a waste bank, and show you every part of ABAH it passes through.

### 02 · Introduction (Akhnaf, 1:00)
**Cue:** walk the three cards left to right, one number each, and let each number land before reading its line.
Pause after "the match, and trust", then sweep the "ABAH closes the gap" row.
**They must remember:** the waste and the buyers both exist; ABAH supplies the match and a weighed receipt.

> First, why it matters. In 2023 Indonesia produced 69.9 million tonnes of waste, and the ministry itself says
> 33.7 percent of it was not managed properly. Look at the second number: more than a third of our waste, 36.6
> percent, is plastic, paper, metal or glass, material people will actually pay for. And the third: 16,981 waste
> banks already exist to buy it. So the supply exists and the buyers exist. What is missing is the match, and
> trust, because today the weight and the price are agreed by word of mouth. That is the gap ABAH closes:
> producers list material, collectors propose a pickup, and both agree on a weighed receipt.

### 03 · Meet ABAH (Akhnaf, 0:50)
**Cue:** gesture at the sign-in screenshot, then take the three rows on the right top to bottom (grey line is the
problem, black line is how ABAH solves it), and finish with a sweep along the eight step chips.
**They must remember:** each problem from slide 02 has one concrete answer in the app.

> So, meet ABAH, Aplikasi Penukar Limbah. It is a Windows app, and this is the first screen: sign in, create an
> account, or try the demo. It solves the three problems we just saw. Finding each other: producers list material
> with a real pickup area, and collectors browse and send an offer. The weight: the collector submits the measured
> kilos with a scale photo, and the producer confirms or asks for a correction. And who acts next: every pickup
> follows the eight steps at the bottom, and the app tells you when it is your turn.

### 04 · One pickup, one page (Akhnaf, 0:50)
**Cue:** tell the box's journey first, then follow the three callouts top to bottom and the two crops on the right.
**They must remember:** two people take turns, and the page always shows whose turn it is.

> Now our box. The producer published it, Melati offered 4,000 rupiah a kilo, and the producer accepted. Only then
> could the collector see the meeting point. They picked it up and weighed it, 12.2 kilos, with a scale photo. This
> is the page the producer sees at that moment, here for a pickup of cans: the timeline at the top, a green box
> saying Your turn, and one main button, Confirm weight. Then the collector records the payment and the producer
> confirms it arrived. On the right: the payout before offering, and a correction with its reason.

### 05 · Task distribution (Akhnaf, 0:40)
**Cue:** look at Rafi on "Rafi, show them"; Rafi steps forward as the slide changes.

> Three of us built this, one area each. I led the project and the architecture and built the WPF pages and the
> pickup flow you just saw. Rafi owned the backend: the database, the rules that guard every step, the Supabase
> setup and the accounts. Akmal built the app's foundation and the dashboard, and tested everything. Rafi, show
> them what is under the hood.

### 06 · Tech stack (Rafi, 0:50)
**Cue:** point at the truck's crates (C#, WPF, Npgsql), then along the dashed line to Supabase, then up to
Open-Meteo. Tap "62.5 MB" when you say it.

> Thanks. On the desktop it is C# on .NET 10 with WPF, talking to PostgreSQL through Npgsql. We started with a
> local database, but then you would need to install PostgreSQL just to grade us, so we moved it to Supabase. Now
> the whole app is one EXE, 62.5 megabytes: double-click and it runs. It connects over TLS as a limited login
> called abah_app, not as the owner, and row-level security is on for every table. When a producer types Bandung,
> we ask the Open-Meteo geocoding API, so the area is a real place.

### 07 · ERD (Rafi, 1:00)
**Cue:** circle workflow_offers, tap the unique-index chip, then move to accounts at the bottom left.
**They must remember:** one pickup is one row, and the database itself makes a double booking impossible.

> Under the hood, our box is exactly one row in workflow_offers. Its status column carries the whole journey,
> Pending to Completed, so no two tables can ever disagree. A listing can get many offers, but a partial unique
> index allows only one active pickup per listing, and accepting is a single SQL statement. So if two people press
> Accept at the same moment, you still get one pickup, and we tested exactly that. New in the final version is
> accounts: a producer owns listings through producer_id, and a collector account points to its own collectors
> row. The app reaches accounts only through three database functions, so even our own app cannot read a password
> hash.

### 08 · Use case diagram (Rafi, 0:50)
**Cue:** left column for the producer, right column for the collector, then the dashed «include» and «extend».

> This is the same journey as a use case diagram. Both actors start by signing up or signing in. The producer, on
> the left, publishes a listing, which includes looking up the area through Open-Meteo, accepts an offer, confirms
> the weight or requests a correction, and acknowledges receipt. The collector, on the right, browses, sends an
> offer, marks it collected, submits the weight and photo, and records the payment. Complete as donation extends
> Confirm weight. Akmal will show how the code makes sure none of this goes wrong.

### 09 · OOP implementation (Akmal, 1:00)
**Cue:** point at the highlighted four `if` lines while you list the checks, then at `internal Offer(...)`.

> Thanks. Remember the 4,000 rupiah offer on our box? It can only exist because CreateOffer accepted it. That is
> the only way to get an Offer, and it checks four things: a real collector, a positive price with at most two
> decimals, a fee between zero and the price, and a pickup time in the future. The Offer constructor is internal,
> so nothing can skip those checks. That is encapsulation, and Session works the same way: its constructor is
> private, so a session only comes from Demo or ForAccount. For inheritance, our view models extend the abstract
> ObservableObject. For polymorphism, three converters share one IValueConverter interface, and DemoRole overrides
> ToString.

### 10 · Testing (Akmal, 1:00)
**Cue:** say "8 / 8" pointing at the mint card, then run down the right card row by row.
**They must remember:** these are results on the release they will download, not on a lab copy.

> So does it work? These are the results on the release we hand in, v1.1.0. All eight pages load for both roles
> on the real hosted database. We test the app's real SQL against a real PostgreSQL, with no mocks, and 22 of 22 workflow
> checks pass. The payout for our box comes out at exactly 43,800 rupiah. Two accepts at the same moment give one
> pickup. The app's login is blocked from four of four forbidden actions, like deleting rows. 12 of 12 account
> checks pass, and the release EXE connects from an empty folder. And I ran the full Trade flow by hand: 11 of 11,
> with a screenshot for every step.

### 11 · Demo accounts (Akmal, 0:30)
**Cue:** point at "Try the demo, then Acting as" on both cards.

> You can sign up, but you do not need to. Press Try the demo: no username, no password. Acting as, at the top
> right, switches between the demo producer and Melati Waste Bank, so one person can play both sides of our box's
> journey. With real accounts, a producer only ever sees their own listings.

### 12 · Room for improvement (Akmal, 0:30)
**Cue:** one column at a time, reading only the bold item names; do not read the grey lines.
**They must remember:** we know exactly what is missing, and each item comes from our own testing.

> Testing also showed us what is missing. For security: an API, so the database login no longer ships in the
> EXE, rules per user, and password reset. For the workflow: cancel and decline, a correction history, and rules
> inside the database. And to scale: photos in storage, a mobile app for collectors, and real payments. Rafi will
> close.

### 13 · Try it (Rafi, 0:30)
**Cue:** hold for the QR code, then point at "Our box's receipt" and finish on the waste bank sign.

> Scan the code, download the ZIP and double-click ABAH.exe. The README has a 15-minute instructor guide with the
> expected value for every step. And this is where our box ended: 12.5 kilos listed, 12.2 on the scale, 43,800
> rupiah paid, and 12.2 kilos that did not go to landfill. Thank you, we are happy to take questions.

## Q&A preparation

Answer as the owner of the area. If unsure, hand it over: "Rafi built that part."

| Likely question | Who | Answer |
| --- | --- | --- |
| Why a desktop app and not a website? | Akhnaf | The course stack is C# with WPF. We made it one EXE with nothing to install, so it is as easy to run as opening a link. |
| What if the collector lies about the weight? | Akhnaf | They must attach a photo of the scale. The producer sees it and can request a correction with a reason; nothing moves on until the producer confirms. |
| Why doesn't ABAH move the money itself? | Akhnaf | Handling payments needs a licensed gateway. ABAH records the payment reference and the producer confirms it arrived, so both sides have a receipt. |
| The database password is inside the EXE. Isn't that unsafe? | Rafi | It is a limited role, abah_app: it cannot delete rows, change tables, or read the accounts table, and row-level security is on. If it leaks we rotate the password and republish. The next step is an API in between. |
| How are passwords stored? | Rafi | Never in plain text. The app hashes them with PBKDF2-SHA256, 210,000 iterations and a random 16-byte salt, and only the hash is sent. The app can only call three functions to sign up and sign in. |
| How do you stop two collectors getting the same box? | Rafi | A partial unique index allows one active pickup per listing, and accepting reserves the listing and schedules the pickup in a single statement. We tested two accepts at the same moment: one pickup. |
| Why Supabase? | Rafi | It is hosted PostgreSQL with TLS, so the lecturer installs nothing, and we keep using plain SQL through Npgsql. |
| What happens if Open-Meteo is down? | Rafi | The producer types the area by hand and can still publish. |
| Where is inheritance really used? | Akmal | ObservableObject is an abstract base class that implements INotifyPropertyChanged; DashboardViewModel inherits it. MainWindow and SignInWindow extend WPF's Window. |
| How did you test without mocking? | Akmal | We ran the app's exact SQL, as the app's own login, against a real PostgreSQL database (tests/ABAH.SqlChecks), then ran the release EXE against the hosted database, plus a manual black-box run with screenshots in docs/testing. |
| What is not finished? | Akmal | Go back to slide 12. The most important is an API between the app and the database; then cancel and decline, a correction history, password reset and CHECK constraints. All of it is in the README under Room for improvement. |
| What would you build first? | Rafi | The API, because it removes the database login from the EXE and lets every rule be checked on the server and per user. |

## Sources for the figures on slide 2

- 69.9 million tonnes of waste in 2023, 33.72% not managed properly: Minister of Environment and Forestry Siti
  Nurbaya Bakar, citing SIPSN, reported by Kontan, 16 July 2024.
  <https://nasional.kontan.co.id/news/menteri-lhk-jumlah-timbunan-sampah-nasional-tahun-2023-capai-699-juta-ton>
- 36.6% plastic, paper, metal or glass (plastic 19.64%, paper and cardboard 11.16%, metal 3.43%, glass 2.37%),
  national composition 2024 from SIPSN, reported by GoodStats, 20 April 2025.
  <https://data.goodstats.id/statistic/39-sampah-indonesia-adalah-sisa-makanan-r1vK4>
- 16,981 waste banks in 2023, from the KLHK 2023 performance report, reported by GoodStats, 17 December 2024.
  <https://goodstats.id/article/omset-bank-sampah-di-ri-nyaris-tembus-13-miliar-rupiah-pada-2023-BbOaQ>

The box figures (12.5 kg, Rp 4,000/kg, Rp 5,000 fee, 12.2 kg, Rp 43,800) come from the QA run recorded in
[docs/Module-10-Black-Box.md](../docs/Module-10-Black-Box.md).

## Before the day

- Fill in the full student IDs for Rafi and Akmal on slide 01.
- Rehearse once with a timer; the target is 9:50 and the hard limit is 10:00.
- Have the release EXE open on the presenting laptop, at the sign-in screen, in case a live demo is asked for.
