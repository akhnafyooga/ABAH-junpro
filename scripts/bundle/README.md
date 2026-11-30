# ABAH - Aplikasi Penukar Limbah

Junior Project IUP, Group 3: Akhnaf Fawzan Yogatrisna, Rafi Busthami, Akmal Rafli Fauzan.

ABAH helps a household (the producer) and a waste bank (the collector) agree on recyclable waste: the producer
lists it, the collector offers a price and picks it up, and both confirm the weighed receipt.

## What is in this folder

| File | What it is |
| --- | --- |
| `ABAH.exe` | The app. Windows 10 or 11 (64-bit), nothing to install. |
| `ABAH-Demo.mp4` | A 2:41 screen recording of the app, from sign-in to a completed pickup. |
| `ABAH-Presentation.pdf` | Our 13-slide class presentation. |
| `README.md` | This guide. |

## Run the app

1. Make sure the PC is connected to the internet. The app uses a shared online database.
2. Double-click **`ABAH.exe`**. The first start can take a few seconds.
3. If Windows says *"Windows protected your PC"*, click **More info**, then **Run anyway**. The app is not
   code-signed because it is a student project.
4. On the sign-in screen, choose one:
   - **Try the demo**: no account needed. Switch between the two demo roles with **Acting as** at the top right.
   - **Create account**: pick Producer or Collector / waste bank, a username and a password of 8+ characters.

## Demo accounts

You don't need a username or password for the demo. Press **Try the demo**, then use **Acting as**:

| Role | Username | Password | Can do |
| --- | --- | --- | --- |
| Producer | Producer | None | Publish listings, accept offers, confirm or correct the weight, acknowledge payment |
| Collector | Melati Waste Bank | None | Browse listings, send offers, mark collected, submit weight and photo, record payment |

## Try one pickup in five minutes

| # | Acting as | Do this | You should see |
| --- | --- | --- | --- |
| 1 | Producer | **My listings**: material `Cardboard`, weight `12.50`, mode **Trade**, area `Bandung`, then **Publish listing** | *Listing published* |
| 2 | Melati Waste Bank | **Find material**: select it, rate `4000`, fee `5000`, a time tomorrow, then **Send offer** | Estimated payout **Rp 45,000** |
| 3 | Producer | **Activity**: **Accept offer and schedule pickup** | Status **Scheduled** |
| 4 | Melati Waste Bank | **Activity**: **Mark collected**, then weight `12.20` with any JPEG or PNG, then **Submit measured weight** | Payout **Rp 43,800** |
| 5 | Producer | **Activity**: **Confirm weight** | Status **Verified** |
| 6 | Melati Waste Bank | **Activity**: reference `TEST-001`, then **Record payment** | Status **Payment recorded** |
| 7 | Producer | **Activity**: **Acknowledge receipt** | Status **Completed**, and **Impact** grows by 12.2 kg |

The demo is shared by everyone, so give your material a unique name, such as `Cardboard - your initials`, and use
made-up data only.

## If something goes wrong

| You see | Do this |
| --- | --- |
| *Can't reach the database* | Check the internet connection and press **Refresh**. Some campus networks block it; try a phone hotspot. |
| *This action is no longer available* | Someone else already acted on that item. Press **Refresh**. |
| *Location lookup is unavailable* | Type the pickup area by hand. Publishing still works. |

## More

The source code, the full instructor guide, the engineering documentation and the test results are on GitHub:
<https://github.com/akhnafyooga/ABAH-junpro>
