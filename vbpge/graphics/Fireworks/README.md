# Fireworks

Rockets climb the screen, burst into fragments and then into fading stars, with gravity pulling everything down.

**Level:** 301

## Run it

```
dotnet run
```

A new rocket is launched at random every so often. Press Space to launch ten at once and Escape to quit.

## What it shows

- A particle system built from a `Firework` class held in a `List(Of Firework)`
- Three stages (rocket, fragment, star) where one particle is replaced by several when it explodes
- Velocity, gravity and fading with an alpha value that drops each update
- Drawing with `FillCircle` under `SetPixelMode(Pixel.Mode.Alpha)` for translucent sparks
- Removing dead particles safely by looping backward through the list
- An `Enum` for the stages and for an optional holiday color scheme
