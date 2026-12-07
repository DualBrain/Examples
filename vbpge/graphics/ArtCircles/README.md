# Art Circles

A symmetrical arrangement of large overlapping circles on a colored background, drawn once with a custom pixel mode.

**Level:** 201

A comment in the source notes that this sample is not fully working: it suggests the library's `FillCircle` draws more pixels than it should, which produces stripes in the result.

## Run it

```
dotnet run
```

The picture is drawn once at startup and does not change. Press Escape to quit.

## What it shows

- A custom pixel mode with `SetPixelMode` that recolors whatever is already on the screen
- `FillCircle` with positions and sizes scaled to the window
- A tuple list holding the circle data
- Mirroring each circle to build a symmetrical design
