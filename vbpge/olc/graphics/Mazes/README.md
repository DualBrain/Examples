# Mazes

A maze that builds itself on screen, one step at a time, using a depth-first search with a stack that backtracks when it gets stuck.

**Level:** 201

Inspired by javidx9's [Programming Mazes](https://youtu.be/Y37-gB83HKE), which is written in C++. This is the same program in Visual Basic. It was first ported to vbConsoleGameEngine and then moved to vbPixelGameEngine, as shown in [this video](https://youtu.be/kRH6oJLFYxY).

## Run it

```
dotnet run
```

A 40 by 25 grid of cells is carved into a maze while you watch. Visited cells are white, cells not yet reached are blue and the current position, the top of the stack, is green. There are no controls.

## What it shows

- Randomized depth-first maze generation using a `Stack(Of (X, Y))` of cells
- Storing the walls and the visited flag of each cell as bits in one integer, with a flags `Enum`
- Collecting the unvisited neighbors of a cell and picking one at random
- Drawing each cell inflated to several pixels, plus the passages between connected cells
