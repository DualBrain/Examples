# Life

Conway's Game of Life. You type in a starting pattern as lines of text, ending with DONE, and the program shows each generation on the screen with its generation number and population, advancing every time you press Return.

**Level:** 301

## What it shows
- Entering the pattern with `INPUT B$(C)` into a string array until `DONE`, with a leading `.` standing for a blank.
- A two-dimensional array `DIM A(24,70)` with 0 for empty, 1 for alive, 2 for dying and 3 for being born.
- `MID$` to turn each typed character into a cell, and `TAB(Y);"*"` to print a live cell at its column.
- Neighbor counting with nested `FOR I=X-1 TO X+1` / `FOR J=Y-1 TO Y+1` loops (lines 530-570).

## What you might learn
- The rules: a live cell with 2 or 3 live neighbors survives, an empty cell with exactly 3 becomes alive, and everything else dies. Here the count includes the cell itself, so the survival test is `C<3 OR C>4`.
- Using the temporary states 2 and 3 lets the board be updated in place: all cells are judged first, then changed.
- The program tracks the bounding box of the live cells (`X3`, `X4`, `Y3`, `Y4`) so it only scans and prints the active area.
- If the pattern grows to the edge, the program prints INVALID!, a sign of how a finite board limits an unbounded game.

## Try it
- Enter a glider (a diagonal of three lines of `*`) and watch it move across the screen.
- Change the survival rule on line 590 to see other cellular worlds.
- Remove the pause on line 637 to make it run continuously.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run LIFE.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
