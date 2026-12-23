# Nim

The classic game of Nim, played with several piles of objects. You choose whether the winner takes or avoids the last object, set the number and size of piles, and take turns with the computer, which plays by the binary strategy when it can.

**Level:** 301

## What it shows
- `DIM A(100),B(100,10),D(2)` for the piles, their binary digits and a pair of work cells (line 210).
- String answers of `YES`/`yes` and `NO`/`no` tested in `IF Z$=...` chains (lines 250-290, 640-690).
- `GOSUB 1570` to check whether all piles are empty (lines 1570-1630).
- A conversion of each pile to binary by repeated halving with `INT(F)` in a `FOR J=0 TO 10` loop (lines 940-1010).
- `INPUT X,Y` with checks for a valid pile and amount (lines 1450-1520).

## What you might learn
- The winning strategy is binary: write each pile in base 2 and move so that every column has an even count of 1s; the other player is then left in a losing position.
- The program builds the binary table `B(I,J)`, finds the highest column with an odd count (lines 1020-1120) and changes one pile to fix every column (lines 1190-1280).
- When no winning move exists it takes a random amount from a random pile (lines 1140-1170).
- The avoid-the-last option plays the same way until only piles of one remain, where lines 1290-1370 adjust the move.

## Try it
- Start with piles of 3, 4 and 5 and find the computer's reply by hand with binary arithmetic.
- Change the limits of 100 piles and 2000 objects in lines 510 and 580.
- Print the binary table `B` to watch the program's reasoning.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run NIM.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
