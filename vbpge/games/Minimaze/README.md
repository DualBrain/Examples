# Minimaze

A first-person maze walker built on a raycaster: walls of different colors are drawn as vertical stripes, one for each column of the screen.

**Level:** 301

Inspired by the article [Building a self-contained game in C# under 2 kilobytes](https://migeel.sk/blog/2024/01/02/building-a-self-contained-game-in-csharp-under-2-kilobytes/). The original C# version is at [MichalStrehovsky/minimaze](https://github.com/MichalStrehovsky/minimaze).

## Run it

```
dotnet run
```

Walk with W, A, S, D or the arrow keys: up and down move forward and back, left and right turn. You cannot walk through walls. The window is 640 by 480.

## What it shows

- Raycasting with a camera plane and a direction vector
- Walking a ray through a 24 by 24 tile map with the DDA (digital differential analyzer) algorithm
- Using the perpendicular wall distance to avoid a fisheye effect
- Shading walls that face the other way by darkening their color
- Reading several keys at once and combining them with a flags enum
