# Layer List Demo

A layers panel like the one in an image editor: a list of colored layers with one selected, which you can reorder, add to and remove from.

**Level:** 101

## Run it

```
dotnet run
```

Up and Down change the selection, Shift with Up or Down moves the selected layer (the selection goes with it), N adds a layer after the selected one, Delete removes it and Escape quits. The panel lists the top layer first, and the layers are drawn stacked beside it.

## What it shows

- `Container.SingleSelection`, a list that keeps one item selected, with `Select`, `MoveUp`, `MoveDown`, `InsertAfter`, `Add` and `RemoveAt`
- `KeyRepeated` for keys that repeat while held
- Drawing a list with `FillRect`, `DrawRect` and `DrawString`
