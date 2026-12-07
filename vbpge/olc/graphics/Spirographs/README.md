# Spirographs

Draws spirograph curves with a pen carried by a small gear rolling inside a large one, with sliders to change the gears.

**Level:** 201

Inspired by javidx9's spirograph work, which is written in C++. This is the same program in Visual Basic; the source has no video link. The window title is "Tinkering with Spirographs".

## Run it

```
dotnet run
```

Three sliders set the radius of the fixed gear, the radius of the moving gear and the pen offset. Hold the space bar or the Draw! button to draw. Press R or the Clear All button to start over, and the check box hides or shows the gears.

## What it shows

- The parametric motion of a gear rolling inside another gear, with the pen position worked out from the angle and the gear ratio
- Using the engine's QuickGui sliders, buttons and check box
- Drawing the curve into an off-screen `Sprite` with `SetDrawTarget` so it stays on screen
- A `Palette` class that blends a list of colors, used to change the pen color along the curve
