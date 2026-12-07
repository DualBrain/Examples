# Isometric Tiles

A small isometric world: click a tile to cycle it through a visible tile, trees, a beach and water, with the tile under the mouse picked correctly.

**Level:** 201

Inspired by javidx9's [Coding Quickie: Isometric Tiles](https://youtu.be/ukkbNKTgf5U), which is written in C++. This is the same program in Visual Basic. The program loads its tile sheet from the `assets` folder next to it.

## Run it

```
dotnet run
```

A 14 by 10 world is drawn on a white background and the tile under the mouse is highlighted. Left-click to change it to the next kind of tile. The mouse and cell coordinates are shown in the corner.

## What it shows

- Converting a cell position to isometric screen coordinates
- Picking the cell under the mouse by finding the rectangular cell, then correcting it with a colored lookup in the sprite sheet
- Drawing parts of one sprite sheet with `DrawPartialSprite`, drawing from back to front so closer tiles cover farther ones
- Using mask mode for transparent pixels and alpha mode for the highlight
