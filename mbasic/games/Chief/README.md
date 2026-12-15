# Chief

A number trick. Chief Numbers Freek has you think of a number, do a string of arithmetic on it, and tell him the result; he then names your original number. If you doubt him he shows the arithmetic, and if you still do not believe him he draws a lightning bolt.

**Level:** 101

## What it shows
- `LET C = (B+1-5)*5/8*5-3` undoes the whole chain of steps to recover the secret number.
- `IF A$="YES" THEN 60` and `IF D$="YES" THEN 500` read string answers and branch.
- `PRINT TAB(X) "X X"` inside `FOR X=30 TO 22 STEP -1` draws the lightning bolt, with `STEP -1` counting backward.
- `PRINT K"PLUS 3 EQUALS"F` mixes numbers and text in a step-by-step demonstration of the arithmetic.

## What you might learn
- The trick is algebra: whatever number you start with, the instructions are a reversible chain, so running the steps backward gives the original number.
- Doing each step as its own `LET` (lines 155 to 190) shows how a formula is built from simple operations.
- It is a small demonstration that arithmetic puzzles can be solved by inverting operations.

## Try it
- Change the steps in lines 60 and 70 (for example a different multiplier) and rework line 100 so the program still guesses right.
- Notice that answering anything but YES at line 40 still continues; make it stop instead.
- Redraw the bolt in lines 330 to 440 by changing the `TAB` values.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run CHIEF.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
