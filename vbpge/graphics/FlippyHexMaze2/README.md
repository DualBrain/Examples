# Flippy Hex Maze (Second Version)

A second take on the flipping hex maze: each cell randomly turns a third of a turn and settles into a new orientation.

**Level:** 201

## Run it

```
dotnet run
```

Cells on a pale blue background flip at random, one at a time, forever. Press Escape to quit.

## What it shows

- A `Structure` per cell holding its position, angle and flipping state, kept in a two-dimensional array
- Starting a flip at random with `Rnd` and advancing the angle a little each frame
- Offsetting every second row to make the hexagonal layout
- Drawing three spokes per cell with `DrawLine`, with the pattern depending on the cell's flipped state
- The QB64-style helpers `_PI` and `_D2R`
