# Batoidea

A flapping, ray-like shape made of vertical lines in a blue-to-yellow gradient, rippling like the wings of a manta ray.

**Level:** 201

## Run it

```
dotnet run
```

A shaded wing shape undulates in the window. Press Escape to quit.

## What it shows

- A generated 256-color palette
- Nested loops that compute a height from sine waves and draw a vertical `DrawLine` for each column
- Drawing back to front so nearer parts cover farther ones
- Advancing a time value each frame to animate the surface
