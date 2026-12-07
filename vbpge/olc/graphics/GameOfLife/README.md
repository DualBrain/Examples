# Game of Life

Conway's Game of Life on a 160 by 100 grid, started from a random scatter of live cells.

**Level:** 101

Inspired by javidx9's [What are Cellular Automata?](https://youtu.be/E7CxMHsYzSs), which is written in C++. This is the same program in Visual Basic.

## Run it

```
dotnet run
```

White cells are alive and black cells are dead. The generations advance on their own, about 20 per second; there are no controls. The source has the R-Pentomino, the Gosper glider gun and an infinite-growth pattern as commented-out starting patterns you can switch to.

## What it shows

- Keeping a state array and a copy of it, so every cell is computed from the previous generation
- Counting the eight neighbors of each cell and applying the birth and survival rules
- A small lambda that stamps a pattern written as text into the grid
- Slowing the update with `Thread.Sleep` so the evolution is easy to watch
