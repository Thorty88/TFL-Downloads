# TFL manual

[Deutsch](Handbuch.md)

## Installation and updates

Get the Windows installer from the [public downloads page](https://github.com/Thorty88/TFL-Downloads/releases). The installer upgrades an existing copy. The separate installer is required once when upgrading from 0.1.3 to 0.1.4 because 0.1.3 has no configured update source. From 0.1.4, check for updates under **Settings  About TFL**.

## Organise storage

1. Open **Storage locations**. Add a location such as `Basement / Rack A / Shelf 03`. You can then select Basement, Rack A and Shelf 03 in order.
2. To add multiple locations, open **Create a series of locations**. Enter `Basement / Rack A / Shelf ` before the number and enter `01` and `12` as the range. Review the preview and select **Create locations**.
3. Open **Goods receipt** and enter the manufacturer, material and colour. Choose a location immediately or store the spool later from Stock.
4. In **Stock**, select a heading to sort. Drag the right edge of a heading to resize the column. TFL saves your widths.

![An arrow and an outline mark the resize handle on the column heading.](screenshots/guide-stock-columns.png)

You can save a **QR label** as a PDF for a location or spool. Print it at 100 percent scale. Renaming a location preserves its existing identifier.

## Stock, usage and history

Select a spool in Stock. Use the details panel to move it, record usage, correct the remaining amount or mark it empty. Use the stock journal to see which local profile recorded a change.

## Connect an AMS

Open **AMS  Connect AMS**, enter the printer IP address and select **Check printer**. Confirm that the address belongs to your printer. If TFL requests a serial number, find it in the printer's device information. If the printer requires sign-in, expand **Optional sign-in** and enter the LAN access code. Available readings can vary by device and firmware. H2S support is pending a test on the device.

## Report an issue

Open **Report an issue**, describe what happened and confirm that the text will appear in [public issues](https://github.com/Thorty88/TFL-Downloads/issues). You can attach a TFL window screenshot and the application log separately. These files are for the TFL team. If submission fails, the dialog remains open. You can also save the report text locally.
