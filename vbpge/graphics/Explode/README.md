# Explode

A thousand dots burst out from the center of the screen and then fall under gravity.

**Level:** 101

## Run it

```
dotnet run
```

The dots fly outward from the middle and fall off the bottom of the screen. Press Escape to quit.

## What it shows

- A simple particle system stored in a two-dimensional array of position and velocity
- Giving every particle a random starting velocity with `Rnd`
- Adding gravity to the vertical velocity each frame
- Plotting with the SpecBAS-style `CLS`, `PAPER`, `INK`, `PLOT` and `INC` helpers
