# Fake Voronoi Plasma

A shifting, colorful plasma made of translucent squares, with a faint Voronoi-like look.

**Level:** 101

The source credits the effect to "Dav", October 2023.

## Run it

```
dotnet run
```

The colors ripple across the window. Press Escape to quit.

## What it shows

- Computing a color for every 3 by 3 block from a distance formula and a time value
- Drawing with `FillRect` while `SetPixelMode(Pixel.Mode.Alpha)` is on, so the frames blend into each other
- Building a `Pixel` from calculated red, green, blue and alpha values
- Using a `Static` counter as the animation clock
