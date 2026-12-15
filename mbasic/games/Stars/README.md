# Stars

A number guessing game with stars as clues. The computer picks a whole number from 1 to 100 and you have seven guesses; after each one it prints from one to seven stars, and the more stars, the closer you are.

**Level:** 101

## What it shows
- `X=INT(A*RND(1)+1)` chooses the secret number, with `A=100` and `M=7` set at the top.
- `FOR K=1 TO M` counts the guesses, and `INPUT G` reads each one.
- `D=ABS(G-X)` finds the distance, and the chain `IF D>=64 THEN 510`, `IF D>=32 THEN 500`, and so on picks how many stars to print.
- A run of `PRINT "*";` statements is entered at different points, so closer guesses fall through more of them.

## What you might learn
- The star thresholds are powers of two (64, 32, 16, 8, 4, 2), matching the idea of halving the range each guess; seven guesses is enough for 100 numbers because 2 to the 7th is 128.
- Falling through consecutive statements is a neat way to print a different number of stars without a loop.
- The clue shows closeness but not direction, so a good player combines two earlier guesses to narrow in.

## Try it
- Change `A=100` and `M=7` (line 150) to a larger range with more guesses.
- Change the star thresholds to make the clues finer or coarser.
- Add a HIGH or LOW hint after the stars.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run STARS.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
