# Plinko

A Plinko board simulation: 5,000 dots stream across the screen, and at regular steps each one moves randomly up or down, so the crowd spreads out into a bell shape.

**Level:** 101

## Run it

```
dotnet run
```

A 800 by 600 window shows the dots drifting from left to right and spreading out. There are no controls.

## What it shows

- Simulating thousands of independent particles with a two-dimensional array
- A random coin flip at each step, which builds up a normal distribution
- Redrawing every dot on every frame
