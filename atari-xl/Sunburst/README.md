# Sunburst

Draws rays from the middle of the screen in three colors and plays a scale while the background changes, in Atari BASIC.

**Level:** 101

## What it shows
- `GRAPHICS 7`, a 160 by 80 picture with a text window under it (line 10).
- `SETCOLOR` choosing hues and brightness, and `COLOR` picking which of them to draw with (lines 20 and 40).
- `PLOT` and `DRAWTO` (lines 50-60).
- `SOUND voice,pitch,distortion,volume` (lines 100 and 130).

## What you might learn
- `COLOR` does not name a color: it picks one of the registers that `SETCOLOR` fills.
- Atari BASIC has no `MOD`; line 40 takes the remainder with `INT`.

## Try it
- Change the `STEP` in line 30.
- Play your own tune by changing the pitches in line 160: a lower number is a higher note.

## Run it

This is Atari BASIC, which QBasic Pro does not run. Type it into an Atari XL or an emulator, then enter:

```
RUN
```

Break ends it, and `GRAPHICS 0` returns to the text screen.
