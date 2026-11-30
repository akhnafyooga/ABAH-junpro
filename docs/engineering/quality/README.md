# App foundation, testing and QA

**Owner:** Akmal Rafli Fauzan, app foundation and QA.
**Covers:** the WPF project foundation the app grew from, how we test (automated SQL checks, the black-box
sheet, the release check), how to run each test, the results, and the gaps the tests report.

## Project foundation

The first WPF project and dashboard set up the structure the app still uses:

| Part | Where | Role |
| --- | --- | --- |
| MVVM base | [`ViewModels/ObservableObject.cs`](../../../src/ABAH.Desktop/ViewModels/ObservableObject.cs) | Abstract base that implements `INotifyPropertyChanged`; [`DashboardViewModel`](../../../src/ABAH.Desktop/ViewModels/DashboardViewModel.cs) inherits it. |
| Converters | [`Converters/`](../../../src/ABAH.Desktop/Converters) | Three `IValueConverter` classes (status colour, income colour, percentage to stars) used by the dashboard view. |
| Theme | [`Styles/Theme.xaml`](../../../src/ABAH.Desktop/Styles/Theme.xaml) | The forest-green and mint design system, later extended for the whole app. |
| Manifest | [`app.manifest`](../../../src/ABAH.Desktop/app.manifest) | DPI awareness so the app is sharp at 125% scaling. |

These are also the inheritance and polymorphism examples on the OOP slide.

## How we test

| Layer | What | Where | Result |
| --- | --- | --- | --- |
| Database and workflow | The app's exact SQL, run as the real `abah_app` login against a real PostgreSQL | [`tests/ABAH.SqlChecks`](../../../tests/ABAH.SqlChecks) | 38 / 38 pass, 5 known gaps reported |
| Whole app, by hand | Black-box cases BB01 to BB12 on the release | [`docs/Module-10-Black-Box.md`](../../Module-10-Black-Box.md) | Run 1, Trade flow: 11 / 11 pass, with 19 screenshots in [`docs/testing/`](../../testing) |
| Release | The EXE from the ZIP, in an empty folder, against the hosted database | Black-box BB01 | Connects; Settings shows *Built into this release* with SSL required; all 8 pages load for both roles |

We do not mock the database. The bug that made four of eight pages fail to load in an early version (an
unbound SQL parameter) only showed up against a real PostgreSQL, so every check runs against one.

## SQL checks

[`tests/ABAH.SqlChecks/Program.cs`](../../../tests/ABAH.SqlChecks/Program.cs) copies each statement from
`MainWindow.xaml.cs` and runs it the way the app does.

| Suite | Checks | What they prove |
| --- | --- | --- |
| Workflow SQL | 22 | The full Trade flow (estimated Rp 45,000, measured 12.20 kg, payout Rp 43,800), donation, correction, two parallel accepts give one pickup, a fee above the value and a negative payout are refused, meeting point hidden until acceptance, Activity queries for both roles |
| `abah_app` permissions | 4 | The EXE's login cannot delete rows, drop a table, add a collector directly or read `accounts` |
| Accounts | 12 | Sign-up for both roles, duplicate and invalid usernames, unknown roles, salt lookup, right and wrong password hash, listing ownership, and that another producer cannot accept the owner's offer |

**Run them** on a local, disposable database (the tool refuses any other host, because it writes test rows):

```powershell
createdb abah_test
dotnet run --project tests/ABAH.SqlChecks -- "Host=127.0.0.1;Port=5432;Database=abah_test;Username=postgres;Password=YOUR_LOCAL_PASSWORD"
```

It runs `database/supabase_setup.sql` twice (to prove it is safe to re-run), then the checks, and ends with:

```
Workflow SQL: 22 / 22 pass
abah_app permissions: 4 / 4 pass
Accounts: 12 / 12 pass
Total: 38 / 38 pass, 5 known gaps listed
```

The exit code is 0 only when every check passes.

**Known gaps** are printed as `[GAP ]` and not counted, because they are features we have not built yet, not
bugs in what we built: no cancel or decline state, losing offers stay *Pending*, correction history is not kept,
the database does not enforce the order of states, and a completed receipt can still be edited by the app's
login. They are listed under *Room for improvement* in the README.

## Black-box testing

The sheet has one row per case with steps, expected result, actual result, status and evidence. Run 1 covers the
full Trade flow in 11 checks, each linked to its screenshots. To record a new run: execute the steps on the
release EXE, fill in *Actual result* and *Status* (Pass, Fail or Blocked), attach a screenshot for every failure
and note the release tag.

## Adding a check

1. Copy the statement you changed from `MainWindow.xaml.cs` into the constants at the top of `Program.cs`.
2. Add a `Check("what it proves", condition)` in the right section.
3. Run the tool on a fresh local database and keep the summary at all-pass before opening a pull request.
