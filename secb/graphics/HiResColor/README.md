# High-Resolution Color

Super Extended Color BASIC on the Color Computer 3: HSCREEN 2 gives 320 x 192 pixels and 16 colors at once, chosen from 64 with PALETTE.

**Level:** 201

## What it shows

- `HSCREEN 2` selects the CoCo 3's 320 x 192, 16-color screen (the other modes are 1, 3 and 4).
- The palette has 16 registers, each holding one of 64 colors (two bits each of red, green and blue); `PALETTE register, color` sets one.
- `HCOLOR` picks the drawing color, `HLINE` with `BF` draws a filled box, `HCIRCLE` a circle and `HPAINT` fills a shape up to its border color.
- `HPRINT (column, row), text` prints text on the graphics screen.

## Try it

- Change a register: `PALETTE 9, 63` makes color 9 white.
- Try `HSCREEN 3` (640 x 192, four colors) and adjust the coordinates.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HIRES.BAS --dialect SECB
```
