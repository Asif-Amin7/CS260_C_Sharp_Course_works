# CS260 Lab 4: Fantasy Game Inventory Manager

Run this command from the `lab4` directory using the .NET 10 SDK:

```bash
dotnet run
```

The program reads `magical_items.txt`, sorts items by descending power level,
displays them in the console, and creates or replaces `sorted_inventory.txt`.
The sample power levels appear in this order: **95, 88, 65, 42, 25**.

## Files

- `Program.cs`: All classes and the `Main` method, with XML documentation comments.
- `lab4.csproj`: The console project's build settings.
- `magical_items.txt`: The five sample items from the assignment.
- `sorted_inventory.txt`: The sorted data produced by running the program.

The required `console_output.png` still needs to be captured manually. The GUI
screenshot request was declined, so no screenshot file was created.

## How the code follows the assignment

`InventoryItem` stores the basic details. `MagicalItem` inherits those details,
adds `PowerLevel`, and implements `IComparable<MagicalItem>` for descending
sorting. `Inventory<T>` uses a private array and the required generic constraint.
It checks for full inventories, empty inventories, and invalid item indexes.

The inventory has room for 100 items. `SortInventory()` sorts only its occupied
positions. `Main` copies these positions into an array so a simple `foreach` loop
can display and save each item without visiting unused slots.

The PDF lists `GetItem` as returning `void` while also asking it to return an item.
The code uses `public T GetItem(int index)` to meet the stated behavior.

## Submission

Submit **`Program.cs` and `console_output.png`**, as required by the assignment.

To create the screenshot, open a terminal in this directory and run `dotnet run`.
Capture the console window with the heading and all five sorted items visible,
then save the image as `console_output.png` in this directory.

## Verification

The project builds with zero warnings and errors. The sample output and saved
data were checked. Additional checks passed for partial inventories, generic
integer inventories, full and empty inventories, invalid indexes, constructor
defaults, and power comparisons.
