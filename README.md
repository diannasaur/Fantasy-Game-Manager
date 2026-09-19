# Fantasy Game Manager

A C# console program that reads magical items from a file into a generic, fixed-capacity inventory, sorts them by power level, and outputs the sorted inventory to both the console and a file.

## Overview

The program demonstrates inheritance, generics, and `IComparable<T>`: a base `InventoryItem` class stores common item properties, `MagicalItem` extends it with a `PowerLevel` and implements `IComparable<MagicalItem>` for sorting, and a generic `Inventory<T>` class manages a fixed-size collection of any `IComparable<T>` type.

## Features

- **Reads magical items** from `magical_items.txt` (CSV format, no header)
- **Generic inventory container** (`Inventory<T>`) with a fixed capacity, bounds-checked access, and full/empty handling
- **Sorts items by power level** (descending) using a custom `CompareTo` implementation
- **Displays formatted item info** (name, rarity, weight, power level) via a virtual/overridable `DisplayInfo` method
- **Writes the sorted inventory** to `sorted_inventory.txt`

## Input File Format

`magical_items.txt` is a comma-separated file with **no header row**, one item per line:

```
Name,Rarity,Weight,PowerLevel
```

Example:

```
Sword of Truth,Legendary,5.2,95
Healing Potion,Common,0.5,25
Amulet of Wisdom,Rare,1.1,65
```

> ⚠️ The inventory has a **fixed capacity of 5 slots** (set in `Main`). If the file contains more than 5 items, extras are rejected with an "Inventory is full!" message. If it contains fewer than 5, the remaining slots are filled with a placeholder `"N/A"` item and **will still appear** in the printed/sorted output.

## Sorting

Items are sorted **descending by `PowerLevel`** (highest power first), via `MagicalItem.CompareTo` and `Array.Sort`.

## Output

- **Console:** prints `SORTED INVENTORY (by Power Level):` followed by each item's formatted info (name, rarity, weight, power level).
- **File:** writes the sorted inventory to `sorted_inventory.txt` in the format:
  ```
  Name,Rarity,Weight,PowerLevel
  ```

## Error Handling

- If `magical_items.txt` is missing, the program catches `FileNotFoundException` and prints a friendly message instead of crashing.
- Other exceptions (e.g. malformed lines, parsing errors) are caught and their message is printed to the console.
