# Gunner

You are an artillery officer giving the elevation, in degrees, for a gun to hit a target at a distance chosen by the computer. A shot within 100 yards destroys the target, and you have five targets to clear, with at most five shots at each.

**Level:** 201

## What it shows
- `R=INT(40000*RND(1)+20000)` for the gun's range and `T=INT(R*(.1+.8*RND(1)))` for each target distance (lines 170, 200).
- `SIN` with a degrees-to-radians factor of `2*B/57.3` to compute where the shell lands (line 450).
- `IF ... THEN` comparisons on the miss distance to say whether you were short or over (lines 460-480).
- `INPUT "ELEVATION";B` with range checks (lines 400-430) and a counter `S` of shots at each target.
- A target counter `Z` and a total `S1` to judge your performance at the end (lines 330-340, 490-495).

## What you might learn
- The range of a shell is proportional to `SIN(2*elevation)`, so 45 degrees gives the longest shot and two elevations (for example 30 and 60) land in the same place.
- Because you know the maximum range and the target distance, you can work out the angle yourself from `SIN(2*B) = T/R`.
- Each shot's error tells you which way to adjust, a hand-run version of closing in on an answer by trial.
- More than five shots at one target ends the game, so the quality of your first guess matters.

## Try it
- Use 57.2958 instead of 57.3 in line 450 and see whether any results change.
- Add wind by adding a small random amount to `I` in line 450.
- Change the number of targets (`IF Z=4`, line 330) or the shots allowed (`IF S<6`, line 442).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run GUNNER.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
