# Flip Flop

A puzzle where you must turn a row of ten X's into ten O's by typing a position from 1 to 10. Some positions flip only the chosen square, while others also flip a second, seemingly unpredictable square, so you have to work out the hidden rule. You can type 0 to reset the row or 11 to start a new puzzle.

**Level:** 201

## What it shows
- An array `DIM A$(20)` holding the "X" or "O" for each of the ten positions.
- Trig functions `TAN`, `SIN` and `COS` combined into a formula (lines 420 and 530) that picks the second square to flip.
- `N=R-INT(R)` and `N=INT(10*N)` to turn the decimal part of a number into a position from 0 to 9.
- `INPUT` checks (`IF N<>INT(N)`, `IF N>11`) and a final test loop that looks for all O's, with the count of guesses reported.

## What you might learn
- A deterministic formula can look random: the same number always produces the same second flip, so the puzzle is learnable.
- Turning the fractional part of a number into a whole number from 0 to 9 is a quick way to hash a value into a range.
- Choosing the same square twice in a row (`IF M=N THEN 510`) uses a different formula, so repeating a move does not simply undo it.
- The puzzle is solved by observing the pattern of results and then planning moves, a small form of experiment and deduction.

## Try it
- Print the chosen second square after each move (add a `PRINT` after line 440) to study the pattern.
- Change `"X"` and `"O"` to other characters on lines 280, 410 and 460.
- Change 12 on line 680 to make the "very good" score harder or easier.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run FLIPFLOP.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
