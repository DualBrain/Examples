# Sine Wave

Prints the words CREATIVE and COMPUTING on alternating lines, each indented by a sine function, so the words trace a wave down the page.

**Level:** 101

## What it shows
- `FOR T=0 TO 40 STEP .25` to step through angles in small increments.
- `SIN(T)` scaled and shifted with `INT(26+25*SIN(T))` to choose a screen column.
- `TAB(A)` to position each word at that column.
- A flag `B` toggled between 0 and 1 to alternate the two words.

## What you might learn
- A sine wave swings between -1 and 1; multiplying by 25 and adding 26 maps it onto columns 1 to 51 of the screen.
- Plotting in text uses `TAB` as the x coordinate and the line number as y.
- A toggle flag is the simplest way to alternate between two actions.
- The step size .25 sets how smooth the wave looks.

## Try it
- Change `STEP .25` on line 110 to `.5` or `.1` to see the wave coarser or smoother.
- Change the 25 on line 120 to 15 to make a narrower wave.
- Replace the two words with your own, on lines 150 and 180.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SINEWAVE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
