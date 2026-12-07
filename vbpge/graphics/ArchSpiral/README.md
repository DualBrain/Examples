# Archimedes Spiral

A single spiral drawn pixel by pixel from the polar equation of an Archimedean spiral.

**Level:** 101

## Run it

```
dotnet run
```

The spiral is drawn once at startup and centered in an 800 by 480 window. Press Escape to quit.

## What it shows

- Converting polar coordinates (a radius that grows with the angle) to screen positions with sine and cosine
- Plotting thousands of points with `Draw`
- Doing all the drawing once, in `OnUserCreate`
