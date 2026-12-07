# Raytracing Tex

A ray tracer that draws six reflective spheres over a checkered floor and a sky gradient, one pixel at a time.

**Level:** 301

## Run it

```
dotnet run
```

The whole picture is traced once, when the program starts, and then stays on the screen in an 800 by 400 window, so expect a short wait before it appears. There are no controls.

## What it shows

- Casting a ray for every pixel and testing it against spheres
- Following reflections by bouncing the ray off a sphere and tracing again
- A checkered floor chosen from the hit position
- A sky gradient blended from the ray direction
- Drawing a finished picture pixel by pixel in `OnUserCreate`
