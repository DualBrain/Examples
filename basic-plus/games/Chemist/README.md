# Chemist

A short quiz game about diluting a fictitious acid: given a random amount of acid, you must say how much water to add so the mix is 7 parts water to 3 parts acid. Miss by more than five percent and you are dissolved, and you have nine lives.

**Level:** 101

## What it shows
- `A=INT(RND(1)*50)` picks the random amount of acid.
- `W=7*A/3` computes the correct water amount from the ratio.
- `D=ABS(W-R)` and the test `IF D>W/20` allow an error of five percent.
- A counter `T=T+1` with `IF T=9` ends the game after nine failures.

## What you might learn
- Proportions: 7 parts water to 3 parts acid means the water is 7/3 of the acid.
- Tolerance checks: comparing the absolute error to a percentage of the right answer is a common way to accept 'close enough'.
- How a game loop works with a lives counter and a fresh random start each round.
- Why `ABS` is needed: you can be wrong by adding too much or too little water.

## Try it
- Change `W/20` in line 150 to `W/10` for an easier game or `W/50` for a harder one.
- Change the 9 in line 230 to give the player more or fewer lives.
- Change the ratio in line 110 (and the instructions) to another, such as 4 parts water to 1 part acid.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run CHEMIST.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
