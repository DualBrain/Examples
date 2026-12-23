# Golf

An eighteen-hole round of golf with commentary. You give your handicap and your worst problem (hook, slice, distance, traps or putting), then pick a club for each shot, gauge a percentage of a full swing near the green, and putt, while the program reports fairway, rough, trees, water, traps and out of bounds.

**Level:** 301

## What it shows
- `READ D,P,L(1),L(2)` fetches each hole's distance, par and the hazards on the right and left from the `DATA` lines at 1700 to 1708.
- `D1=INT(((30-H)*2.5+187-((30-H)*.25+15)*C/2)+25*RND(1))` turns club number, handicap and chance into a shot distance.
- `O=(RND(1)/.8)*(2*H+16)*ABS(TAN(D1*.0035))` and `SQR` compute how far off line the ball goes and how far from the hole it ends up.
- `GOSUB 400` prints the lie (fairway, rough, trees, adjacent fairway, trap, water or out of bounds) from a code stored in `L(0)`.

## What you might learn
- Handicap feeds the calculations, so a higher handicap shortens shots and widens the miss.
- Trigonometry and the Pythagorean theorem estimate how far the ball ends from the pin, combining distance error and sideways error.
- Hazard codes stored in an array let the same code print messages and also steer what happens on the next shot.
- A long program like this is built from many small decisions, each a tested range of a random number.

## Try it
- Change the handicap limit of 30 in lines 100 and 110.
- Edit the `DATA` to change a hole's length or par.
- Change `G1=18` on line 10 to play a shorter round.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run GOLF.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
