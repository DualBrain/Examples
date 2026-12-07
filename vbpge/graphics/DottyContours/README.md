# Dotty Contours

A grid of small dots whose positions and sizes are pushed around by a drifting noise field, so they flow like contour lines.

**Level:** 201

The program uses the engine's SpecBAS-style helpers (`MAP`, `OCTNOISE`, the `SpecBAS.Palette`).

## Run it

```
dotnet run
```

The animation runs on its own. Press Escape to quit.

## What it shows

- Sampling multi-octave noise with `OCTNOISE` to move each dot
- Scaling a sine wave into a range with `MAP` to change the pattern over time
- `FillCircle` for dots whose radius follows the noise
- Using the SpecBAS compatibility layer and its palette
- Checking a key with `GetKey(Key.ESCAPE)`
