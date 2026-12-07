# Car Crime City 1

The first part of a top-down city game in 3D: a city of buildings and roads you edit with the mouse, and a car you drive around it.

**Level:** 301

Inspired by javidx9's [BIG PROJECT! Top Down City Based Car Crime Game #1](https://youtu.be/mD6b_hP17WI), which is written in C++. This is the same program in Visual Basic. It loads its textures from the `assets` folder next to it.

## Run it

```
dotnet run
```

Drive the car with the left and right arrows to steer and the up arrow to move forward; the camera follows it, and Z and X move the camera closer and farther. Hold the left mouse button to select cells and the right button to clear the selection. Press R to toggle a road, T to raise a building and E to lower it, for the selected cells or the cell under the mouse.

## What it shows

- A map of cells holding a height, a road flag and a building flag, drawn as textured ground, roofs and walls
- The engine's 3D pipeline: a camera, a projection, depth clearing and textured triangles
- Cutting tiles out of a single texture sheet into separate sprites
- Mouse picking: casting a ray from the screen and intersecting it with the ground plane to find the cell under the cursor
- Choosing a road sprite from the neighboring cells
