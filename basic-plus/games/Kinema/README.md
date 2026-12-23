# Kinema

A physics drill about a ball thrown straight up. The program gives a random starting speed and asks how high it goes, how long until it returns, and its speed after a given time. Answers within 15 percent count as correct, and your score out of 3 is shown.

**Level:** 101

## What it shows
- `V=5+INT(35*RND(1))` for a random starting velocity (line 110).
- A shared `GOSUB 500` subroutine that reads the answer with `INPUT G`, compares it with the correct value `A` and keeps score in `Q` (lines 500-530).
- `ABS((G-A)/A)<.15` to test whether an answer is within 15 percent (line 502).
- `^` for squaring (line 115) and `PRINT` with `;` to put values into sentences.

## What you might learn
- With gravity taken as 10 meters per second squared, the maximum height is `v^2/20` (line 115), the time to return is `v/5` (line 120), and the velocity after t seconds is `v-10t` (line 132).
- A relative error test is a better way to accept close answers than an absolute one, because it works for large and small values.
- Putting repeated work (reading and checking an answer) in one subroutine avoids repeating code.
- The program loops forever, giving a new problem each round.

## Try it
- Change `.15` in line 502 to a stricter or looser tolerance.
- Use 9.8 instead of 10 for gravity in lines 115, 120 and 132 and adjust the formulas.
- Add a fourth question, such as the speed when the ball returns to the ground, and change the score text in line 150.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run KINEMA.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
