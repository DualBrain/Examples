# Train

Generates a word problem about a car and a train traveling the same trip at different speeds, asks how long the trip takes by car, and tells you how far off your answer was.

**Level:** 101

## What it shows
- Three random values from `INT(25*RND(1))+40` and similar statements, giving the car speed, the hours difference and the train speed.
- Numbers printed inside a sentence with `PRINT " A CAR TRAVELING";C;"MPH CAN MAKE A CERTAIN TRIP IN"`.
- The formula `V=D*T/(C-T)` and a percent error `E=INT(ABS((V-A)*100/A)+.5)`.
- A repeat loop with `INPUT A$` and `IF A$="YES" THEN 10`.

## What you might learn
- How to solve the problem by hand: if the car takes x hours, the train takes x plus D hours at the same distance, so C times x equals T times (x plus D), which gives x equal to D times T over (C minus T).
- How a tolerance works: an answer within 5 percent counts as good, using a relative error instead of an exact match.
- How ABS and rounding produce a whole-number percent.
- Why the car must be faster than the train for the problem to make sense, and how the ranges in lines 10 and 20 guarantee that (the car is at least 40 and the train at most 38).

## Try it
- Change the ranges in lines 10 to 20 to make the problem easier (round-number speeds) or harder.
- Change the 5 in line 55 to make the answer check stricter.
- Add a score that counts the problems you got within the tolerance.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run TRAIN.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
