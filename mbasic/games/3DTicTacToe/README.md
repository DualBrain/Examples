# 3-D Tic-Tac-Toe

Qubic: tic-tac-toe played on a 4 x 4 x 4 cube against the computer. You enter each move as a three-digit level, row and column number, and the computer answers by blocking your lines, completing its own, or taking a favorable square, with an option to print the board at any time.

**Level:** 301

## What it shows
- `DIM X(64),L(76),M(76,4),Y(16)` and `READ` from `DATA` load the 76 winning lines of the cube, four squares each, into a table.
- `LET L(S)=X(J1)+X(J2)+X(J3)+X(J4)` (the subroutine at line 1640) totals each line so the program can classify it.
- `GOSUB 1570` turns a square number from 1 to 64 back into a level-row-column number such as 234, using `INT` and arithmetic.
- `GOSUB 2550` prints the whole board with nested `FOR` loops and markers like `PRINT"(M)      ";`, while `LEFT$(C$,1)` checks yes/no answers.

## What you might learn
- The cube is stored as one flat array of 64 squares, and a move like 234 becomes an index with `16*K1+4*K2+K3-20`.
- Every winning line is precomputed as four square numbers, so the program never works out geometry; it only adds up values along each line.
- Squares hold 0 (empty), 1 (you) or 5 (machine), so a line total identifies the situation: 4 means you filled it, 15 means the machine can win, 3 means you have three and must be blocked.
- The machine's priorities show in the order of its tests: finish a win, block yours, then use a fractional marker (`1/8`) to flag squares it is considering, and finally prefer squares from the `Y(16)` list of corners and central squares.

## Try it
- Edit the `DATA` list on line 2030 (the squares the machine prefers when nothing is urgent) and see how its play changes.
- Change the machine's remarks at lines 940, 2270 and 2290 to give it a different personality.
- Change `DIM` sizes and loops to understand how the 76 lines are counted: 16 rows, 16 columns, 16 pillars, plus diagonals.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run QUBIC.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
