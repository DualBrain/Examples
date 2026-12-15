# Tic Tac Toe 2

Tic-tac-toe against the computer on a numbered board (squares 1 to 9). You choose X or O and enter the square for each move; the computer replies, the board is shown after every move, and the game reports a win, a loss or a draw.

**Level:** 201

## What it shows
- `DIM S(9)` holds the board, with 0 for empty, 1 for the player and -1 for the computer.
- `INPUT"DO YOU WANT 'X' OR 'O'";C$` sets the letters, and `GOSUB 1000` prints the board and checks for a win.
- `FOR J=1 TO 7 STEP 3:FOR K=1 TO 3` scans the rows and columns for two in a line with a third square free.
- `PRINT"---+---+---"` and `PRINT"!";` draw the grid between squares.

## What you might learn
- The board is a flat array, and each row, column and diagonal is tested by comparing or adding three cells.
- The computer's logic is a priority list: take the center when free, complete or block a line of two, then fall back to a corner or the first free square.
- Representing players as 1 and -1 (and empty as 0) makes win tests simple comparisons.
- Tic-tac-toe is small enough that a fixed set of rules plays well, a good first look at game strategy.

## Try it
- Change the computer's taunt in line 1350 and your win message in line 1200.
- Change the grid characters printed in lines 1030 and 1060 to draw a different board.
- Change the fallback move order in lines 171 to 189 and look for positions the computer can now lose.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run TICTAC2.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
