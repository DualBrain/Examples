# Car Crime City 2

The second part of the top-down city game: a larger, multi-file version with an editable 3D city, loaded models and textures, and cars and pedestrians that drive and walk around on their own.

**Level:** 301

Inspired by javidx9's [BIG PROJECT 2-in-1! Top Down City Based Car Crime Game #2](https://youtu.be/fIV6P1W-wuo), which is written in C++. This is the same program in Visual Basic. It needs its `assets` folder, which holds the configuration file, the textures, the Wavefront model files for buildings and vehicles and an example city. The configuration file is read with the NLua package.

## Run it

```
dotnet run
```

The game starts in edit mode. Hold the left mouse button to select cells, right-click to clear the selection, hold the middle button to pan and use the mouse wheel to zoom. Then use G for grass, P for pavement, W for water, Q for a building and R for a road. C spawns a vehicle and V a pedestrian on the selected cells. Tab switches between editing and driving; when driving, use the arrow keys to steer and move forward. Escape quits.

## What it shows

- A city built from a `Cell` base class and `CellRoad`, `CellBuilding`, `CellPlane` and `CellWater` subclasses, held in a `CityMap` that can be loaded from a file
- Settings read from a Lua configuration file, and textures and OBJ models loaded by name into dictionaries
- Roads that choose their shape from their neighbors and build tracks for traffic
- Automata that follow nodes and tracks along the roads
- The engine's 3D pipeline with lighting, and finding the point on the ground under the mouse
