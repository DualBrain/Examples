# Cube

A game of crossing a 3 by 3 by 3 cube, with 27 locations, from corner 1,1,1 to corner 3,3,3 without stepping on one of five hidden mines. You type each move as three numbers, and you can bet money from a starting $500 on whether you make it.

**Level:** 201

## What it shows
- `INPUT P,Q,R` reads the three coordinates of your move in one statement.
- `LET A=INT(3*(RND(X)))` and its repeats pick the mine coordinates, with each zero replaced by a fixed 1, 2 or 3 in the lines that follow.
- Nested `IF ... THEN` tests on P, Q and R (lines 1130 to 1370) compare your position with each of the five mines.
- A bankroll in `A1`, a bet in `Z1` and the check `IF A1<Z1 THEN 1522` stop you from betting money you do not have.

## What you might learn
- Three-dimensional coordinates, and how a legal move is a change of one in exactly one coordinate.
- Rule checking: lines 940 to 1020 reject a move that raises a coordinate by more than one or raises two at once, and an illegal move loses the round.
- Risk and money: you cannot see the mines, so each step is a gamble, and the bet makes you weigh how much to risk.
- How a long run of near-identical statements, one set per mine, would be shorter with an array (a good rewrite exercise).

## Try it
- Rewrite the five mines as an array `M(I,1)` to `M(I,3)` with a loop over `I` in place of the repeated lines.
- Change the starting money in line 370 or the payout for winning (line 1550).
- Change the winning location from 3,3,3 (lines 1080 to 1120) to another corner.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run CUBE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
