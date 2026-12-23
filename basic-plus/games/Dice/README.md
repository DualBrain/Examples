# Dice

Rolls a pair of dice as many times as you ask and prints a table of how many times each total from 2 to 12 came up, so you can see the shape of the distribution.

**Level:** 101

## What it shows
- Random whole numbers with `INT(6*RND(1)+1)`, used twice for the two dice.
- A tally array `DIM F(12)` where `F(R)=F(R)+1` counts each total, with the total itself used as the subscript.
- `FOR S=1 TO X` to repeat the roll, and a second `FOR V=2 TO 12` loop to print the results.
- `PRINT V,F(V)` with a comma to set the two columns, and a restart test `IF Z$="YES" THEN 80`.

## What you might learn
- Why 7 comes up most often: there are six ways to make 7 with two dice, but only one way to make 2 or 12.
- How a frequency table works: use the value as an index into an array and add one.
- The law of large numbers: with 36 rolls the table is lumpy, with thousands of rolls it approaches the triangle shape.
- Why the program warns about numbers over 5000: more rolls means a longer loop.

## Try it
- Try 36, 360 and 3600 rolls and compare how close the counts are to 1, 2, 3, 4, 5, 6, 5, 4, 3, 2, 1 times the number of rolls divided by 36.
- Add a third die by inserting another roll after line 150 and changing `DIM F(12)` and the loops to 18.
- Print each count as a percentage of `X` in line 210.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run DICE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
