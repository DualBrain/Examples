# Bounce

Plots the path of a bouncing ball. You give the time step, the starting velocity and how bouncy the ball is, and the program prints a chart of height against time with a zero for the ball at each strobe.

**Level:** 201

## What it shows
- `INPUT` of three values (time increment, velocity, coefficient) and a `DIM T(20)` array of bounce durations (lines 90, 135-170).
- Nested `FOR`/`NEXT` loops with a fractional `STEP` (`FOR H=... TO 0 STEP -.5`, `FOR T=0 TO T(I) STEP S2`, lines 220, 240).
- `TAB(L/S2)` to place each `0` at the right column on the line (line 260).
- Math with `^`, `ABS` and `INT` to compute and compare heights (lines 200, 250).

## What you might learn
- Height under gravity is -16t^2 + vt feet (line 250), the standard formula in feet per second.
- Each bounce starts with the previous velocity multiplied by the elasticity, `C^(I-1)` (lines 200, 250), so every bounce is lower and shorter than the last.
- The chart is drawn one row at a time from the top down, and for each row the program checks every time step for a point near that height.
- A character-based plot is a table where screen position stands for a value.

## Try it
- Try coefficients such as .3 and .9 with the same velocity and compare how fast the bounces shrink.
- Change the `.25` tolerance in line 250 to make the marks thicker or sparser.
- Replace the `0` in line 260 with another character such as `*`.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BOUNCE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
