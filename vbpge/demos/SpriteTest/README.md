# Sprite Test

A thousand small sprites jitter over a tiled background, a simple test of how fast the engine draws sprites with transparency.

**Level:** 101

## Run it

```
dotnet run
```

The window shows a background tiled with one image and 1,024 copies of a second image that wander randomly, one pixel at a time. There are no controls. The two images are loaded from the `assets` folder next to the program.

## What it shows

- Loading sprites from image files with `New Sprite("assets/sprite1.png")`
- Drawing into a sprite with `SetDrawTarget`, here to build the background once and then draw it each frame with `DrawSprite`
- Transparent drawing with `SetPixelMode(Pixel.Mode.Mask)`
- Limiting the update rate to about 60 times a second with the elapsed time
