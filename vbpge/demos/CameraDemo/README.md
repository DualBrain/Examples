# Camera Demo

A little hero walks about a world four times the size of the screen, while a 2D camera follows it in the mode you pick.

**Level:** 201

## Run it

```
dotnet run
```

Walk with the arrow keys or WASD. Keys 1 to 5 choose the camera mode (Simple, EdgeMove, LazyFollow, FixedScreens, SlideScreens), P changes the palette of the ground, B turns the world boundary on or off and Escape quits.

## What it shows

- `Camera2D` with its five modes, a target, a world boundary and `GetViewPosition`
- `Palette` (Spectrum, ColdHot, Greyscale) sampled to color the ground tiles
- `Animate2D` frame sequences and an animation with idle and walk states
- A sprite sheet drawn in code into a `Renderable` and drawn as a partial decal, flipped to face the way the hero walks
- Drawing only the tiles that can be seen
