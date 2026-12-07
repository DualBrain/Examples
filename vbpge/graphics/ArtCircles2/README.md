# Art Circles 2

Rings of overlapping circles whose count changes every few seconds, with overlapping areas flipped in color to create an interference pattern.

**Level:** 201

A comment in the source notes that this sample is not fully working: it suggests the library's `FillCircle` draws more pixels than it should, which produces stripes in the result.

## Run it

```
dotnet run
```

Every 2.5 seconds the window is cleared and a new arrangement of circles is drawn, with random counts for the inner and outer rings. Press Escape to quit.

## What it shows

- A custom pixel mode that combines the existing color with a new one using `Xor`
- `FillCircle` placed by sine and cosine around two nested rings
- Random parameters with `Rnd` and a timer built from `elapsedTime`
- Scaling the drawing to the window size
