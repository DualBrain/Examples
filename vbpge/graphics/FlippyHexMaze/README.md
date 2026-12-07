# Flippy Hex Maze

A hexagonal grid of three-armed cells whose arms rotate smoothly, so the maze appears to flip over and over.

**Level:** 201

## Run it

```
dotnet run
```

The pattern animates by itself. Press Escape to quit.

## What it shows

- Laying out a staggered hexagonal grid with a running cell index
- Drawing three spokes per cell with `DrawLine`
- Driving the rotation from a clock (`MSECS`) plus a cosine of the distance from a point, which makes a wave of flips
- The SpecBAS compatibility helpers `CLS`, `STROKE`, `TURNS`, `COS` and `SIN`
