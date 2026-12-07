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

When a spool is linked to an AMS slot, the remaining weight updates while Stock is open. If the printer reports 83% for a 1,000 g spool, the table shows “≈ 830” and spool details show “≈ 830 g”. The search text stays in place.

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

1. Open Storage locations. Select Location series, then enter Basement for Rack, A for Level and Shelf for Compartment.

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

[1] Enter average power consumption and the electricity rate per kWh.

[2] Check purchase price, daily print hours, depreciation years and maintenance.

### Result

For 20 hours TFL allocates about EUR 3.98 in machine costs.

## Calculate filament and failed print allowance

1. Read the grams per print plate from your slicer. Enter each colour separately. TFL multiplies the weight by the number of plates.

2. Enter the purchase price and net filament weight, for example EUR 19.99 and 1,000 g. Leave an unknown price blank. Calculate shows the known costs and “Total pending – spool price missing”. Enter 0 to calculate with a zero price for this spool.

3. Enter 400 g used. Material is 400 / 1,000 × EUR 19.99, rounded to EUR 8.00. Add another filament line for a second colour with its own weight.

4. Open Labour profile and pricing at the top and enter 20 for failed print allowance. Save the profile to reuse it. Check the separate EUR 1.60 charge. Entering zero removes this allowance.

### Example

Use 400 g from a 1,000 g spool costing EUR 19.99 and enter a 20% allowance.

![TFL application · Calculate filament and failed print allowance](screenshots/marked/guide-filament.png)

[1] Enter the grams used per print plate.

[2] Enter the purchase price and net weight of the purchased spool.

![TFL application · Calculate filament and failed print allowance](screenshots/marked/profil-verkauf.png)

[1] Set the hourly rate in the labour profile.

[2] Set the failed print allowance as a percentage of filament cost.

[3] Select the selling method and value, then save the profile.

### Result

Material is about EUR 8.00 and the separate failed print allowance is EUR 1.60.

## Labour, copies and selling price

1. Enter the print time for one plate. If four identical parts print together in six hours, enter 6 hours and 1 copy. Enable “Show price per part” and enter 4 in “Identical parts per plate”.

2. Under Labour profile and pricing, save a named profile with an hourly rate. Enter preparation minutes once per job and finishing minutes per plate. Example: Two plates with 29 parts each make 58 parts. A total of EUR 116 gives EUR 2 per part.

3. Enter packaging once per job. For individually priced supplies, use one row per item. Select “+ Additional material” for the next row. Twelve magnets at EUR 0.25 cost EUR 3.00. For LED strip choose m and “Use pack price”. A 10 m pack costing EUR 20 adds EUR 1.50 for 0.75 m used. Together the rows add EUR 4.50. Select “Save for later” to keep the pricing and enter a fresh quantity on the next job.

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

1. Open AMS and choose “Add printer” beside the heading. Enter the printer address and LAN access code. Give the printer a name or leave the name blank to display its address. Expand the model-specific help to find your connection details.

2. Enter the address and LAN code. Select Save address and LAN code to keep them even when the printer is offline. Next time the saved code is already filled in and masked. To connect, select Check printer. Compare the identity with your device and fill in the serial number if it is missing.

3. For a first connection, check the code against the printer display. Once the identity matches, trust and connect. After successful authentication Windows stores credentials for this printer.

4. On startup TFL reconnects to trusted printers. “Printer offline” means the printer is unreachable. “AMS offline” means the printer is reachable but reports no AMS unit. TFL retries an interrupted connection.

5. To add another printer, select “Add printer” again. Use “Edit” on its block to change the printer details. Click the header to collapse or expand a block. Drag its handle to reorder the printers. TFL remembers the order and which blocks are expanded.

### Example

The screenshot uses the example address 192.0.2.10. Enter the actual address shown on your printer.

![TFL application · Two printers with slot A3](screenshots/marked/guide-ams-drucker.png)

Both printers have a slot A3. Select A3 in the second block. The details show its printer name or address and “AMS 1 · A3”. When two printers share a name, each shows its address in parentheses after the name. Linking a spool applies to that slot.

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

4. Choose “Options” beside “Storage locations”. Drag the Level handle above Rack to enter the level first. You can also focus a handle and use the arrow keys.

