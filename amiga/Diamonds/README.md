# Diamonds and Rings

Filled diamonds, rings and a painted center on the Amiga's Workbench screen, in Microsoft's Amiga BASIC.

**Level:** 101

## What it shows
- `PALETTE` choosing what the four colors are.
- `AREA` and `AREAFILL` filling polygons, inside a `SUB ... STATIC` that is called for each diamond.
- `CIRCLE`, `PAINT` and `LINE ... bf`.
- A label, `Waiting:`, instead of line numbers, and `INKEY$` waiting for a key.

## What you might learn
- A shape is a list of corners: `AREA` collects them and `AREAFILL` draws what they enclose.
- `PAINT` spreads until it meets the border color, so only the middle ring fills.

## Try it
- Give the diamonds more corners and make them hexagons.
- Change the `PALETTE` lines and leave the drawing alone.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run DIAMONDS.BAS --dialect AMIGA
```
