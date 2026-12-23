# Acey Ducey

Draws two cards from 2 through ace (jack, queen, king and ace count as 11 through 14), always with the lower card first, then asks how much you want to bet that a third card falls strictly between them. You start with 100 dollars; a bet of 0 skips the hand with a taunt, and the game ends when you lose your last dollar.

**Level:** 101

## What it shows
- Random cards with `INT(14*RND(1))+2`, redrawn until the first card is lower than the second (`IF A>=B THEN 270`).
- Face cards turned into names with a chain of `IF A=11 THEN 420` style tests that print JACK, QUEEN, KING or ACE.
- `INPUT` for the bet, checked against your bankroll (`IF M<=Q`) with a rebuke when you bet too much.
- A win test written as two comparisons, `IF C>A` and `IF C>=B`, so a card equal to either end loses.

## What you might learn
- The odds depend on the gap between the two cards: a pair that is far apart wins often, adjacent cards almost never.
- Betting is a decision under uncertainty; the 0 option lets you pass on bad hands, which is where the strategy lies.
- Cards are stored as numbers and only converted to names when printed, a common way to keep game logic simple.
- This program pays even money on a win, so the bet size, not the payout, is the only thing you control.

## Try it
- Change the starting money in lines 100 and 110 from 100 to another amount.
- Make a win pay double by changing line 210 to `Q=Q+2*M`, and see how the strategy changes.
- Print the chance of winning before the bet: the count of ranks strictly between A and B is `B-A-1` out of 13.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run ACEYDUCY.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
