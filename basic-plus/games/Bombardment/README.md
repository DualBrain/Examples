# Bombardment

A two-player game against the computer on a grid of 25 numbered outposts. You secretly place four platoons, the computer places its own four, and then you take turns firing at one outpost each until one side has lost all four.

**Level:** 201

## What it shows
- Random positions chosen with `INT(RND(1)*25)+1`, then re-chosen when two collide (`IF C=D THEN 390`).
- A hit counter per side (`Q=Q+1` for the computer's losses, `Z=Z+1` for yours) with messages picked by `IF Q=1 THEN 770`.
- `DIM M(100)` as a memory of the computer's past shots, searched in a `FOR T=1 TO N` loop so it never fires at the same spot twice.
- Nested `FOR` loops with `PRINT I,I+1,I+2,I+3,I+4` to print the 5 by 5 reference matrix.

## What you might learn
- The computer fires completely at random, remembering only what it has already tried; the game is mostly luck plus your own placement.
- A list of past values is a simple way to enforce no repeats when sampling at random.
- Hidden state: the computer's four spots are held in variables and only revealed through hit messages.
- Expect about 25 shots per side in the worst case, since each shot removes one possibility.

## Try it
- Change the grid size from 25 to 36 by editing the `25` in lines 380-410 and 570 (and the printed matrix at lines 270-300).
- Add a check after line 490 that your four positions are all different and between 1 and 25.
- Make the computer smarter: after a hit, have it try a neighboring number first.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BOMBARD.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
