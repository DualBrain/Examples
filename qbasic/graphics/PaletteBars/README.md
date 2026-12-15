# Palette Bars

Draws one vertical bar for each of the 256 colors of the 320x200 graphics screen.

**Level:** 101

## What it shows

- `SCREEN 13` is the 320x200 mode with 256 colors, numbered 0 to 255.
- `LINE (x, y1)-(x, y2), c` with the same x twice draws a vertical line in color c.
- A `FOR` loop draws all 256 bars, one pixel apart.

## Try it

- Make each bar 2 pixels wide by drawing two lines.
- Change the colors with `PALETTE 1, 63` (color 1 becomes the brightest white-blue).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run PALETTE.BAS
```
