# Retro Arcade Racer

A pseudo-3D arcade racer in the style of OutRun: a road that bends into the distance, hills, striped curbs and lap times, all drawn with simple perspective math.

**Level:** 201

Inspired by javidx9's [Code-It-Yourself! Retro Arcade Racing Game - Programming from Scratch (Quick and Simple C++)](https://youtu.be/KkMZI5Jbf18), which is written in C++. This is the same program in Visual Basic. The screen is much larger than in the original console version so that the car and the text could be drawn with the engine's text routine.

## Run it

```
dotnet run
```

Hold the up arrow or the space bar to accelerate and use the left and right arrows to steer. If you steer too far from the line the road is taking, you slow down. The top left shows distance, curvature and speed, and the current lap time and the last three laps appear below.

## What it shows

- A track described as a list of sections, each with a curvature and a length, and a car that moves along it
- Pseudo-3D road drawing: for every screen row, the road width and center are worked out from a perspective factor
- Alternating grass and curb colors from a sine wave, which gives the feeling of movement
- Hills drawn as a rectified sine wave that shifts with the accumulated curvature
- Lap timing and a car drawn from text, changing shape as you steer
