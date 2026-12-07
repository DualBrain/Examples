# Gears

Seven colored gears of different sizes whose teeth ripple as they turn.

**Level:** 201

## Run it

```
dotnet run
```

The gears animate by themselves. Press Escape to quit.

## What it shows

- Tracing a gear outline as a closed polyline with `DrawLine`, where the radius is changed by a clamped sine wave to make the teeth
- Filling the shape with `FloodFill`, then adding a hub with `FillCircle` and `DrawCircle`
- One drawing routine reused with different position, size, color and direction values
- Driving the animation from the accumulated `elapsedTime`
- Colors taken from the SpecBAS palette
