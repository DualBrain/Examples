# Lunar Landing

A text-based lunar module landing simulation. Each turn you enter a time interval, a percent of engine thrust and an attitude angle, and the program shows height, distance from the landing site, speeds and fuel, until you land softly, crash, run out of fuel or are lost in space.

**Level:** 301

## What it shows
- `INPUT T1,F,P` reads time, thrust and angle in one line, and the checks around lines 595 to 620 reject impossible values with messages.
- `S=SIN(P)` and `C=COS(P)` split the thrust into components after converting degrees to radians with `P*3.14159/180`.
- `FOR I=1 TO N` integrates the motion in small time steps, updating height, velocity, angle and fuel each step.
- The metric or English choice sets `Z`, `M$` and `G3`, so the same physics prints in either unit system.

## What you might learn
- The program is a physics simulation: acceleration changes velocity, velocity changes position, repeated in small steps.
- Using smaller steps for long burns (the `N=T1/20` logic) trades speed for accuracy.
- Fuel is consumed with thrust and the mass of the module falls, so the same thrust accelerates it more as it burns.
- The remark at the top says there is no chance involved: the same inputs always give the same flight, so a good landing can be planned.

## Try it
- Try the example inputs shown in the instructions, `10,65,-60`, and compare flights with other values.
- Change the starting fuel `M1` (line 85) to make landing easier or harder.
- Change the touchdown speed limits in lines 880 and 885 to make landings more or less forgiving.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run LEM.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
