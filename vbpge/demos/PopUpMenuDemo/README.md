# Pop-Up Menu Demo

Game style pop-up menus: nested tables, a scrolling panel, a disabled item and items with ID numbers, drawn from a small sprite sheet.

**Level:** 201

## Run it

```
dotnet run
```

The menu opens at the start. The arrow keys move, Space selects an item or opens a submenu, and Z goes back. After an item is selected the menu closes and the window shows its name and ID; Tab opens the menu again. Choosing Menu3 shows a panel with seven entries in a table three high, which scrolls.

## What it shows

- Building a menu tree with `PopUp.Menu`, `SetTable`, `AddItem` and indexing by name
- Disabling an item with `Enable(False)` and giving items an ID with `SetID`
- `PopUp.Manager`: `Open`, `OnUp`, `OnDown`, `OnLeft`, `OnRight`, `OnConfirm`, `OnBack` and `Close`
- `Build` to work out the sizes, then `Draw` with a sprite sheet (`MenuSheet.png`, copied next to the program)
- `KeyRepeated` for moving through the menu
