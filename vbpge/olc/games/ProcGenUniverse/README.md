# Procedural Generation Universe

A galaxy generated from nothing but coordinates: scroll through an endless field of stars and click one to see its planets and moons.

**Level:** 201

Inspired by javidx9's [Procedural Generation: Programming the Universe](https://youtu.be/ZZY9YE7rZJw), which is written in C++. This is the same program in Visual Basic. The source has a note that overflow checks were disabled for this program, and the random number generator handles its 32-bit overflow by hand.

## Run it

```
dotnet run
```

Scroll the galaxy with W, A, S and D. Stars are drawn at the center of each 16 pixel sector, and the one under the mouse gets a yellow ring. Left-click a star to open a panel at the bottom showing the star and its planets and moons.

## What it shows

- Using the sector coordinates as a seed, so the same star is always created in the same place without storing anything
- A 32-bit pseudo-random number generator (the Lehmer generator) built on unsigned integers
- A `StarSystem` class that decides whether a star exists, its size and color, and its planets and moons
- Drawing stars and a detail panel with circles and rectangles
