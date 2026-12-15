# Amazing

Asks for the width and length of a maze, then draws a random maze of that size in text, with one opening in the top row and one in the bottom row.

**Level:** 301

## What it shows
- Two-dimensional arrays with `DIM W(H,V),V(H,V)`: one holds the visit order of each cell, the other holds which walls are open.
- Chance with `X=INT(RND(1)*3+1)` followed by `ON X GOTO 790,820,860` to choose among the directions still available.
- Input checking: `IF H<>1 AND V<>1 THEN 110` refuses a 1-wide or 1-long maze with "MEANINGLESS DIMENSIONS".
- Output layout built a piece at a time with `PRINT ".--";` and `PRINT ":  ";` (semicolons keep the cursor on the line), finished by a nested `FOR J` / `FOR I` loop.

## What you might learn
- How a maze can be carved by a random walk: start at a cell in the top row, number each cell as it is visited (`C=C+1`), and step to a random unvisited neighbor.
- What to do when the walk is stuck: the code at lines 210-250 scans for the next visited cell that still has an unvisited neighbor and continues from there, until `C=H*V+1` says every cell is used.
- Storing walls compactly: `V(I,J)` is 0, 1, 2 or 3, and the drawing loop at 1010-1072 turns those four values into "wall to the right" and "wall below".
- Why a maze built this way has exactly one route between any two cells: every cell is joined to the maze once, when it is first visited.

## Try it
- Run it with a small size such as 5 and 5, then a wide one such as 30 and 5, and compare the shapes.
- Change `".--"` in line 171 and `":--"` in line 1060 to other characters to draw the walls differently.
- Change the `PRINT "   ";` and `PRINT "  I";` pieces in lines 1020 and 1030 to make the corridors wider or narrower (keep every row the same width).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run AMAZING.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
