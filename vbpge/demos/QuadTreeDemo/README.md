# Quad Tree Demo

Thousands of small squares drift around the window while a quad tree answers the question "which of them are inside this rectangle?", timed against a plain loop over all of them.

**Level:** 301

## Run it

```
dotnet run
```

A few thousand squares bounce around the screen. The rectangle around the mouse is the search area, and the squares found inside it light up yellow. The top of the screen shows how many squares were found and how long the tree and the loop each took. Move the mouse to search, use the mouse wheel to change the size of the search area, press Up or Down for 1000 more or fewer squares, press T to switch between showing the tree's answer and the loop's, and press Escape to quit.

## What it shows

- Building a `QuadTree(Of T)` over the screen area and inserting items with `Insert`
- Keeping the tree current as items move, with `Relocate`, and taking items out with `Remove`
- Searching with `Search` and comparing it to a brute-force loop using `Geometry2D.Overlaps`
- Timing both approaches with a `Stopwatch` so the difference is visible as the item count grows
- Drawing with `FillRect`, `DrawRect` and `DrawString`
