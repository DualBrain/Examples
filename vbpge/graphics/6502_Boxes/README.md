# Palette Boxes

A square outline made of four lines that sweeps inward, with each pass stepping the color of the pixels it crosses through a palette.

**Level:** 201

## Run it

```
dotnet run
```

Each frame draws a slightly larger tilted square across the window. Where lines overlap, the colors step along the palette. When the sweep reaches the edge it starts again. Press Escape to quit.

## What it shows

- A custom pixel mode: `SetPixelMode` with a function that reads the current pixel and returns a new one
- Looking up a color in a 256-entry palette and moving to the previous entry
- Drawing with `DrawLine` while the custom mode is active, then restoring `Pixel.Mode.Normal`
- Animating a value a little each frame
