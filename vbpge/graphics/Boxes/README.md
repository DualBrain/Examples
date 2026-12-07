# Boxes

Rows of wireframe boxes in green, yellow and cyan, drawn with simple perspective and swaying from side to side.

**Level:** 201

## Run it

```
dotnet run
```

Three rows of boxes recede into the distance and sway in a wave. The animation runs at about 50 frames per second. There are no controls.

## What it shows

- A hand-written perspective projection (`Proj`) that turns 3D coordinates into screen positions
- Drawing each box as wireframe with `DrawRect` and `DrawLine`
- Using sine to move rows of objects in a wave
- Capping the frame rate with accumulated `elapsedTime`
