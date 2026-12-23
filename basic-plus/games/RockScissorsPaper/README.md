# Rock, Scissors, Paper

The classic hand game: you say how many games to play (up to 10), choose 3 for rock, 2 for scissors or 1 for paper each round, and the computer picks at random and tells you who won, with a final score.

**Level:** 101

## What it shows
- A random choice with `X=INT(RND(1)*3+1)` and a branch on it with `ON X GOTO 140,150,160`.
- A single-line validity test: `IF (K-1)*(K-2)*(K-3)<>0 THEN PRINT "INVALID.": GOTO 90` is zero only when `K` is 1, 2 or 3.
- A `FOR G=1 TO Q` loop over the games, with the number of games limited by `IF Q<11`.
- Running totals `H` (yours) and `C` (the computer's), with the ties worked out at the end as `Q-(C+H)`.

## What you might learn
- How the rules of the game turn into comparisons of numbers: the same choice, a larger number, or the special case of rock against paper.
- Why the choices are numbered 1 to 3 in the order paper, scissors, rock: it lets the code compare them instead of listing all nine pairings.
- That a computer player choosing uniformly at random cannot be beaten in the long run, whatever you choose.
- How multiplying factors gives a clever test for "one of these values".

## Try it
- Change the limit in line 40 to allow more games.
- Make the computer print the running score after every game by adding a `PRINT` in line 255.
- Make the computer prefer rock by changing line 80 so that 3 comes up more often.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run ROCKSP.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