5. Enter A-C for Level and, if useful, 00-20 for both range fields. Choose “Save options”. Blank fields use existing names. The order changes the input fields. The location preview keeps the rack / level / compartment order.

### Example

Create Basement / A / Shelf 01–03 and change the level to B for the next series.

![TFL application · Repeat a series and configure suggestions](screenshots/marked/serie-ebene-b.png)

[1] Change only the level to B. The other fields keep their values.

[2] Check the preview for shelves 01 through 03.

![TFL application · Repeat a series and configure suggestions](screenshots/marked/serie-optionen.png)

[1] Move a field by its handle.

[2] Enter the range beside the appropriate field.

[3] Save the order and suggestion ranges together.

### Result

Six shelves have been created. After a reset, the previous rack name can be suggested again.

## Filter the warehouse journal

1. Open Warehouse journal. From starts at the first day of this month and To at today.

2. To inspect one day, use the calendars to select that same day in both fields. Move the start back for older entries.

3. Search by spool number, person, location or action. A usage entry highlights the amount consumed, followed by the weight remaining on the spool.

4. If a row is missing, clear the search and check the date range. Both boundary dates are included.

### Example

A full 1,000 g spool supplied 200 g for a print. Open the current month and search for “200 g consumed”.

![TFL application · Filter the warehouse journal](screenshots/marked/journal-monatsanfang.png)

[1] From shows the first day of the month.

[2] To shows today’s date.

[3] The second line shows the amount consumed and the weight remaining.

### Result

The entry reads “200 g consumed · Remaining weight 800 g”.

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

2. Choose “QR label” in Details. For a consumable, expand the article and choose “Print label” below its name and article number in Details. To select several entries, choose “Print labels” with the same QR symbol.

3. Select Save PDF and choose the file and destination. Open the PDF to check it, then print at 100% scale.

4. When you close the window with an entry selected, TFL asks “Discard label selection?”. “Continue editing” keeps quantities and selections, including entries hidden by a filter. “Discard” closes the window. Choose “Clear selection” to start a new selection in the same window.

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

Under “Version history”, select an earlier release to read its notes. For example, choose 0.1.7 to find its AMS connection changes. Select “0.1.8 · installed” to return to the current notes.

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

## Damaged deliveries, replacements and returns

1. In Goods receipt choose “Find order for delivery”, search by supplier or order number and expand the order. Check the item and outstanding quantity.

2. If two out of three spools are in good condition, receive a partial quantity of 2. Open the order again. Under “Record damaged goods” enter 1, describe the damage and choose “Mark for review”.

3. In Open tasks, find the item, supplier and reason. “Open order” takes you to the order. Under “Under review”, keep the item, mark it for return or record the supplier’s reply and choose “Replacement expected”.

4. Filter the orders by “Replacement expected”. Open the replacement, enter the quantity actually received, check the suggested spool price and choose “Receive replacement”. A partial receipt leaves the remaining quantity outstanding.

5. For a return, open its task, optionally attach a receipt or enter tracking, then choose “Returned”. For a refund, select the outstanding order line, enter the refunded quantity and choose “Refund open quantity”. You can attach a credit note before confirming.

### Example

![TFL application · Review task with supplier reply](screenshots/marked/guide-lieferklaerung.png)

If four identical spools arrive for an order of three, open “Extra or incorrect items” and enter 4. Check the split of three ordered and one extra. Keep the extra spool or mark it for return. For an incorrect colour select “Incorrect item” and describe the spool that actually arrived.

### Result

Two good spools go into stock while the damaged third spool is under review. Keeping it or receiving its replacement increases stock to three. A refund settles that quantity without increasing stock.


## Reset inventory and materials

1. In Settings open “Reset inventory and materials” and select the affected areas. For learned supplier mappings, select a supplier or all suppliers. Existing orders and attachments remain accessible.
2. Review the scope. For an article reset the preview lists articles kept because they still have stock. Select both articles and quantities to remove them together.
3. Answer “Are you sure?” with “Yes”. Enter the six characters exactly as shown. Changing the selection generates a new code. “Reset selected areas” performs the operation.
4. “Reset entire database” is a separate option that also removes history, profiles, printer credentials and associated TFL backups. Review the scope before confirming.

### Example

![TFL application · Selected reset and code](screenshots/marked/guide-reset.png)

Select only consumable quantities to clear quantities while keeping names and prices.

### Result

