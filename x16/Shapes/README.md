# Shapes

Draws rings, diagonals, a frame and a row of color swatches on the Commander X16's 320 by 240 screen.

**Level:** 101

## What it shows
- `SCREEN $80`, the 256 color graphics mode, with a hexadecimal number (line 10).
- `RECT`, `RING`, `FRAME` and `LINE` (lines 20-110).
- `CHAR` putting text on the bitmap (line 120).
- `GET` waiting for a key before going back to text with `SCREEN 0` (lines 130-140).

## What you might learn
- The X16's BASIC draws with words where the C64 needed `POKE`.
- The last number of each drawing command is the color, one of 256.

## Try it
- Change the step in line 60 to draw more rings.
- Fill the rings with `OVAL` instead.

## Run it

This is the Commander X16's BASIC, which QBasic Pro does not run. With the [x16emu](https://github.com/X16Community/x16-emulator) emulator:

```
x16emu -bas SHAPES.BAS -run
```
