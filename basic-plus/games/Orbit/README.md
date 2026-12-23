# Orbit

You are defending a planet from a cloaked Romulan ship in a circular orbit at an unknown height and speed. Each hour you fire a photon bomb at an angle and distance you pick, and you are told how far it exploded from the ship. You have seven hours to land a bomb within 5,000 miles.

**Level:** 201

## What it shows
- Hidden values set with `RND`: the starting angle `A=INT(360*RND(1))`, the distance `D` and the angular speed `R`.
- `ABS` and a wrap-around test (`IF T<180`) to find the smaller angle between your shot and the ship.
- `COS` with `T*3.14159/180` to convert degrees to radians in the distance formula on line 430.
- A loop of seven hours, with `INPUT` of the angle and range and a replay prompt.

## What you might learn
- The distance between your bomb and the ship is the law of cosines: `C=SQR(D*D+D1*D1-2*D*D1*COS(T))` for two points at distances D and D1 and an angle T between them.
- The ship moves a constant number of degrees per hour (line 370), so the first hours are for measuring and later hours for predicting.
- Each reading gives a distance, not a direction, so you need several to triangulate.
- Degrees and radians are not interchangeable; the program converts explicitly.

## Try it
- Give yourself more hours by changing the 7 on line 310.
- Change the hit radius 50 on line 450 to make the game harder or easier.
- Print the answer after a failure by showing `A` and `D` at line 490.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run ORBIT.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