Area resets appear in the journal. A full reset returns TFL to first-time setup.

## Delete and restore a bin

1. Select the bin in Storage locations. “Delete bin” shows its contents. Move them to another bin or send spools to interim storage. “Set aside for later” moves consumables into stock without a location and creates a placement task.
2. Select the empty bin again, choose “Delete bin” and confirm its name. For a mistaken deletion open the inventory journal.
3. Find “Bin deleted”, check the proposed name and choose “Restore bin”. If the name has since been taken, enter a different name and confirm again.

### Example

![TFL application · Restore a bin from history](screenshots/marked/guide-fach-wiederherstellen.png)

### Result

The restored bin retains its type and capacity. Stock remains at its currently booked location.

## Find consumables by category

1. Open Consumables. Select All items and clear the search box to see the full inventory.
2. Enter Spare parts in New category, leave No parent category selected and choose Add category. Create Hotends next and select Spare parts as its parent.
3. Double-click an item’s category. Choose Hotends, review the change and confirm it.
4. Click a parent category to expand it. Search by name or number. The label next to the search box shows the active scope.
5. Select the match in the Item column. Its identifiers and suppliers appear on the right. Choose “Open purchase link” for the supplier you want. To add a missing link, open “Article details”, select the supplier, enter the URL in “Purchase link” and save the item.

### Example

![TFL application · Searching the disc magnet category](screenshots/marked/Verbrauchsmaterial-Unterkategorie.png)

Searching the disc magnet category for Magnet finds the 6 × 3 mm magnet assigned to it.

![TFL application · Supplier details for a consumable](screenshots/marked/Verbrauchsmaterial-Bezugsquelle.png)

[1] Select the item. [2] Check the supplier and supplier item number, then open that supplier’s purchase link. [3] Choose “Article details” to edit the link.

### Result

Selecting the parent includes items in its subcategories. All items searches the full consumables inventory.

## Correct an item name or location balance

1. Double-click the item name. Enter the new name, press Enter, review both names and confirm. Cancel keeps the previous name.
2. Double-click the stock quantity. If the item occupies several locations, expand its group and double-click the quantity at the location you counted.
3. Enter the counted quantity. You can enter a reason or select a previously saved reason by typing its first letters.
4. Review the old and new quantities and confirm. The journal records the difference and the reason you supplied.

### Example

![TFL application · Comparing the old and new screw names](screenshots/marked/Artikelname-Bestaetigung.png)

Renaming an M3 screw to M3 × 10 keeps its item number.

![TFL application · Reusing a correction reason](screenshots/marked/Korrekturgrund-Vorschlag.png)

### Result

Supplier details and storage locations remain associated with the item. A quantity correction updates the selected location.

## Record a filament supplier

1. Open Goods receipt, enter the manufacturer, material and colour. The supplier fields are directly below the colour.
2. Enter the EAN or both the supplier and supplier item number. TFL fills in a known unambiguous reorder link. If several suppliers are known you can choose one.
3. Check or edit the link. Select Use as preferred supplier to use that supplier by default for this EAN.
4. Choose the spool quantity, review the allocation and confirm receipt.
5. Open Stock and enter the EAN or supplier item number in Find spools. The label next to the search field shows the current material category. Choose All filaments to search your entire stock.

### Example

![TFL application · Recording supplier item PLA100](screenshots/marked/Wareneingang-Bezugsquelle.png)

### Result

![Find filament by supplier item number](screenshots/marked/filament-supplier-search.png)

[1] The search field contains supplier item number PETG-W. The label to its right shows that all filaments are included.

[2] The white PETG spool appears in the results. Selecting PLA on the left excludes this spool.

Select the individual spool in stock. Open reorder link in its details takes you to the saved product page.

## Connect a phone to the warehouse PC

1. Connect the PC and phone to the same local network. In the desktop app open Settings and choose Connect phone.
2. Select the PC address on that network. Start pairing opens the receiver and displays the pairing QR code.
3. Choose the PC pairing option in the phone app and scan the code on the PC screen. Request the PC status on the phone. Refresh the device list on the PC, check the device name and identifier, then approve your device.
4. Open “Einlagerungen vorbereiten” on the phone. Scan the spool and bin labels in either order. If the bin has no label, scan the spool first and use “Zielfach auswählen” to choose a bin from the connected PC.

### Example

