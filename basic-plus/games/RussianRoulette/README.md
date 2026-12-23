# Russian Roulette

A very short game of chance. You take turns spinning a revolver cylinder and pulling the trigger. Each pull has a one in six chance of a bang. If you get past ten pulls, you win, and you can also give up and be called a chicken.

**Level:** 101

## What it shows
- `INPUT I` and `IF I<>2` read the choice of pulling the trigger (1) or giving up (2).
- `IF RND(1)>.833333 THEN 70` gives a one in six chance of the bang on each pull.
- A counter `N` counts the pulls, and `IF N>10 THEN 80` ends the game with a win.
- `PRINT "- CLICK -"` and `GOTO 30` loop until something happens.

## What you might learn
- Probability: with one chance in six per pull, getting through eleven pulls has a chance of about 13 percent, since (5/6) to the 11th power is about 0.13.
- Independent events: every pull has the same chance, no matter how many clicks came before.
- Why the number is .833333: it is 5/6, so a random value above it, with chance 1/6, is the bang.
- How a tiny program can still tell a complete story with a loop and a few messages.

## Try it
- Change `.833333` in line 40 to `.9` to make the gun safer, or `.5` for a deadlier one.
- Change the 10 in line 45 to 5 for a shorter game.
- Add a counter that keeps track of how many times players have survived.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run RUSROU.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
