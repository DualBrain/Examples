# Hi I-Q

The classic peg solitaire puzzle on a cross-shaped board of 33 holes. You jump one peg over a neighbor into an empty hole, removing the neighbor, and try to finish with one peg. The program checks your move, redraws the board and detects when no moves remain.

**Level:** 201

## What it shows
- Two arrays, `T(9,9)` for the board contents and `B(70)` for peg numbers laid out as on the printed board (lines 4, 28-86).
- `READ` and `DATA` for the 33 valid positions (lines 75-83).
- `GOSUB 500` to draw the board with `TAB(Y*2)`, `!` for a peg and `O` for an empty hole (lines 500-640).
- `INPUT "MOVE WHICH PIECE";Z` and `"TO WHERE";P` with tests that the move is a legal jump of two squares (lines 100-180).
- `RESTORE` to start a new game (line 1618).

## What you might learn
- A move is legal if the two numbers differ by 2 across or 18 down (`ABS(Z-P)`, line 180) and the square between them holds a peg.
- The numbering puts the board on a 9-wide grid, so horizontal neighbors differ by 1 and vertical neighbors by 9.
- The end-of-game check at lines 1500-1630 looks at every peg for a neighbor followed by an empty hole, a search over the whole board.
- A perfect game leaves a single peg, which takes planning: working backward from the end is a good way to think about it.

## Try it
- Change the starting empty hole by moving `T(5,5)=0` in line 65 and `B(41)=-3` in line 86 to another position.
- Change the symbols in lines 580 and 600 (`!` and `O`) to other characters.
- Add a move counter and print it when the game is over.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HIQ.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
