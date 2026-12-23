# Slots

A slot machine simulator. You bet from 1 to 100 dollars and pull the arm, three reels stop on bar, bell, orange, lemon, plum or cherry, and pairs, triples and bars pay out. Your total winnings or losses are kept as you play.

**Level:** 101

## What it shows
- `INT(6*RND(1)+1)` for each of three reels (lines 230-250).
- `IF X=1 THEN 910` ladders to print the name of each symbol, with `GOSUB 1310` to sound the bell with `CHR$(7)` (lines 270-440, 910-1340).
- Comparisons such as `IF X=Y` and `IF Y=Z` to check for matching reels (lines 450-470, 600-650).
- A running total `P=P+...` with payouts as multiples of the bet `M` (lines 760-840, 1343).
- `INPUT M` with limit checks and a `PRINT "AGAIN"` loop (lines 170-190, 520-540).

## What you might learn
- Slot payouts are about probability: with six symbols on each of three reels a particular triple is 1 chance in 216, and pairs are far more common.
- The rare outcomes pay the most: three bars pay 100 times the bet, other triples 10, a double bar 5 and a plain pair 2.
- Symbols are numbers from 1 to 6 and the names are printed from the number, which separates the data from the display.
- The standing total tells you what you owe or are owed when you stop (lines 560-710).

## Try it
- Change the multipliers in lines 760, 800, 840 and 1343 to make payouts larger or smaller.
- Add a seventh symbol by changing `6*RND(1)` to `7*RND(1)` in lines 230-250 and extending the three symbol ladders.
- Make the house limit $50 by changing line 180 and the messages in lines 130 and 860.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SLOTS.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
