# Bouncing Balls 3

Twenty green circles bounce around the window and reverse direction when they hit the edges.

**Level:** 101

## Run it

```
dotnet run
```

All balls start at the same spot and fly off in random directions at slow speeds. Press Escape to quit.

## What it shows

- Keeping the position and velocity of each ball in parallel arrays
- Bouncing off walls by flipping the sign of a velocity
- `DrawCircle` for each ball and `Clear` to redraw every frame
- Limiting the update rate to about 60 per second with `elapsedTime`
