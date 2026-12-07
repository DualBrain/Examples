# Boing Ball

The red and white checkered bouncing ball in the style of the Amiga demo, spinning above a purple grid with a grey shadow.

**Level:** 301

## Run it

```
dotnet run
```

A checkered ball bounces and moves from side to side on a grey background, spinning as it goes. Press Escape to quit.

## What it shows

- Building a sphere out of latitude and longitude points, then tilting, scaling and moving it each frame
- Filling polygons with a hand-written scanline algorithm (`FillPolygon`) that finds edge intersections for every row
- Alternating red and white tiles on the ball and drawing a shadow offset to the side
- A background grid with perspective lines drawn with `DrawLine`
- Animating the spin, the bounce and the sideways movement with accumulated `elapsedTime`
