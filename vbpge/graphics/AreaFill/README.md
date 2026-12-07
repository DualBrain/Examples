# Random Area Filling

Randomly placed colored discs or squares that only land where there is empty space, so the screen slowly packs itself full.

**Level:** 201

## Run it

```
dotnet run
```

Each frame picks a random position, size and color and tests whether that area is still empty. If it is, a filled shape is drawn there. The first mode uses circles. Press Space to clear the screen and switch to squares. Press Escape to quit.

## What it shows

- Testing for collisions by reading the screen with `GetPixel`
- Filling shapes pixel by pixel with `Draw`
- Building a 256-color gradient palette at startup
- Using a mode flag that the Space key toggles
