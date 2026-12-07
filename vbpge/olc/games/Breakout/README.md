# Breakout

A short Breakout game: a bat, a ball and a wall of blocks drawn from a text map of the level.

**Level:** 101

Inspired by javidx9's [Code-It-Yourself Breakout in 30 minutes?](https://youtu.be/Il6kREcjdzE), which is written in C++. This is the same program in Visual Basic.

## Run it

```
dotnet run
```

Move the bat along the bottom with the left and right arrows. The ball bounces off the walls, the bat and the green blocks, which disappear when hit. If you miss the ball, it restarts from the middle of the screen in a random direction.

## What it shows

- A level held as one string of characters (`#` wall, `1` block, `.` empty) in a 16 by 15 grid
- Moving a ball in small steps and finding the grid cell it moved into
- Bouncing by flipping the ball's direction on the axis where the cell changed
- Drawing the level, the ball and the bat with the engine's fill, circle and line calls
