# Fake Copper

Horizontal shaded bars that wave up and down in front of a scrolling starfield, imitating the "copper bar" effect of the Amiga.

**Level:** 201

## Run it

```
dotnet run
```

Five bars sway over stars that scroll to the left at three speeds. Press Escape to quit.

## What it shows

- Building a gradient from white to black in the SpecBAS palette
- Drawing each bar as a stack of `DrawLine` rows, brightening toward the middle and fading again
- Moving the bars with a sine wave that advances every frame
- A starfield held in an array, with stars wrapping around when they leave the screen
- Choosing a star's color from its speed
