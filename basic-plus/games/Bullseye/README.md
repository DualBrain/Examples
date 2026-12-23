# Bullseye

Up to 20 players take turns throwing darts at a target with 10, 20, 30 and 40 point zones, choosing a fast, controlled or underarm throw each turn. The first to reach 200 points wins, and several players can win together if they pass 200 in the same round.

**Level:** 201

## What it shows
- `DIM A$(20),S(20),W(10)` for player names, scores and winners (line 100).
- `ON T GOTO 200, 210, 200` to select the odds for each type of throw (line 190).
- `RND(1)` compared with a ladder of probabilities `P1` to `P4` to choose the zone hit (lines 230-280).
- `FOR I=1 TO N` loops over the players each round, with `INPUT` validation of the throw type (lines 160-180).

## What you might learn
- Chance is shaped with thresholds: a single random number `U` is compared with a ladder of cutoffs to decide bullseye, 30, 20, 10 or a miss.
- Different throws have different odds, so strategy depends on whether you need a big score or a safe one.
- Winners are collected in an array so that more than one can be announced in the same round (lines 300-350).
- Line 190 sends throw 3 to the same odds as throw 1, so the underarm odds in line 220 are never used.

## Try it
- Fix the underarm throw by changing line 190 to `ON T GOTO 200, 210, 220`.
- Change the winning score in line 310 (`S(I)>=200`) and the text in line 50 to match.
- Adjust the probabilities in lines 200-220 to make a hard or easy game.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BULLSEYE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
