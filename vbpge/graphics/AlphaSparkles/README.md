# Alpha Sparkles

Hold the mouse button to spray translucent white and grey rays that build up into a glowing starburst.

**Level:** 101

## Run it

```
dotnet run
```

Hold the left mouse button and move the mouse: 200 faint lines of random length and direction are drawn from the pointer every frame, and they brighten where they overlap. Press Space to clear the screen and Escape to quit.

## What it shows

- Alpha blending with `SetPixelMode(Pixel.Mode.Alpha)` and pixels that carry a low alpha value
- Reading the mouse with `GetMouse` and `GetMouseX` / `GetMouseY`
- Random rays with `DrawLine`, using `Rnd` for the length and angle
- Keyboard checks with `GetKey`
