# Sine Wave

Plots y = SIN(x) across the screen in 640x480 graphics with LINE and PSET.

**Level:** 101

## What it shows

- `SCREEN 12` switches to 640x480 graphics with 16 colors; `COLOR` picks the color text and drawing use.
- `LINE (x1, y1)-(x2, y2), c` draws a line and `PSET (x, y), c` lights one point. The top left corner is (0, 0).
- `SIN` works in radians, so dividing x by 40 stretches one wave across about 250 points.
- `LOCATE row, column` places the text cursor before a `PRINT` on a graphics screen.

## Try it

- Try `COS` instead, or add the two together.
- Change 150 (the height of the wave) and 40 (its width).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SINE.BAS
```