![TFL application · Selecting a PC address for phone pairing](screenshots/marked/Handykopplung-Einstieg.png)

To store one spool in Workshop / A3, scan that spool first and the label for Workshop / A3 second.

### Result

After confirmation the spool is recorded at the selected location. In Connect phone you can block an individual device. Remove phone pairing stops the receiver and removes the saved connection.

## Prepare and book several spools on the phone

1. Open “Einlagerungen vorbereiten” and enable “Einlagerungen für später vormerken”. For each spool, scan its own label and the intended bin label. The phone keeps these pairs when you close the app.
2. When the PC is available, tap “Vormerkungen mit PC abgleichen”. Check the spools and destinations. Tap “Fachkapazitäten prüfen” to compare the number of pending spools per bin with the spaces available.
3. If a bin has too few spaces, use “Anderes Fach wählen” to choose another bin for a specific spool, or “Anderes Fach scannen” to scan its destination. To find a particular spool among similar entries, scan its label again.
4. Check bin capacities again after changing a destination. Tap “Geprüfte Einlagerungen buchen” to book the eligible spools. Review the destinations of any remaining entries.

### Example

![Choosing a destination for one spool on the phone](screenshots/marked/Android-Fachwahl.png)

Three spools are intended for Werkstatt / A3, which has two free spaces. Select Werkstatt / B2 for the third spool and put it there.

![Reviewing pending spools and destinations on the phone](screenshots/marked/Android-Sammelvorschau.png)

### Result

After booking, the PC shows two spools in A3 and the third in B2. Preparing a spool leaves the inventory unchanged until booking.

## Correct a spool scan or check an obsolete label

1. Open “Einlagerungen vorbereiten” on the paired phone. Leave “Einlagerungen für später vormerken” unchecked for immediate booking.
2. If you scanned the wrong spool, scan the correct one before scanning the bin. When the PC is available, “Rolle gewechselt” identifies the new spool by number, material and colour. Check these values and scan the destination bin.
3. If “Etikett ungültig” appears, check the current label number shown. Tap “Rolle anzeigen” to read the material, colour and last recorded location. Close the details and scan the valid label.

### Example

You intend to place the red PLA spool in Werkstatt / A3 but scanned the blue one first. Scan the red spool and then A3.

![Message after scanning an obsolete spool label](screenshots/marked/Android-Ungueltig.png)

![Read-only spool details opened from the message](screenshots/marked/Android-Rollenleseansicht.png)

### Result

The red spool is assigned to A3. If it is already there, the phone displays the full bin name. The journal keeps a single transfer.

## Check a filament bin at the shelf

1. Open “Einlagerungen vorbereiten” on the paired phone, leave preparation unchecked and scan the bin label with no spool selected. Compare the spool numbers, materials and colours with the contents in front of you.
2. If one spool is missing, select its number and tap “Rolle aus Fach buchen”. The free-space count increases by one.
3. If the entire bin is physically empty, tap “Fach leer buchen”. Both actions are also available on the PC by selecting a filament bin in Storage locations.

### Example

![Selecting a spool during a bin check in Werkstatt / A3](screenshots/marked/Android-Fach-Belegung.png)

Three spools are assigned to A3, but only the blue spool is missing. Select its number and remove that spool. A count of 1/3 means one of the three spaces is free.

### Result

The removed spools stay in inventory with an unknown location until you book them into another bin. Each affected spool has a journal entry identifying its previous bin.

## Withdraw consumables directly from a bin

1. On the PC, open Storage locations, select the Consumables tab and choose the bin. On the paired phone, open “Einlagerungen vorbereiten”, leave preparation unchecked and scan the bin label.
2. Select the article from the contents list and enter the quantity you took. Stock kept in metres can also be withdrawn in cm. Stock kept in litres can also be withdrawn in ml.
3. On the PC, choose Prepare withdrawal, check the quantity, unit, article and bin, then choose Book withdrawal. On the phone, book the quantity directly in the entry dialog.

### Example

![Withdrawing 30 cm of tubing from a bin on the PC](screenshots/marked/Materialfach-Entnahme.png)

The bin contains 2 m of tubing. You cut off 30 cm. Enter 30 and select cm.

### Result

The bin now contains 1.7 m. The journal records one withdrawal of 30 cm from this bin.

## Assign a consumable bin to another article

