# CGA Graphics

The Color Graphics Adapter in GW-BASIC: SCREEN 1 gives 320 x 200 pixels and four colors at a time. Draws circles, a frame and a sine wave.

**Level:** 101

## What it shows

- `SCREEN 1` selects the CGA 320 x 200 mode with four colors; the screen is 40 columns of text.
- `COLOR background, palette` picks the background and one of two palettes (palette 1 is cyan, magenta and white).
- `LINE` with `B` draws a box, `CIRCLE` draws a circle and `PAINT` fills a shape up to a border color.
- `PSET` lights single points, here along a sine curve.

## Try it

- Change the palette from 1 to 0 (green, red and brown).
- Make the circles overlap more by moving their centers closer.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run CGA.BAS
```
