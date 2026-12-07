# Path Finding Wave Propagation

A flood-fill wave spreads out from a target on a grid, and the resulting distances are turned into a flow field of arrows that point the way around obstacles.

**Level:** 201

Inspired by javidx9's [Path Planning #2 Wave Propagation, Potential Fields & Modern(ish) C++](https://youtu.be/0ihciMKlcP8), which is written in C++. This is the same program in Visual Basic.

## Run it

```
dotnet run
```

The screen is a grid of 32 pixel cells. Left-click a cell to toggle an obstacle and right-click to move the start cell. Press Q or A to raise or lower the number of the wave shown. Each open cell shows an arrow of the flow field, the path from the start to the target is drawn on top of it, and everything is recalculated every frame.

## What it shows

- Propagating a wave (a flood fill) outward from the target and storing each cell's distance in a height map, with obstacles marked as -1
- Using lists of `(X, Y, Distance)` tuples for the current and the newly discovered cells
- Turning the distance field into a gradient, the flow field, and following it from the start
- A convenience lambda that maps a 2D cell to a 1D array index