1. Open Storage locations and select the Consumables tab. Double-click the bin, or select it and choose Edit assigned article in its details.
2. If the bin has stock, the window shows the article, quantity and unit. Choose Transfer to move the stock elsewhere. If the bin is physically empty, choose Mark bin empty, review the change to zero and select Confirm empty bin.
3. Search the empty bin's assignment list by name, TFL article number, EAN or supplier article number. If suppliers share an article number, check the supplier shown in each result. Select an article and check the Selected line.
4. For a new item, choose Create article, enter its details and save. The window returns to the same bin with the new article selected. Choose Confirm assignment to assign it.

### Example

![Distinguishing two supplier articles that use the same number](screenshots/marked/Materialfach-Haendlertreffer.png)

Händler Nord uses TEST-4711 for tubing. Händler Süd uses the same number for a nozzle. Select the nozzle from Händler Süd.

### Result

The article list shows the nozzle with zero stock and its assigned bin. Enter the quantity and unit on the first receipt. After the last withdrawal, the nozzle still shows its bin until you change the assignment.

## Choose a bin type on first receipt

1. In Goods receipt, select a bin marked Decide later. For filament, use the manual allocation list. For consumables, choose the location or enter its name.
2. Confirm the receipt. Check the full bin name and choose Store as filament bin or Store as consumable bin to assign that type.
3. Choose Store and leave bin type open to keep the current type. TFL remembers the choice for this bin. Cancel returns to the receipt before booking.

### Example

![Choosing whether to assign a type to a bin on first receipt](screenshots/marked/Erste-Fachartwahl.png)

Receive two contacts into Werkstatt / Offen and leave the type open. Receive one more contact into the same bin the next day.

### Result

The bin contains three contacts. TFL skips the type question on the second receipt. You can edit the bin type in Storage locations.

## Scan another bin or change the bin type on the phone

1. Scan the filament spool and the destination bin. If the bin is assigned to consumables, the phone displays the spool, bin name and current contents.
2. To use a different bin, tap “Anderes Fach scannen”. The scanned spool stays selected.
3. To use this bin, tap “Inhalt umlagern” for any remaining stock. Choose the article's destination, check the quantity and both locations, and confirm with “Umlagern”.
4. Once the bin is empty, tap “Fachart ändern und Rolle einlagern”. The PC checks occupancy when booking the spool.

### Example

![Checking a transfer of existing bin contents on the phone](screenshots/marked/Android-Fachwechsel-Inhalt.png)

A3 holds 2 m of tubing. Move it to the tubing bin and confirm the transfer. Then book the pending spool into A3.

### Result

The tubing bin holds 2 m. A3 is now a filament bin and contains the spool you scanned.

## Allocate incoming spools to storage bins

1. In Goods receipt, enter the details for one spool and the number of identical spools received. Select the register button to review their allocation.

2. Check the quantity for each bin. Automatic allocation starts with available spaces in bins containing matching spools. Use the arrows to change the quantities. The remaining spools are listed for interim storage.

3. If another booking changes a bin’s capacity while this dialog is open, review the updated quantities. You can choose other available bins or leave the remainder in interim storage.

### Example

You receive five white PLA Basic spools. Another booking takes one of the two empty spaces in the test bin. On your first attempt to register the spools, TFL refreshes the allocation.

![Goods receipt after a change in bin occupancy](screenshots/marked/receipt-allocation.png)

[1] The test bin now has one free space. One spool is assigned to it.

[2] Four spools would go into interim storage. You can still change this allocation.

[3] The register button confirms the displayed allocation for all five spools.

### Result

After confirmation, one spool is in the test bin and four are in interim storage. Open tasks lets you assign the waiting spools to available bins later.

## Receive a partial delivery from a PDF

1. Open “Reorder suggestions”, choose “Read order PDF” and select the delivery note. Compare the supplier and order number with the document. An existing match is labelled “Order already exists”.

2. Select “Review delivery” for the matching order. To file an invoice on its own, choose “Attach PDF to existing order”. The outstanding quantity stays the same.

3. Check the delivery note number. For each open line, enter the quantity you actually received. Leave the quantity blank if that item was missing from this delivery. For consumables, enter the receiving location.

4. Select “Receive shipment”. If TFL detects a similar delivery, compare the documents. Choose “Separate delivery – receive” only for a separate shipment. Choose “Cancel” to review the entries.

