# Checkers

Plays checkers against the computer, which is X and moves first, with you as O. You enter moves as board coordinates, including multiple jumps, and the computer scores every legal move and picks the best one.

**Level:** 301

## What it shows
- `DIM R(4),S(7,7)` for the best move so far and the 8 by 8 board, with `DATA` and `RESTORE` to fill the board from a repeating pattern (lines 80-200).
- `GOSUB 650` and `GOSUB 910` to generate every move for a piece and to score it (lines 310-330, 650-1100).
- Piece codes in `S(X,Y)`: `1`/`-1` for men and `2`/`-2` for kings, printed as `O`, `X`, `O*` and `X*` (lines 1420-1530).
- `PRINT TAB(I)` with `I=5*X` to lay the board out in columns and `FOR`/`NEXT` with `STEP -1` to print the top row first (line 1420).
- `INPUT "FROM";E,H` and `"+TO"` to take a move and any follow-up jumps (lines 1590-1830).

## What you might learn
- The computer's move choice is a heuristic: each candidate gets points for a jump (+5), reaching the king row (+2), edge squares (+1), and penalties for leaving the back row or being exposed (lines 910-1080).
- A board stored as a 2D array of signed numbers lets one test (`S(X,Y)<0`) tell whose piece is where.
- Multiple jumps are handled by re-checking the landing square for another capture (lines 1340-1360), and by the `+TO` prompt for the player.
- The computer scores each move on its own merits and does not look ahead to your reply.

## Try it
- Change the jump bonus in line 920 (`Q=Q+5`) to make the computer more or less eager to capture.
- Change the king-row bonus in line 910 to see how the computer's priorities shift.
- Swap the piece symbols in lines 1430-1530 for other characters.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run CHECKERS.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
