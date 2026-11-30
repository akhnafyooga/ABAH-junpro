# Frontend and user flow

**Owner:** Akhnaf Fawzan Yogatrisna, project lead and frontend.
**Covers:** why a desktop app, the screens and the pickup flow, how each page is built, the design system,
the area lookup, accessibility, and how to run the client.

## Why a Windows desktop app

The course stack is C# with WPF. The release is one self-contained `ABAH.exe` (about 63 MB) with the .NET
runtime and the database connection built in, so a lecturer double-clicks it and nothing else needs installing.

## Screens

| Screen | Where | What it does |
| --- | --- | --- |
| Sign in | [`Views/SignInWindow.xaml`](../../../src/ABAH.Desktop/Views/SignInWindow.xaml) | **Sign in**, **Create account** (Producer or Collector / waste bank) or **Try the demo**. Errors are shown inline, not in pop-ups. |
| Home | `BuildDashboardAsync` in [`MainWindow.xaml.cs`](../../../src/ABAH.Desktop/MainWindow.xaml.cs) | Welcome bar, four totals and a *Needs your action* list. Every card opens the item on Activity. |
| My listings / Find material | `BuildListingsAsync`, `PublishForm`, `OfferForm` | Producers publish; collectors browse and send an offer with a live payout preview. |
| Activity | `BuildActivityAsync`, `NextStep`, `AddActions`, `Timeline` | Every pickup in three tabs: **Needs me**, **Waiting on others**, **Completed**. |
| Impact | `BuildImpactAsync` | Verified kilograms per material from completed pickups. |
| Settings | `BuildSettings` | The signed-in account or demo role, the connection source (never the password) and credits. |

The header shows the page title and **Refresh**. In the demo it also shows **Acting as** and **Exit demo**; with
an account it shows the account name and **Sign out** instead
([`MainWindow.xaml`](../../../src/ABAH.Desktop/MainWindow.xaml)).

## The pickup flow on screen

One pickup is one page. Selecting it on Activity shows:

1. **Status and timeline.** `Timeline(status, donation)` draws Offer → Scheduled → Collected → Weighed →
   Verified → Paid → Done; a donation skips Verified and Paid. A requested correction shows an amber **!**.
2. **Next step.** `NextStep(row)` decides from the status and the current role whether it is *your turn*, and
   returns the sentence shown in the green (your turn) or amber (waiting) box. The same function feeds the
   sidebar badges and the Activity tabs, so the three never disagree.
3. **One main action.** `AddActions` adds only the button that fits the status and role: Accept, Mark
   collected, Submit weight, Confirm or Request correction, Record payment, Acknowledge receipt.

| Status | Producer sees | Collector sees |
| --- | --- | --- |
| Pending | **Accept offer and schedule pickup** | Waiting for the producer |
| Scheduled | Waiting, plus the optional WhatsApp button | **Mark collected** and the meeting point |
| Collected / Correction | Waiting | **Submit measured weight** with a scale photo |
| Weight review | **Confirm weight** or **Request correction** with a reason | Waiting |
| Verified | Waiting | **Record payment** with a reference |
| Payment recorded | **Acknowledge receipt** | Waiting |

After every action, `RunAsync` disables the form, saves, reloads the same pickup, moves to the tab it now
belongs to and shows a green banner. A failed save keeps the form and shows a red banner with a readable
message from `Error(ex)`.

## Forms and validation

- **Publish:** material, weight (positive number), mode (Trade or Donation), area, optional meeting point.
- **Offer:** rate and fee are hidden for a donation. The payout preview updates while typing, and a fee above
  the estimated value is refused before saving.
- **Weight:** the measured kilograms and a scale photo. The preview turns red if the payout would be negative,
  and submitting is refused. The photo must be a real JPEG or PNG (checked by its first bytes) under 5 MB
  (`AddWeightForm`).
- Times are entered in WIB and stored in UTC; decimals use a dot.

## Area lookup (external web API)

`AddAreaLookup` in [`MainWindow.Geocoding.cs`](../../../src/ABAH.Desktop/MainWindow.Geocoding.cs) calls the
Open-Meteo Geocoding API, restricted to Indonesia (`countryCode=ID`), with an 8-second timeout. The top result is
preselected, and **Preview area on map** opens the chosen place on OpenStreetMap in the browser. If the lookup fails
or finds nothing, the producer types the area by hand and can still publish.

## Design system

[`Styles/Theme.xaml`](../../../src/ABAH.Desktop/Styles/Theme.xaml) holds the forest-green sidebar, mint selected
states, card and list styles, and four button styles (Primary, Secondary, Danger, Ghost). Status chips use one
colour per status, matching the slides. Pages are built in code from small helpers (`Card`, `Pill`, `Field`,
`Hint`, `MasterDetail`) so every list and detail page has the same layout.

## Accessibility

Every input has an accessible name (`AutomationProperties.Name`), the role selector reads out the role because
`DemoRole` overrides `ToString()`, and all actions are reachable by keyboard. The black-box sheet checks this at
1280 × 720 and 125% scaling (BB10).

## Run the client

```powershell
dotnet build ABAH.sln
$env:ABAH_POSTGRES_CONNECTION = 'Host=127.0.0.1;Port=5432;Database=abah;Username=postgres;Password=YOUR_LOCAL_PASSWORD'
dotnet run --project src/ABAH.Desktop
```

Run [`database/supabase_setup.sql`](../../../database/supabase_setup.sql) on that database first.
