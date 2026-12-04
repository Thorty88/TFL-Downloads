# TFL user guide

[Deutsch](Handbuch.md)

## Create storage locations

1. Open Storage locations and enter a location name or shelf number.

2. Example: Enter Basement / Rack A / Shelf 03. The slashes group the location into sections.

3. Select Add new location. The location appears in the list and is available when storing a spool.

### Example

One location is named Basement / Rack A / Large shelf.

![TFL application · Create storage locations](screenshots/marked/fachkapazitaet.png)

[1] Enter the location name.

[2] Set the capacity to five spools.

[3] Save the new location.

### Result

The saved location appears in the location picker.

## Register and find a spool

1. Open Goods receipt and enter the manufacturer, material and colour. Choose a storage location if available.

2. Example: Save a blue PLA spool. TFL assigns its spool number.

3. Open Stock and search for the spool number. The matching row appears in the table. Drag the right edge of a column heading to resize it.

### Example

A blue PLA spool contains 1,000 g of filament and costs EUR 19.99.

![TFL application · Register and find a spool](screenshots/marked/guide-receipt.png)

[1] Enter the manufacturer, material and colour.

[2] Add net weight and purchase price.

[3] Register the spool.

![TFL application · Register and find a spool](screenshots/marked/guide-stock-columns.png)

[1] Drag the highlighted column divider.

### Result

The saved spool has its own ID and can be found using search.

## Manage a spool

1. Select the spool by its number in Stock.

2. Example: When moving the spool, select the new location in Details and record the move.

3. Check its location in Stock. History lists the bookings for this spool.

4. To record usage, enter only the grams used and select Record usage. For a measured remaining quantity, enter the grams left and choose Set remaining weight. Check the updated weight.

### Example

Record 200 g used on a spool with 1,000 g remaining.

![TFL application · Manage a spool](screenshots/marked/guide-stock.png)

[1] Select the spool and read its remaining weight.

[2] Enter the grams used and record usage.

### Result

Stock shows 800 g left. The usage is recorded in its history.

## Calculate print costs

1. Open Print costs and choose the printer profile. Check power draw and electricity rate.

2. Example: For a two-hour print using 100 g of PLA, enter that duration, filament weight and material price.

3. Check the breakdown. At an average of 250 W and 0.35 per kWh, electricity costs about 0.18 in the calculation currency.

### Example

A 20-hour order uses an average 250 W at EUR 0.35/kWh.

![TFL application · Calculate print costs](screenshots/marked/kalkulation.png)

[1] Read the cost breakdown and final order total here.

### Result

5 kWh costs EUR 1.75. Material and machine costs appear separately.

## Back up and restore stock

1. Open Settings and find Backup. The current backup folder is shown. Select Choose backup folder to change it.

2. Before reorganising stock, select Back up now. Check the confirmation and the new .sqlite file in the backup folder.

3. To restore an earlier stock database, check the backup date, enable Replace stock with backup, select Restore backup and choose the file. Restoring replaces the active stock database.

4. Open Stock and look up a spool that existed at the time of the backup.

### Example

Back up your stock before rearranging a rack.

![TFL application · Back up and restore stock](screenshots/marked/guide-backup.png)

[1] Choose a backup folder here.

[2] Create a backup with Back up now.

[3] Confirm replacement before restoring a backup.

### Result

After Back up now, a confirmation appears and the folder contains a new backup file.

## Create a location series

1. Open Storage locations. In Create a series of locations enter Basement for Rack, A for Level and Shelf for Compartment.

2. Enter 01 and 03 as the start and end. Check that the preview contains exactly three names, from Basement / A / Shelf 01 to Basement / A / Shelf 03. The leading zero is preserved.

3. If a location already exists, the whole series is held back. If only Shelf 01 exists, change the start to 02 to create the two missing locations.

4. Select Create series. The status shows how many locations were created. They can now be selected when storing a spool.

### Example

Rack Basement, level B, compartment Shelf, from 01 to 03.

