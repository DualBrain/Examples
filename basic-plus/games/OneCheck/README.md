# One Check

A solitaire checker puzzle. Forty-eight checkers fill the board except for an empty square block in the middle, and you remove them by diagonal jumps, naming the square to jump from and to. The board is reprinted after each move, and the game ends when you enter 0, reporting your jumps and the pieces left.

**Level:** 201

## What it shows
- `DIM A(64)` holds the board as a one-dimensional array of 1s and 0s, with square numbers 1 to 64.
- `FOR J=1 TO 57 STEP 8` with `TAB` prints the numbered board, and a nested loop prints the pieces row by row.
- `F1=INT((F-1)/8)` and `F2=F-8*F1` convert a square number into row and column to check the move.
- `INPUT "JUMP FROM";F` and `INPUT "TO";T` read moves, and a chain of `IF ... THEN 230` tests rejects illegal ones.

## What you might learn
- A two-dimensional board can be stored in one array, with row and column recovered by integer division and subtraction.
- A jump is legal when row and column both change by two, the middle square holds a piece, the start holds a piece and the target is empty; the middle square is simply `(T+F)/2`.
- The puzzle is about planning ahead: each jump removes a piece but can strand others, so there is a best possible score to aim for.
- Keeping all the checks together makes it easy to add or remove a rule.

## Try it
- Change the starting pattern in lines 80 to 94 (for example a different empty area) to make a different puzzle.
- Print a count of pieces left after every move.
- Add an undo by saving a copy of the board before each move.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run ONECHECK.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
