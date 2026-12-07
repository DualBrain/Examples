# Polygon Collisions 1

Three convex polygons you can push around, with four different overlap tests you can switch between.

**Level:** 301

Inspired by javidx9's [Convex Polygon Collisions #1](https://youtu.be/7Ik2vowGcU0), which is written in C++. This is the same program in Visual Basic.

## Run it

```
dotnet run
```

A pentagon, a triangle and a square are drawn. The left and right arrows turn the pentagon and the up and down arrows move it; A and D turn and W and S move the triangle. F1 to F4 choose the collision test. Shapes that overlap are drawn in red instead of white, and the two "static" modes push the first shape of an overlapping pair out of the other.

## What it shows

- Polygons stored as a model, a position and an angle, with the points transformed every frame
- Overlap detection with the Separating Axis Theorem (SAT) and with polygon diagonals, each in a plain version and a "static" version that also pushes the shapes apart
- Checking every shape against every other and flagging the ones that overlap
- Rotation and movement driven by `elapsedTime`
