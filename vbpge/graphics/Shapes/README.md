# Shapes

Random colorful polygons and stars pile up on the screen until it is cleared and the process starts again.

**Level:** 101

## Run it

```
dotnet run
```

New shapes appear every frame. After a random number of passes the screen is cleared. Press Escape to quit.

## What it shows

- The QB64-style `PSET`, `LINE` and `COLOR` helpers that draw a path from the last point
- Rotating a point around a center with sine and cosine to build a regular polygon
- Random sizes, positions, side counts and colors with `Rnd`
- A counter that decides when to clear the screen
