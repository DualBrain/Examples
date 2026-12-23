# Lunar Landing 2

A text simulation of landing an Apollo capsule. Every 10 seconds you set the retro rocket burn rate from 0 to 200 pounds of fuel per second, watching altitude, speed and fuel, and try to touch down gently before the fuel runs out.

**Level:** 301

## What it shows
- `INPUT K` for the burn rate each 10-second turn, with the status line printed using `INT` for miles and feet.
- Several `GOSUB` subroutines (`GOSUB 420`, `GOSUB 330`) that calculate the capsule's next state and then commit it.
- Physics constants in variables: gravity `G=1E-03`, exhaust speed `Z=1.8`, mass `M` and fuel `N`.
- `SQR` for the time to reach the surface (line 240) and a series expansion for the rocket equation (lines 420-430).

## What you might learn
- The rocket equation involves a logarithm; the program replaces it with the first terms of a power series in `Q`, to avoid computing logs.
- The capsule is sub-stepped: if a step would pass the surface, it is shortened (lines 340-360) until it just reaches it.
- Burning fuel reduces the mass, so the same burn rate gives more push later; that is why the burn schedule matters.
- The landing result depends on the impact speed: 1.2 mph is perfect, up to 10 good, up to 60 stranded, and beyond that a crater.

## Try it
- Start with less altitude by changing `A=120` on line 140 and see how the best strategy changes.
- Change the gravity `G` on line 140 to model a different world.
- Change the 10-second turn on line 150 to 5 seconds for finer control.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run LUNAR.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
