# Hexapawn

A game of three pawns a side on a 3 by 3 board: you move first, and the computer starts out knowing only the rules and moving at random, but learns from each game it loses so it gets harder to beat.

**Level:** 301

## What it shows
- Tables stored in `DATA` and loaded by nested `FOR` loops into `DIM B(19,9),M(19,4)`: nineteen board patterns and up to four moves for each.
- Board drawing with string indexing: `P$="X.O"` and `MID$(P$,S((I-1)*3+J)+2,1)` turn the values -1, 0 and 1 into a letter.
- User-defined functions: `DEF FNR(X)` mirrors a square left to right and `DEF FNM(Y)=Y-INT(Y/10)*10` takes the last digit of a two-digit move such as 24.
- Input checking for a move such as `9,6`, with `INT` and range tests and several `ILLEGAL MOVE` messages.
- The learning step at line 830: `M(X,Y)=0` removes the move that lost.

## What you might learn
- How a program can learn without a complicated algorithm: Martin Gardner's matchbox machine, where a losing move is thrown away so it is never played again from that position.
- How symmetry halves the work: only one of each pair of mirror-image boards is stored, and `R` records whether the move must be mirrored.
- How a board is stored as nine numbers (1 for you, -1 for the computer, 0 for empty) and compared with each stored pattern.
- What the end states are: there are no draws, and when the computer has no move left it prints "I RESIGN."

## Try it
- Play several games and watch how the win counts change as the computer learns.
- Change the message at line 850 to also print the percentage of games you have won.
- Print `X` and `Y` before the computer moves in line 600 to see which stored position and move it is using.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run HEXAPAWN.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