![TFL application · Create a location series](screenshots/marked/serie-ebene-b.png)

[1] Change only the level to B. The other fields keep their values.

[2] Check the preview for shelves 01 through 03.

### Result

The preview contains exactly three locations. All three are selectable after saving.

## Set up printer costs and electricity

1. Open Print costs, select a currency and expand Edit printer profile and electricity rate. Use the same currency for the printer and electricity.

2. Enter a profile name and average printing power. At 250 W, one hour uses 0.25 kWh. Enter the price per kWh and save the electricity rate.

3. Enter purchase price, average daily printing hours and depreciation years. For daily hours divide total printing hours by all calendar days in your sample, including idle days.

4. A printer costing EUR 1,469 at 6.74 hours per day over three years spreads its cost over about 7,380 hours. Save the profile. A 20-hour job should show EUR 3.98 for the machine and EUR 1.75 for electricity at EUR 0.35/kWh.

5. To budget for maintenance, enter a percentage in the profile. Check the Maintenance line for the amount calculated on this job’s material, electricity and machine costs.

### Example

EUR 1,469 purchase price, 6.74 hours per day, depreciation over three years.

![TFL application · Set up printer costs and electricity](screenshots/marked/druckerprofil.png)

[1] Enter average power, purchase price, daily hours and depreciation years.

[2] Check maintenance and the electricity rate.

### Result

For 20 hours TFL allocates about EUR 3.98 in machine costs.

## Calculate filament and failed print allowance

1. Read the total grams for the job from your slicer. For several materials, note the grams for each one.

2. Select a stock spool or manually enter its purchase price and the net filament weight. For example, enter EUR 19.99 and 1,000 g. Exclude the empty spool.

3. Enter 400 g used. Material is 400 / 1,000 × EUR 19.99, rounded to EUR 8.00. Add another filament line for a second colour with its own weight.

4. Open Labour profile and pricing at the top and enter 20 for failed print allowance. Save the profile to reuse it. Check the separate EUR 1.60 charge. Entering zero removes this allowance.

### Example

Use 400 g from a 1,000 g spool costing EUR 19.99 and enter a 20% allowance.

![TFL application · Calculate filament and failed print allowance](screenshots/marked/guide-filament.png)

[1] Enter the grams used for the job.

[2] Enter the purchase price and net weight of the purchased spool.

![TFL application · Calculate filament and failed print allowance](screenshots/marked/profil-verkauf.png)

[1] Set the hourly rate in the labour profile.

[2] Set the failed print allowance as a percentage of filament cost.

[3] Select the selling method and value, then save the profile.

### Result

Material is about EUR 8.00 and the separate failed print allowance is EUR 1.60.

## Labour, copies and selling price

1. Enter days, hours and minutes for the entire job. If four parts print together in six hours, enter 0 days, 6 hours, 0 minutes and 4 copies.

2. Under Labour profile and pricing, save a named labour profile with an hourly rate. Enter optional preparation and finishing minutes above beside the job duration. The profile stores the hourly rate. Thirty minutes at EUR 24 per hour adds EUR 12 to the job.

3. Enter packaging and purchased parts separately. Check the cost per copy before setting your sale price.

4. At EUR 10 per copy, a 20% markup gives EUR 12. A 20% margin gives EUR 12.50 because it is a share of the sale price. A multiplier of 1.82 gives EUR 18.20. A fixed addition of EUR 1.82 gives EUR 11.82.

5. Enter tax last. Four copies at EUR 12 each before 19% tax total EUR 57.12.

### Example

Save a Workshop profile at EUR 24/hour, 20% filament allowance and a 1.85 multiplier. Enter 30 labour minutes for this job above.

![TFL application · Labour, copies and selling price](screenshots/marked/profil-verkauf.png)

[1] Set the hourly rate in the labour profile.

[2] Set the failed print allowance as a percentage of filament cost.

[3] Select the selling method and value, then save the profile.

### Result

