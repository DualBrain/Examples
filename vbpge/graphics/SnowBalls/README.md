# Snow Balls

A thousand snowflakes drift down a dark window, blown about by wind that changes direction every few seconds.

**Level:** 201

The idea was found on the Discord. The source notes that the original used a snowflake image drawn as a rotated decal, which this engine does not support yet, so the flakes are drawn as filled circles instead.

## Run it

```
dotnet run
```

Snow falls and drifts with the wind. Hold Space to speed time up tenfold.

## What it shows

- A list of `SnowFlake` objects with position, velocity and a depth value
- The `Vf2d` vector type with operators for the movement
- Depth used for parallax: far flakes are smaller, dimmer and slower
- A wind vector that eases toward a new random angle on a countdown
- Scaling `elapsedTime` so movement is independent of the frame rate
- Respawning flakes when they leave the screen
