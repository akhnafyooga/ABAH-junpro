# Module 10 Minimum Viable Product

| Submission item | Deliverable | Evidence status |
| --- | --- | --- |
| Application | [Windows x64 release: `ABAH-win-x64.zip` → `ABAH.exe`](https://github.com/akhnafyooga/ABAH-junpro/releases/latest) (v1.1.0) | Use the same release tag for evaluation. Capture the sign-in screen and Home opening on a PC with no installs. |
| Accounts | [Accounts and roles](../README.md#about-abah), [Scenario E](../README.md#scenario-e-sign-up-and-private-listings), [`AccountService.cs`](../src/ABAH.Desktop/Data/AccountService.cs) | Capture Create account, a refused wrong password, and a producer's *My listings* showing only their own listings. **Try the demo** keeps the shared roles for presenting. |
| Installation and database | [Download and run](../README.md#download-and-run), [hosted database](../README.md#database) and [`supabase_setup.sql`](../database/supabase_setup.sql) | Capture the Settings page showing *Source: Built into this release*, and the Supabase table list with RLS on. |
| User guide | [User guide](../README.md#user-guide) and [Instructor guide](../README.md#instructor-guide) | Capture the completed Trade pickup on Activity → Completed and the Impact total. |
| External web API | [Pickup area lookup](../README.md#architecture) (Open-Meteo Geocoding, OpenStreetMap preview) | Capture a search result, the selected map preview and a successful manual entry. |
| OOP and domain model | [Design](ABAH-Release-Design.md), [original class diagram](ABAH-Project-Background.md), [encapsulated offer model](../src/ABAH.Desktop/Models/WasteListing.cs) | Explain how the domain informed the production workflow. The original offer class is retained from Module 8. |
| Black-box results | [Test sheet](Module-10-Black-Box.md) | Run 1 (Trade flow, 11 of 11 passed) is recorded with screenshots in [`testing/`](testing/). Record the remaining cases after execution. |

This is the GitHub submission record. Transfer these links and the observed test results into the
official course worksheet. Check the official Lab 10.2 example for any differences in the required
result fields.