Labour costs EUR 12. At EUR 10 cost per copy a 1.85 multiplier gives EUR 18.50 before tax.

## Connect the AMS printer

1. Open AMS, then Connect AMS. Have the printer’s IP address, serial number and LAN access code ready. Open the model-specific help if needed.

2. Enter the address and LAN code. Select Save address and LAN code to keep them even when the printer is offline. Next time the saved code is already filled in and masked. To connect, select Check printer. Compare the identity with your device and fill in the serial number if it is missing.

3. For a first connection, check the code against the printer display. Once the identity matches, trust and connect. After successful authentication Windows stores credentials for this printer.

4. When reconnecting to the same device, check the prefilled details. If another device appears, check its IP before entering a code.

### Example

The screenshot uses the example address 192.0.2.10. Enter the actual address shown on your printer.

![TFL application · Connect the AMS printer](screenshots/marked/guide-connection.png)

[1] Enter your printer’s IP address here.

[2] Check the printer and verify its identity.

![Saved example connection after restart](screenshots/marked/ams-saved.png)

[1] Saved address. [2] Masked LAN code. [3] Save both values on this PC.

5. Select the saved printer and choose Delete saved connection. Check the address in the confirmation. Cancel keeps the connection. Delete connection removes the saved address and LAN code for this connection from this PC.

![Select saved connection](screenshots/marked/ams-loeschen-auswahl.png)

[1] Open the deletion dialog for the displayed address.

![Confirm deletion](screenshots/marked/ams-loeschen-bestaetigen.png)

[1] Cancel to keep the connection. [2] Delete the selected connection.

### Result

Once connected, TFL shows the AMS units and slots reported by the printer.

## Report a reproducible issue

1. Open Report an issue. Name the affected function in the title, for example “Location missing after restart”. Use sample data to reproduce it.

2. Describe the expected and actual result. List the exact actions: create a location, enter its name, save, close TFL, reopen. This lets the team repeat the same steps.

3. If you want attribution, fill in the optional name. It appears as a footer and will be visible to everyone in a public report.

4. Include a screenshot or log only if needed. Attachments are for the TFL team. Check the public text for personal information, consent and send. To review it first, save the text as a file.

### Example

For example, list the steps after which a location went missing. Optionally add your name.

![TFL application · Report a reproducible issue](screenshots/marked/meldedialog.png)

[1] Enter a descriptive short title.

[2] Describe the steps and the expected and actual outcome.

[3] An optional name appears in the report footer.

### Result

An optional name appears as a footer in the saved or submitted report.

## Location capacity and full shelves

1. Open Storage locations and enter a location name.

2. Leave Spools per location empty for one spool. For a large compartment enter 5 and select Add new location. For a series, capacity applies to each new location.

3. To change capacity, select an existing location, edit the limit and save the selected location. Move excess spools before reducing the limit.

4. Select the destination when registering a spool. If it is full, your entries are kept. Choose another destination. The same limit applies when moving spools.

### Example

A large shelf with capacity 5 already holds five spools.

![TFL application · Location capacity and full shelves](screenshots/marked/fachkapazitaet.png)

[1] Enter the location name.

[2] Set the capacity to five spools.

[3] Save the new location.

![TFL application · Location capacity and full shelves](screenshots/marked/fach-belegt.png)

[1] Check the selected destination shelf.

[2] The message explains why the booking was stopped.

### Result

The sixth spool is refused. Location full appears and five spools remain in that location.

## Repeat a series and configure suggestions

1. Open Create a series of locations. Enter Basement, A, Shelf, 01 and 03. Check the three names and create them.

2. Change only level A to B. Rack, compartment, range and capacity are retained. Check the new names and confirm again.

3. Reset clears the entries. Type Ba under Rack and accept Basement with Tab or Enter. Use the arrow to view suggestions or type a new name.

4. Expand Suggestion options. Enter A-D for Level and 00-20 for both range fields. Save suggestions. Empty options use existing names. You can still type values outside the suggested range.

### Example

