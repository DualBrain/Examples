# Xmas Tree

A rotating Christmas tree made of green dots, with a yellow star-like curve in front of it.

**Level:** 201

## Run it

```
dotnet run
```

The tree turns by itself at about 50 frames per second. There are no controls.

## What it shows

- Generating a 3D spiral of points with sine and cosine
- Rotating points around three axes with the rotation formulas
- Perspective projection to the screen with a `Proj` helper
- Drawing each point with a small `DrawCircle`
- Limiting the frame rate with an accumulated `elapsedTime`
