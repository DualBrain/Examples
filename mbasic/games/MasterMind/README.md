# Master Mind

The code-breaking game Mastermind with a twist: you choose the number of colors (up to 8), positions and rounds, then try to guess the computer's hidden code using black and white peg feedback, and afterward the computer tries to guess a code you think of. Scores for both sides are kept.

**Level:** 301

## What it shows
- `INPUT` of the number of colors, positions and rounds, and `L$="BWRGOYPT"` with `MID$(L$,X,1)` to map numbers to color letters (lines 80-160, 4000-4050).
- `DIM Q(P9),S(10,2),S$(10),A$(P9),G$(P9),I(P),H$(P9)` sized from your choices, and `DATA` with the color names (lines 150, 8010).
- `GOSUB 3500` to step a counter through every possible code in base `C9`, used to pick a random code by stepping `A` times (lines 320-360, 3500-3580).
- `GOSUB 4500` to count black and white pegs, overwriting matched pegs with `CHR$` characters so they are not counted twice (lines 4500-4670).
- `BOARD` and `QUIT` as typed commands in `INPUT X$` (lines 380-400, 2000-2580).

## What you might learn
- Every code is a number written in base `C9` with `P9` digits, so there are `C9^P9` possibilities and the program can count through them (line 120).
- The computer's guessing is elimination: the array `I(P)` marks which codes are still consistent, and after each of your replies every remaining code is scored against its own guess (lines 1000-1070).
- If your replies contradict each other the set of remaining codes empties, and the program says your information is inconsistent (lines 850-860).
- The black and white scoring needs care: exact matches are removed before color-only matches are counted.

## Try it
- Change `"BWRGOYPT"` in line 160 and the DATA in line 8010 to use your own color names.
- Raise the limit of 10 moves in lines 370 and 740 (and the `S` and `S$` sizes in line 150).
- Print the number of codes still possible after each of your replies, using the array `I`.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run MASTRMND.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
