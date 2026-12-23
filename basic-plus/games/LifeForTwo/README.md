# Life for Two

A two-player version of Conway's Life on a 5 by 5 board: each player places three starting pieces, then the players take turns adding one piece while the colonies grow and die by the Life rules, until one side is wiped out or both are.

**Level:** 301

## What it shows
- A board in a 2D array, `DIM N(6,6)`, with a one-cell border so neighbors can be counted without bounds checks.
- Loading lookup tables with `READ` and `DATA`: the eight neighbor offsets (`-1,0,1,0,...`) into `A()` and the 18 values that mean birth or survival into `K()`.
- Subroutines called with `GOSUB 200` and `GOSUB 300`, one to add a piece to each neighbor and one to decide the fate of a cell.
- A trick for two players in one number: each live cell adds 1 or 10 to its neighbors, so the digits of a count tell how many neighbors belong to each player.
- Move entry with `INPUT Y(B),X(B)` and range checks; if both players pick the same square, line 740 clears it.

## What you might learn
- How Conway's Life works: a cell is born or survives depending on its neighbor count, and the whole generation changes at once.
- Why a program uses a second pass: all cells add to their neighbors first (lines 50-65), then the new state is decided, so the order of the scan does not matter.
- How two colonies compete: the `K` table (the `DATA` at lines 8 and 9) lists, for each player, the neighbor-count codes that mean a cell is born or survives.
- How to pack extra information into numbers: 100 and 1000 mark a live cell of each player, and the lower digits hold neighbor counts.

## Try it
- Start with three pieces in a row for each player and watch the pattern move.
- Edit the `DATA` values in lines 8 and 9 to change which neighbor counts give birth or survival, and see how the colonies behave.
- Change the symbols `*` and `#` in lines 351 and 360 to other characters.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run LIFE2.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
