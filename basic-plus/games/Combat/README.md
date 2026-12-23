# Combat

A war game against the computer: each side has 72000 soldiers, you split yours among army, navy and air force, then choose which branch to send into battle and how many men, and the program reports the results and decides who won.

**Level:** 201

## What it shows
- Reading three numbers with `INPUT` and repeating the question if they total too many: `IF A+B+C>72000 THEN 5`.
- `ON Y GOTO 100,200,300` and `ON G GOTO 1600,1700,1800` to branch on the branch of service chosen.
- Comparing the force you send with thirds of what you have, as in `IF X<A/3` and `IF X<2*A/3`, to pick one of three outcomes.
- Tabular output with commas in `PRINT,"YOU","ME"` and `PRINT "ARMY",A,D`.
- Rejecting impossible input: `IF X>A THEN 20` makes you send no more men than you have.

## What you might learn
- How a game state is a handful of numbers (six forces) that each event changes by a fraction, with `INT` keeping them whole.
- How a final result can be decided by comparing totals: lines 2002 and 2005 test whether your total is more than 3/2 or less than 2/3 of the computer's, and anything between is a peace treaty.
- That the computer in this version does not choose moves; the outcome of each attack depends only on how many men you send, so you can work out a good plan by reading the thresholds.
- How to read branching code: many separate result messages are all reached by comparing one number to a few cutoffs.

## Try it
- Change the starting forces in lines 14 to 16 and the printed 30000, 20000 and 22000 in lines 7, 9 and 11 together.
- Change the 3/2 and 2/3 in lines 2002 and 2005 to make a win harder or easier.
- Add a short message after line 2000 showing both totals.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run COMBAT.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
