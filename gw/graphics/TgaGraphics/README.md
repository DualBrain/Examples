# TGA Graphics

The Tandy Graphics Adapter of the Tandy 1000 in Tandy GW-BASIC: SCREEN 5 gives 320 x 200 pixels and 16 colors. Draws the 16 colors, a fan of lines and a circle.

**Level:** 101

## What it shows

- `SCREEN 5` is a Tandy 1000 mode (320 x 200, 16 colors), which the IBM CGA does not have.
- The Tandy GW-BASIC starts with 16K of video memory; screens 5 and 6 need 32K, which the fourth number of `CLEAR` sets: `CLEAR , , , 32768`.
- Without that `CLEAR`, `SCREEN 5` fails with an Illegal function call.
- `LINE` draws a line from a point to a point, in a color.

## Try it

- Try `SCREEN 6` (640 x 200, four colors) and compare.
- Change the fan to run the other way, from the top.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run TGA.BAS
```
