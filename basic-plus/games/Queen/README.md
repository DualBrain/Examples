# Queen

A chessboard game with a single queen that can move only left, down, or diagonally down and to the left. You and the computer alternate moves, and whoever moves the queen into the lower left corner wins. You start by placing the queen anywhere on the top row or right-hand column.

**Level:** 201

## What it shows
- `DIM S(64)` and `FOR I=1 TO 64: READ S(I)` load the board's square labels from `DATA` for printing.
- Squares are coded as numbers like 158 and decoded with `T1=INT(M1/10)` and `U1=M1-10*T1`.
- `GOSUB 2000` finds the computer's move, trying step sizes with `FOR K=7 TO 1 STEP -1` to land on a winning square.
- `Z=RND(1)` in line 3000 picks a random move when the computer has no winning reply.

## What you might learn
- This is a game of winning positions: the computer tries to reach squares 158, 127, 126, 75 or 73, from which it can always answer your moves correctly.
- If you move onto one of those squares (or onto 41 or 44), the computer has no winning reply and has to move at random.
- The numbering scheme turns a two-dimensional move rule into simple tests on differences between numbers.
- Working backward from the goal square is the basic idea of game analysis.

## Try it
- Change the random move odds `.6` and `.3` in lines 3010 and 3020 to change how the computer plays when it is lost.
- Change the instruction text in lines 5000 to 5130, or the win and loss messages.
- Print the board labels again before each move, not only at the start.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run QUEEN.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
