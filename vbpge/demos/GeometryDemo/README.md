# Geometry Demo

A circle that follows the mouse over four shapes, showing which shapes it overlaps, where outlines cross and where a ray bounces.

**Level:** 201

## Run it

```
dotnet run
```

Move the mouse to move the circle and to aim the orange ray, scroll the wheel to change the circle's size, and click to move the ray's starting point. Escape quits. A shape turns green while the circle overlaps it and cyan while it holds the circle whole. Red dots are where outlines cross, and yellow dots are the nearest point of each shape to the mouse.

## What it shows

- The `Geometry2D` shapes `Rect`, `Circle`, `Triangle` and `Line`
- `Overlaps` and `Contains` tests between shapes
- `Intersects`, which returns the crossing points, and `Closest`, the nearest point on a shape
- A `Geometry2D.Ray` followed through several bounces with `Reflect`, taking the nearest hit each time
- Reading the mouse position, buttons and wheel
