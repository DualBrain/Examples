# Slalom

A giant slalom ski race: you choose the number of gates (up to 25) and rate yourself as a skier, then at each gate you pick how much to speed up or slow down, trying to stay under the gate's top speed while keeping your time low enough to win a medal.

**Level:** 201

## What it shows
- A table of top speeds per gate kept in `DATA` (lines 1810 and 1820) and read one gate at a time with `READ Q`.
- A command menu: `INPUT A$` accepts "INS", "MAX" or "RUN", and the "MAX" command reads and prints the whole table with a `FOR B=1 TO V` loop.
- `ON O1 GOTO 1130,1010,1170,1080,1190,1100,1150,1210` in a subroutine to turn the option you type (0 to 8) into a speed change.
- Random speed changes of different sizes, such as `S=S+INT(RND(1)*(10-5)+5)` for "speed up a lot" and `INT(RND(1)*(4-1)+1)` for "a teensy".
- Medal counters kept in the arrays `G(1)`, `S(1)` and `B(1)` and printed at the end.

## What you might learn
- How risk and reward trade off: going faster than the gate's limit `Q` lowers your time (`T=T+(Q-S+1)`), but the chance of a wipe-out grows with how far over you are (`((S-Q)*.1)+.2`).
- How a program gives the player a choice of actions with different random effects instead of a single exact input.
- How a rating of the player (1 to 3) changes the time needed for each medal, so the same race is judged differently for each skill level.
- How the "cheat" option (8) is a gamble: a 70 percent chance of being caught, otherwise a small time penalty of 1.5 seconds.

## Try it
- Edit the numbers in the `DATA` lines at 1810 and 1820 to design your own course.
- Change the medal limits in lines 710 to 730 (`1.5`, `2.9`, `4.4`) to make a medal easier or harder.
- Lower the 70 percent in line 1220 to make cheating a better bet.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run SLALOM.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
