# 3-D Plot

Plots a three-dimensional surface, a smooth hill that fades out toward its edges, as rows of asterisks drawn on the text screen, with the parts hidden behind the hill left blank.

**Level:** 201

## What it shows
- `DEF FNA(Z)=30*EXP(-Z*Z/100)` defines the bell-shaped height function used to build the surface.
- Nested `FOR X=-30 TO 30 STEP 1.5` and `FOR Y=Y1 TO -Y1 STEP -5` loops with fractional and negative steps.
- `PRINT TAB(Z);"*";` places each star at a computed column, and the trailing semicolon keeps the row on one line.
- `INT` and `SQR` limit each row to a circle of radius 30 (`Y1=5*INT(SQR(900-X*X)/5)`).

## What you might learn
- How a 3-D surface is flattened onto a 2-D screen: the screen column comes from the height `FNA` plus a slant term `-.7*Y`.
- A cheap hidden-line trick: `TAB` cannot move left, so variable `L` remembers the last column printed on the row and a point is drawn only if it lies farther right (`IF Z<=L THEN 190`). Points hidden behind higher parts of the hill simply drop out.
- Why the curve is a bell: `EXP(-Z*Z/100)` is 1 at the center and falls toward 0 as the distance from the center grows.
- Using the distance `SQR(X*X+Y*Y)` from the center makes the surface the same in every direction.

## Try it
- Change the 100 in `FNA` (line 5) to 50 or 200 to make the hill narrower or wider.
- Replace the function in line 5 with a rippled one, for example `30*EXP(-Z*Z/100)*COS(Z)`.
- Change the banner text in line 1, or the `*` in line 180, or `STEP 1.5` in line 110 to `.75` for a denser plot.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run 3DPLOT.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
