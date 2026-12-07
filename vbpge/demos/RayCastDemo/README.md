# Ray Cast Demo

A first-person walk through a tile map, drawn by ray casting with the RayCastWorld extension, with barrels you can push around.

**Level:** 301

The program only describes the world: which cells are walls, and what a wall, floor, ceiling or object looks like at a point. The extension does the ray casting. Everything is drawn by functions, so there are no picture files.

## Run it

```
dotnet run
```

You are inside a 16 by 16 room of brick walls with barrels standing about. Walk with W and S (or Up and Down), sidestep with A and D, and turn with Left and Right. Walk into a barrel to push it; barrels collide with the walls and with each other. Escape quits.

## What it shows

- Inheriting the extension's `Engine` class and overriding `IsLocationSolid` to describe a map
- Procedural wall, floor and ceiling textures through `SelectSceneryPixel`, shaded by distance
- Objects drawn as see-through billboards through `SelectObjectPixel`, with `GetObjectWidth` and `GetObjectHeight`
- `WorldObject` movement (`Walk`, `Strafe`, `Turn`, `Stop`) with collision against the scenery and other objects
- Placing the camera with `SetCamera` and drawing the view with `Render`