### Example

Testwerk sends one of three outstanding seals against order T-105. The delivery note number is LS-07.

![Partial delivery in the PDF import screen](screenshots/marked/pdf-delivery.png)

[1] Check the match with the existing Testwerk order T-105.

[2] Compare LS-07 and the open quantity of three seals with the delivery note.

[3] Enter one seal at the receiving location Anlieferung and receive the shipment.

### Result

One seal is received at Anlieferung. Two remain open on the order. The delivery note is attached to the order.

## Configure consumable article numbers

1. Open “Consumables” and choose “Configure article numbers” under Details. Creating the first article also opens this form if a numbering scheme has yet to be set up.

2. Choose the number of digits. A new three-digit series starts at 000. A four-digit series starts at 0000. An optional prefix and suffix can each contain up to three letters from A to Z (either case) or digits. Omit spaces, hyphens and special characters.

3. Check the preview of the next available number and select “Save numbering scheme”. Then save the article. Its EAN and supplier article number have separate fields.

4. When a series is full, increase the number of digits or choose a new prefix and suffix combination. Returning to a previously used combination resumes its sequence. Articles keep the numbers already assigned to them.

### Example

After QA999 you want to continue with QA1000. Keep the QA prefix and increase the width from three digits to four.

![Extend the series after QA999](screenshots/marked/article-series.png)

[1] The QA prefix remains before the digits.

[2] Four digits allow the sequence to reach 1000.

[3] Leaving the suffix blank means the number ends with the digits.

[4] Check the preview QA1000 and save the numbering scheme.

### Result

The new article receives QA1000. Search for QA999 or scan its printed QR label to find the older article. Choose “All articles” to search across categories.

## Set up a custom label sheet

1. Open “Print labels”, expand “Custom format” and name the sheet. Measure the page and labels in millimetres. Count the columns and rows.

2. Measure the left and top margins from the page edge to the first label. Measure the clear gap between adjacent label edges in each direction. For labels that touch, enter 0 for the gap.

3. Enter the measurements, select “Cut lines” if needed and choose “Save format”. For a label printer, use one column and one row. If each page is exactly one label, use identical page and label dimensions and enter 0 for margins and gaps.

4. Click the first free cell in the sheet preview. Save the PDF and print on plain paper at 100% scale. Hold the printout over your label sheet and compare the edges of the first and last rows.

### Example

An A4 page measuring 210 × 297 mm holds two columns and six rows of 90 × 45 mm labels. With no gaps and the grid centred, the left margin is 15 mm and the top margin is 13.5 mm.

![Eight measurements in the custom label format dialog](screenshots/marked/label-sheet-measurements.png)

[1–2] Width and height of the page.

[3–4] Width and height of one label.

[5–6] Left and top margins up to the first label.

[7–8] Gaps between columns and rows.

### Result

You can select your saved format again. If four cells are used, start at cell 5. After printing four labels, “Remember successful print” records cell 9 as the next starting cell. “New sheet” starts at cell 1.
## Check reorder reserves and outstanding orders

1. Select an individual spool in Stock. Expand its reorder reserve in Details. Enter a weight in g or kg, a number of full reserve spools, or both. Check the nominal weight when specifying a spool count, then choose “Save reserve”.
2. Open “Reorder suggestions”. Compare stock with the reserve. A weight reserve counts the remaining filament across spools of the same manufacturer, material and colour, including partly used spools and spools in interim storage.
3. If an AMS spool has no reading, choose “Open AMS slot” for the printer and slot shown. You can enter the remaining grams there. A new AMS reading updates the estimate and the open suggestion.
4. Check “Ordered, outstanding” before ordering. To record another order, choose “Mark as ordered”, check the quantity, optionally enter a supplier, order number and document, then save the order.

### Example

![TFL application · Filament reserve, outstanding order and consumables](screenshots/marked/Reserve-Bestellung.png)

[1] One 1,000 g reserve spool plus a 500 g weight reserve gives a 1,500 g target. With 1,400 g in stock, the shortfall is 100 g.

[2] Three 1,000 g spools are already on order and awaiting delivery.

[3] The tubing bin holds 220 cm against a 300 cm target. The missing 80 cm is already on order.

### Result

The order appears as outstanding. Recording receipt increases stock. An AMS reading arriving while you enter an order preserves the draft.
