# S Virjee Fractal

A zooming, shifting fractal rendered pixel by pixel, in blues, whites and the occasional hot color.

**Level:** 301

## Run it

```
dotnet run
```

The fractal zooms in and out while its parameters drift back and forth. Each frame is slow to compute because every pixel is calculated with an escape-style iteration. Press Escape to quit.

## What it shows

- An iteration loop per pixel that tracks how close a point stays to a ring, in the style of a Julia set
- Turning the iteration result into a color with a `Select Case` over ranges
- Mirroring each calculated pixel to the opposite side of the screen to halve the work
- Animating the zoom and two parameters that bounce between limits
- Limiting the frame rate with an accumulated `elapsedTime`
