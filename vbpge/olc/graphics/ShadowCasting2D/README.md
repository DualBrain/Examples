# Shadow Casting 2D

Line of sight in 2D: a light follows the mouse in a room of blocks, and only the area the light can reach is lit.

**Level:** 301

Inspired by javidx9's [Line Of Sight or Shadow Casting in 2D](https://youtu.be/fc3nnG2CG8U), which is written in C++. This is the same program in Visual Basic. The source also credits these references: [line segment intersection on Stack Overflow](https://stackoverflow.com/questions/563198/how-do-you-detect-where-two-line-segments-intersect), [Red Blob Games on visibility](https://www.redblobgames.com/articles/visibility/) and [ncase's Sight and Light](https://ncase.me/sight-and-light/). The program loads its light picture from the `assets` folder next to it.

## Run it

```
dotnet run
```

Left-click a tile to add or remove a block. Hold the right mouse button to cast light from the mouse position. The text at the top shows how many rays were cast and how many remained after duplicate points were removed.

## What it shows

- Converting a grid of tiles into a small set of edges by merging neighboring blocks
- Casting three rays at each edge end point (one at its angle and one a tiny amount to each side) and sorting the hits by angle to build a visibility polygon
- Drawing the polygon as a fan of filled triangles into an off-screen buffer
- Combining two off-screen sprites with `SetDrawTarget`, so a radial light picture shows only where the rays reach
