# Target

You are the weapons officer on the Starship Enterprise, shooting at a target in three-dimensional space. The program gives angles and an estimated distance, you fire by entering an X angle, a Z angle and a distance, and it tells you how far and in which direction you missed until you score a hit.

**Level:** 201

## What it shows
- `SIN` and `COS` to turn angles and distance into X, Y and Z coordinates (lines 280-290, 480).
- A conversion constant `R1=57.296` between degrees and radians (lines 100, 220, 420).
- The distance formula with `^` and `^(1/2)` to find how far the shot landed from the target (line 510).
- `ON R GOTO` to give a rougher distance estimate on the early shots and a better one later (lines 345-375).
- `IF X2<0 THEN` tests to report front or behind, left or right, above or below (lines 670-810).

## What you might learn
- Spherical coordinates (two angles and a distance) convert to rectangular X, Y, Z with `x = r*sin(b)*cos(a)`, `y = r*sin(b)*sin(a)` and `z = r*cos(b)` (lines 280-290).
- The distance between two points in 3D is the square root of the sum of the squared differences (line 510).
- The feedback of front, left and above lets you correct your next shot, so each miss narrows your search.
- Radians and degrees are two ways to measure an angle, and converting is a multiplication by 180/pi.

## Try it
- Make the hit radius larger or smaller by changing `D>20` in line 520.
- Change the self-destruct distance in line 410 (`P2<20`).
- Replace `P=3.14159` in line 100 with `P=ATN(1)*4` for more digits.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run TARGET.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