Create Basement / A / Shelf 01–03 and change the level to B for the next series.

![TFL application · Repeat a series and configure suggestions](screenshots/marked/serie-ebene-b.png)

[1] Change only the level to B. The other fields keep their values.

[2] Check the preview for shelves 01 through 03.

![TFL application · Repeat a series and configure suggestions](screenshots/marked/serie-optionen.png)

[1] Set ranges for level, start and end.

[2] Save the suggestion ranges.

[3] Clear the series entry fields here.

### Result

Six shelves have been created. After a reset, the previous rack name can be suggested again.

## Filter the warehouse journal

1. Open Warehouse journal. From starts at the first day of this month and To at today.

2. To inspect one day, use the calendars to select that same day in both fields. Move the start back for older entries.

3. Search by spool ID, person, location or action. A usage entry shows grams used and the remaining weight before and after the booking.

4. If a row is missing, clear the search and check the date range. Both boundary dates are included.

### Example

On 4 December 2026 the range runs from 1 to 4 December. A sample spool changed from 1,000 g to 800 g.

![TFL application · Filter the warehouse journal](screenshots/marked/journal-monatsanfang.png)

[1] From shows the first day of the month.

[2] To shows today’s date.

[3] The second line shows usage and remaining weight before and after the entry.

### Result

The entry shows 200 g used and both remaining quantities with units.

## Register a spool from an AMS slot

1. Select the occupied slot in AMS or the unlinked spool under Open tasks. Check material and colour. If the spool already exists, select it and link it.

2. For a new spool select Add to stock. Review the prefilled goods receipt fields and optionally add net weight and price.

3. Check the current location directly above Register spool, for example AMS 1 · Slot A3. Save when the details match.

4. After physically removing the spool, select a location in the storage task and confirm Store. Choose a free location if the first is full.

### Example

A new white PLA spool occupies the third slot of the first AMS unit.

![TFL application · Register a spool from an AMS slot](screenshots/marked/guide-tasks.png)

[1] Use this action to register a new AMS spool.

[2] For an existing spool, select the stock entry and link it.

![TFL application · Register a spool from an AMS slot](screenshots/marked/ams-standort.png)

[1] Check device and slot before registering: AMS 1, slot A3.

[2] Register the spool with that assignment.

### Result

The spool is registered in stock. During receipt its location reads AMS 1 · Slot A3.

## Save a QR label

1. Select the spool by number in Stock. For a shelf, open Storage locations and select its full location.

2. Open QR label in Details and check the caption in the preview to distinguish spool and shelf labels.

3. Select Save PDF and choose the file and destination. Open the PDF to check it, then print at 100% scale.

### Example

Select the blue PLA spool and open its spool label.

![TFL application · Save a QR label](screenshots/marked/guide-label.png)

[1] Check the QR code and spool ID in the preview.

[2] Save the checked label as a PDF.

### Result

The saved PDF contains the QR code and caption for that spool.

## Select a local user profile

1. Open the profile selector at the lower left and choose Create or edit profiles.

2. Choose New profile, enter a display name and save. To rename an existing profile, select it first.

3. Check the active name at the lower left before recording a transaction. Then open the warehouse journal and check who made the entry.

### Example

Create the display name Workshop to record entries under that name.

![TFL application · Select a local user profile](screenshots/marked/guide-user.png)

[1] Choose a new or existing profile.

[2] Enter the display name.

[3] Save and activate the profile.

### Result

The active name appears at the lower left. New journal entries are attributed to it.

## Check the version and update

1. Open Settings, then About TFL. Compare the installed version with the one you expect.

2. Select Check for updates. If an update is available, review its release notes before downloading.

3. Select Download. Once complete, select Install and restart. After restart check the version at the lower left.

### Example

Open About TFL to check the currently installed version before updating.

![TFL application · Check the version and update](screenshots/marked/guide-about.png)

[1] Read the installed version here.

[2] Start the update check here.

### Result

After a successful update, the displayed version matches the version you downloaded.

