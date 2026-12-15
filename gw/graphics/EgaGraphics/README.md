# EGA Graphics

The Enhanced Graphics Adapter in GW-BASIC: SCREEN 9 gives 640 x 350 pixels and 16 colors at a time. Draws all 16 colors as bars and a set of concentric circles.

**Level:** 101

## What it shows

- `SCREEN 9` selects the EGA 640 x 350 mode with 16 colors; the text screen is 80 columns.
- Color numbers 0 to 15 are the 16 colors; `LINE ... , BF` draws a filled box.
- `R \ 15` is whole-number division and `MOD` the remainder, used to step through the colors.
- The EGA needs 128K of video memory for this mode.

## Try it

- Draw the bars taller or in two rows.
- Try `SCREEN 7` (320 x 200, 16 colors) and adjust the coordinates.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run EGA.BAS
```
