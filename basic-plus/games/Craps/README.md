# Craps

Plays craps against the computer. You bet dollars and the computer throws the dice: a 7 or 11 wins, a 2, 3 or 12 loses, and anything else becomes your point, which must come up again before a 7. Your running total is tracked across rounds.

**Level:** 101

## What it shows
- `INT(7*RND(1))` for each die, added into `X` (lines 40-42).
- `IF X=... GOTO` ladders to sort the first roll into natural, craps and point (lines 50-170).
- `LET R=R+F` to keep a running total of winnings and losses (line 210) and `INPUT M` to ask whether to play again (line 330).
- A loop of `RND(0)` calls whose length the player types in, to burn through random numbers (lines 21-26).

## What you might learn
- The craps rules are a small state machine: a first roll wins, loses or sets the point, and later rolls end the round only on the point or a 7.
- Win and loss are handled by a signed wager: `F=0-F` flips the sign of the bet so one routine updates the balance (lines 197, 206, 292).
- The program pays 2 to 1 for making the point (line 312); real craps pays even money, so the payoff is a design choice.
- Each die is `INT(7*RND)`, which gives 0 to 6, so totals of 0 and 1 are re-thrown (lines 60, 65, 240, 255); a normal die is `INT(6*RND(1))+1`.

## Try it
- Change lines 40-41 and 230-231 to `INT(6*RND(1))+1` to use real dice; the re-roll tests then never fire.
- Change the payoff in line 312 from `2*F` to `F` for even money.
- Add a starting bankroll and stop the game when the player cannot cover the wager.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run CRAPS.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
