# Lunar Landing 3

You pilot a lunar module down from 1000 feet at 50 feet per second with 150 units of fuel; each second you enter how much fuel to burn, and the program reports height, speed and fuel and plots your height until you touch down, softly or not.

**Level:** 201

## What it shows
- Physics in a loop: each second `V1=V-B+5` updates the speed (the 5 is the Moon's pull, `B` the burn) and `H=H- .5*(V+V1)` updates the height using the average speed.
- Limits on the input: `IF B>30 THEN B=30` caps the thrust and `IF B>F THEN B=F` stops you burning fuel you do not have.
- `TAB` used for a table and a plot: `PRINT T;TAB(6);H;TAB(16);V;TAB(26);F;TAB(35);"I";TAB(H/15);"*"` puts a star at a column that follows the height.
- `SQR` in the touchdown calculation at line 700, and a restart with `INPUT "ANOTHER MISSION";A$`.

## What you might learn
- How a continuous motion is simulated in one-second steps with a new speed and position each step.
- How to find the exact moment of touchdown inside the last second: lines 680 to 730 solve a quadratic equation for the time `D`, which gives a more accurate landing speed than the last whole step.
- Why landing is a fuel budget problem: the engine can only slow you by 30 feet per second each second, and the 150 units run out.
- How a program decides success: a landing speed under 2 feet per second (`IF ABS(V1)<2`) counts, and exactly zero earns the "perfect" message.

## Try it
- Change the starting values in line 455 (`H=1000`, `V=50`, `F=150`) to make the landing easier or harder.
- Change the 5 in line 540 (the pull of gravity) together with the matching 5s in lines 690 to 730 to land on a body with a different gravity.
- Change the limit of 2 in line 810 to be stricter or more forgiving.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run ROCKET.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
