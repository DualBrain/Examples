# Polymorphism

A small drawing editor where lines, boxes, circles and curves are all handled through one abstract `Shape` class, with a pannable, zoomable grid.

**Level:** 201

Inspired by javidx9's [Practical Polymorphism C++](https://youtu.be/kxKKHKSMGIg), which is written in C++. This is the same program in Visual Basic.

## Run it

```
dotnet run
```

Move the mouse over the grid; the cursor snaps to it. Press L, B, C or S to start a line, box, circle or curve, then click to place its nodes. Press M to pick up the node under the cursor and click to drop it. Pan by holding the middle mouse button and zoom with the mouse wheel (or Q and A).

## What it shows

- A `MustInherit` base class `Shape` with `MustOverride DrawYourself`, and `Line`, `Box`, `Circle` and `Curve` classes that override it
- A program that only knows about `Shape`, never the concrete types, which is the point of polymorphism
- Converting between world space and screen space for panning and zooming
- Snapping the cursor to a grid and selecting nodes with the mouse
- Drawing a grid, axes and shapes with the engine's line, rectangle and circle calls
