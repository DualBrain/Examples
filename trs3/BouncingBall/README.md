# Bouncing Ball

A dot bounces around a walled box drawn in the Model III's block graphics, counting every wall it hits.

**Level:** 101

## What it shows
- `SET(X,Y)` and `RESET(X,Y)` turning single blocks of the 128 by 48 graphics grid on and off (lines 20-40 and 90).
- `POINT(X,Y)` asking whether a block is lit, which is how the ball finds the walls (lines 70-80).
- `PRINT@22` writing at a screen position, and `INKEY$` waiting for a key so the picture stays (lines 120-130).

## What you might learn
- The screen itself can be the program's memory: there is no list of walls, only what is lit.
- The Model III has no `MOD`; `N-INT(N/6)*6` is the remainder that marks the bottom row every sixth step (line 100).

## Try it
- Add another wall in line 40 and watch the path change.
- Leave out the `RESET(X,Y)` in line 90 to draw the whole path.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BOUNCE.BAS --dialect TRSM3
```
