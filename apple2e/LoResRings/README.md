# Lo-Res Rings

Nested rectangles in all the colors of the Apple IIe's low resolution graphics, with a caption in inverse text.

**Level:** 101

## What it shows
- `GR`, `COLOR=`, `HLIN` and `VLIN` drawing in the 40 by 40 low resolution screen (lines 10-80).
- `HOME`, `VTAB` and `HTAB` clearing the screen and placing text in the four lines under the picture (lines 10 and 90).
- `INVERSE` and `NORMAL` (line 100).

## What you might learn
- Applesoft has no `MOD`, so line 30 uses `INT` to cycle through colors 1 to 15.
- One loop draws all four sides of each rectangle.

## Try it
- Add `STEP 2` to line 20 and see the black gaps.
- Wrap the loop in another one to make the colors move.

## Run it

This is Applesoft BASIC, which QBasic Pro does not run yet. Type it into an Apple IIe or an emulator, then enter:

```
RUN
```

`TEXT` returns to the full text screen.
