# Tic Tac Toe

The computer plays tic tac toe, and always goes first. The board is numbered in a spiral, and you type the number of the square you want. The computer follows a fixed plan and announces either that it wins or that the game is a draw.

**Level:** 201

## What it shows
- `DEF FNM(X)=X-8*INT((X-1)/8)` wraps a number back into the range 1 to 8, so squares go around the board as a circle.
- `GOSUB 650` prints the computer's move and asks for yours with `INPUT M`, and `GOSUB 700` prints the computer's move only.
- Chains of `IF Q=FNM(B+4)` compare your reply with the square the computer needs next.
- `PRINT "1  2  3": PRINT "8  9  4": PRINT "7  6  5"` shows the numbering.

## What you might learn
- A board representation chosen for easy arithmetic: squares 1 to 8 run around the edge and 9 is the center, so 'opposite' is `+4` and 'two around' is `+2`, all wrapped by `FNM`.
- A program can play without a board array: it keeps a few variables for its own moves and checks only whether you took the square it needs next.
- Because it does not track your moves, it never checks that your move is legal or that a square is free; adding that check is a good exercise.
- How a strategy tree turns into code: each `IF` is a branch where you either blocked or did not.

## Try it
- Add a check that your move is a number from 1 to 9 and not a square already used.
- Change the first computer move in line 230 (`A=9`) to a corner such as 1 and see how the plan fares.
- Keep counts of computer wins and draws by adding counters at lines 620 and 730.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run TICTAC1.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
