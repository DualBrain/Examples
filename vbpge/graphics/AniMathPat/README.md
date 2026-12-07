# Mathematical Patterns

Morphing scatter plots: a formula generates a cloud of 15,000 points, and the picture slides smoothly from one random pattern to the next.

**Level:** 201

## Run it

```
dotnet run
```

A new random pattern is calculated, then each point moves toward its new position over 100 frames before the next pattern begins. Press Escape to quit.

## What it shows

- Generating a point cloud from an iterated formula with random parameters
- Interpolating between two sets of points with two-dimensional arrays
- Plotting the whole set each frame with the SpecBAS-style `PLOT` helper after `Clear`
- A simple two-phase state machine kept in fields
