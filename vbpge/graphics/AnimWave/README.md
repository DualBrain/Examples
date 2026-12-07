# Animated Sinewave

A grid of dots that forms a skewed three-dimensional surface and ripples like a wave.

**Level:** 201

## Run it

```
dotnet run
```

An 81 by 81 grid of single pixels is drawn in perspective-like offsets, and each dot's height follows a sine wave that moves over time. Press Escape to quit.

## What it shows

- A precomputed sine table with one entry per degree
- A two-dimensional height map where every cell holds a phase that advances each tick
- Projecting grid positions to the screen with scale and offset values
- Plotting each point with `Draw` after clearing the frame
- Limiting updates to about 120 per second
