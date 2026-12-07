# Asteroids

The classic arcade game: fly a wireframe ship, shoot the asteroids and watch them split into smaller ones.

**Level:** 201

Inspired by javidx9's [Code-It-Yourself! Asteroids (Simple C++ and Maths!)](https://youtu.be/QgDR8LrRZhk), which is written in C++. This is the same program in Visual Basic.

## Run it

```
dotnet run
```

Turn with the left and right arrows, thrust with the up arrow and fire with the space bar. Everything wraps around the edges of the screen. Shooting an asteroid scores points and breaks it up; hitting one with your ship restarts the game. The score is shown at the top.

## What it shows

- A `SpaceObject` class used for the ship, the asteroids and the bullets
- Acceleration changing velocity, and velocity changing position, scaled by `elapsedTime`
- Models stored as lists of points and drawn rotated and scaled as wireframes
- Wrapping coordinates around the screen and a circle test for collisions
- Splitting a hit asteroid into smaller ones and removing the spent objects
