# Module 10 Black Box Test Sheet

Test the extracted release without relying on source code or database edits for
the test actions. The release connects to the hosted Supabase database; use synthetic data
and unique material names. Record the release tag, Windows version, tester and date. Use
the packaged start and setup instructions in the [README](../README.md).

| ID | Steps and inputs | Expected result | Actual result | Status | Evidence |
| --- | --- | --- | --- | --- | --- |
| BB01 | Extract the ZIP on a Windows x64 PC with nothing installed and double-click `ABAH.exe`. | Home opens, listings load from the hosted database and both demo roles are available. Settings shows *Built into this release*. | The app opened and connected to the database (run 1, check 1). | Pass | [01](testing/01_Home_Producer_dashboard.png) |
| BB02 | Publish 12.50 kg Trade. Offer Rp 4,000/kg and Rp 5,000 fee. Accept, mark collected and submit 12.20 kg with a sample JPEG. Confirm, record TEST-001 and acknowledge receipt. | Estimated net Rp 45,000, final net Rp 43,800, one Completed pickup and +12.20 kg Impact. | Estimated payout Rp 45,000, confirmed payout Rp 43,800, status Completed and Impact +12.2 kg (run 1, checks 2 to 11). | Pass | [02 to 19](#run-1-trade-flow) |
| BB03 | Publish Donation, accept a future pickup, collect and submit 4.80 kg with a photo. Confirm. | Rate and fee are zero. Confirmation completes the pickup and adds 4.80 kg without payment. | | Not run | |
| BB04 | Submit 10.00 kg. Request correction with a reason, then submit 9.60 kg and confirm. | Collector sees the reason, and the final amount uses the revised weight. | | Not run | |
| BB05 | Try zero weight, a negative fee, a past pickup time and an invalid image on the matching forms. | Each invalid action is rejected and does not advance the workflow. | | Not run | |
| BB06 | Submit two offers on one listing. Accept one. Refresh and try the competing offer from another open session if visible. | Only one pickup is scheduled. The second acceptance cannot reserve the listing. | | Not run | |
| BB07 | After BB02, close the app, relaunch with the same database and reopen Transactions and Impact. | Completed record, reference and weight totals persist. | | Not run | |
| BB08 | Enter Bandung and search. Check the selection, choose another result and open its map preview. | Top result is selected, alternate selection fills the area, and the preview opens the selected public area. | | Not run | |
| BB09 | Block only the geocoding site (or use an unknown place name), search a city, then publish with a manually entered area. | An understandable lookup message appears, and the manual listing can be published. | | Not run | |
| BB10 | At 1280 × 720 and 125% scaling, use Tab to navigate options, inputs and actions. | Required controls remain reachable by keyboard and scrolling. | | Not run | |
| BB11 | Disconnect from the internet and press Refresh, then reconnect and press Refresh again. | A readable *Can't reach the database* message appears, and Refresh restores the page without restarting. | | Not run | |
| BB12 | Create a Producer and a Collector account. Publish as the producer, offer as the collector, sign in to the producer with a wrong and then the right password, then open **Try the demo** as Producer. | Wrong password is refused. The producer sees the collector's offer. The demo producer does not see that listing. Duplicate usernames and mismatched passwords are refused. | | Not run | |

## Run 1: Trade flow

Tester: Akmal Rafli Fauzan (QA). Screenshots are in [testing/](testing/). Result: 11 of 11 checks passed.

| # | Check | Screenshots | Status |
| --- | --- | --- | --- |
| 1 | The app opens and connects to the database. | [01](testing/01_Home_Producer_dashboard.png) | Pass |
| 2 | Producer publishes a listing, including the pickup area lookup. | [02](testing/02_Publish_listing_find_pickup_area.png), [03](testing/03_Publish_listing_meeting_point.png), [04](testing/04_Listing_published.png) | Pass |
| 3 | The meeting point stays hidden until an offer is accepted. | [05](testing/05_Melati_listing_detail_no_meeting_point.png), [08](testing/08_Producer_pending_offer_review.png) | Pass |
| 4 | Collector sends an offer with an estimated payout of Rp 45,000. | [06](testing/06_Melati_offer_estimated_payout.png), [07](testing/07_Offer_sent.png) | Pass |
| 5 | Producer accepts the offer and the pickup is scheduled. | [08](testing/08_Producer_pending_offer_review.png), [09](testing/09_Offer_accepted_scheduled.png) | Pass |
| 6 | The collector sees the meeting point only after acceptance. | [10](testing/10_Melati_meeting_point_visible.png) | Pass |
| 7 | Collector marks it collected, then submits 12.2 kg with a photo. | [11](testing/11_Marked_collected.png), [12](testing/12_Melati_measured_weight_and_photo.png), [13](testing/13_Weight_submitted.png) | Pass |
| 8 | Producer checks and confirms the weight; payout Rp 43,800. | [14](testing/14_Producer_weight_review_payout.png), [15](testing/15_Weight_confirmed.png) | Pass |
| 9 | Collector records the payment with a reference. | [16](testing/16_Melati_payment_reference.png), [17](testing/17_Payment_recorded.png) | Pass |
| 10 | Producer acknowledges the payment; status Completed. | [18](testing/18_Receipt_acknowledged_completed.png) | Pass |
| 11 | Impact increases by 12.2 kg. | [19](testing/19_Impact.png) | Pass |

## Recording results

Set each case to Pass, Fail or Blocked after execution and describe what
actually happened. For failures, attach a screenshot or short clip, note the
test record ID and file a linked issue with steps to reproduce. Retest after
fixes and record the release or commit used. Keep passwords and personal
addresses out of attachments.
