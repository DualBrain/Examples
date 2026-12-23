# Battle

The computer hides six ships on a 6 by 6 grid, two each of three sizes, and shows a scrambled code of the fleet. You fire by entering column and row coordinates and try to sink them all while the program tracks your hits and misses.

**Level:** 301

## What it shows
- Arrays `F(6,6)` and `H(6,6)` for the hidden fleet and your hit record, plus `L(3)` and `C(6)` for sunk ships and damage; the `DIM` in line 40 is commented out, so they use the default size (lines 40-60, 1110-1160).
- `RND` with `INT` to pick a random start and direction, then `ON D GOTO` to choose among four placement routines (lines 90-140).
- Nested `FOR`/`NEXT` loops to clear the board, lay out ships and print the grid (lines 50-54, 1050-1065).
- `INPUT X,Y` with checks that reject out-of-range or fractional values (lines 1180-1220).
- A ratio `S/H` of splashes to hits printed as a score (lines 1520, 1560).

## What you might learn
- Each ship is stored as a number written into every square it occupies, so one lookup tells you which ship, if any, you hit (lines 290, 1250-1390).
- Random placement uses trial and retry: if a ship would run off the board or overlap another, the program jumps back to line 90 and picks again.
- The printed code is the fleet grid transposed (line 1052), and your row is flipped with `R=7-Y` (line 1230), so decoding it is part of the puzzle.
- Counting hits per ship in `C(F(R,C))` is how the program knows when a ship is sunk and which kind it was.

## Try it
- Change the starting damage counts in lines 1130-1150 to make ships easier or harder to sink.
- Add a limit on the number of shots by counting in line 1180 and ending the game when it is reached.
- Delete lines 1060-1065 so the code is not printed and see how many shots you need blind.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BATTLE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
