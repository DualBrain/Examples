# Hyperspace

A flight through a tunnel of colored streaks rushing toward you, made by cycling the palette instead of redrawing.

**Level:** 301

## Run it

```
dotnet run
```

Streaks of color seem to fly outward from the center. Press Escape to quit.

## What it shows

- Drawing the picture once with `PLOT` and `DrawLine` in a set of palette colors
- Animating by rotating the palette each frame: every pixel is read with `GetPixel`, looked up in a `Dictionary` and redrawn in the next color
- Perspective by dividing coordinates by a depth value
- Setting `SpecBAS.Palette` entries with `Pixel` values that carry an alpha
