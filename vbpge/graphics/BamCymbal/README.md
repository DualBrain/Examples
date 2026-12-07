# Bam Cymbal

Circles of random size pulse out from the center in blue, drawn so fast that they pile up into a shimmering, cymbal-like disc.

**Level:** 201

## Run it

```
dotnet run
```

Each update draws a full ring of semi-transparent blue points at a random radius, shifting through a 256-entry palette. The image builds up over time. Press Escape to quit.

## What it shows

- Alpha blending with `SetPixelMode(Pixel.Mode.Alpha)` and a palette that has an alpha ramp
- Drawing a circle by stepping an angle in tiny increments and plotting with `Draw`
- Cycling the color index each frame
- Updating at a high rate (about 1,200 times a second) using `elapsedTime`
