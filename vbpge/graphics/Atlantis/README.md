# Atlantis

A flowing, swirling spiral line that wobbles like a wave, drawn translucently so the strands glow where they overlap.

**Level:** 201

Originally by Tiffany Rayside.

## Run it

```
dotnet run
```

A thin line spirals out from the center of the window and ripples over time. Press Space to pick a new random twist. Press Escape to quit.

## What it shows

- Alpha blending with `SetPixelMode(Pixel.Mode.Alpha)` and a color from a generated palette
- Rotating points with sine and cosine and joining them with `DrawLine`
- Driving an animation from accumulated `elapsedTime`
- A commented-out custom pixel mode that was replaced by alpha blending for speed
