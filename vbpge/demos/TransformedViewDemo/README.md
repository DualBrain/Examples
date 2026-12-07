# Transformed View Demo

A tile map you can pan and zoom, drawn in world units with a `TileTransformedView` so that decals, circles, a sprite and text all follow the view.

**Level:** 201

## Run it

```
dotnet run
```

You see a 64 by 64 map of grass, sand, water and trees, with a flag and a "START" label. Drag with the right mouse button or use the arrow keys to pan, turn the mouse wheel to zoom at the mouse, and press Home to go back to the start. The tile under the mouse is outlined, a grid appears when you zoom in far enough, and the top line shows the tile, the zoom and how many tiles are on screen.

## What it shows

- Creating a `TileTransformedView` and limiting its zoom with `SetScaleExtents` and `EnableScaleClamp`
- Panning and zooming with `HandlePanAndZoom`, `MoveWorldOffset`, `SetWorldOffset` and `SetWorldScale`
- Drawing only the visible tiles, found with `GetTopLeftTile` and `GetBottomRightTile`
- Drawing in world units: `FillRectDecal`, `FillCircle`, `DrawCircle`, `DrawSprite`, `DrawLineDecal`, `DrawRectDecal` and `DrawStringDecal`
- Finding the tile under the mouse with `GetTileUnderScreenPos`
