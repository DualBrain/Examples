# Poker

A game of five-card draw poker against the computer, with $200 each. You see your hand, bet, choose up to three cards to replace, and the computer bets and draws too. If you run out of money you can sell your watch or diamond tie tack to the computer.

**Level:** 301

## What it shows
- `DIM A(50),B(15)` holds the deck and ranks, and `DEF FNA(X)` and `DEF FNB(X)` define a random digit and a remainder-of-100 function.
- Cards are numbers like 100*suit+rank, built in the deal routine (lines 1730 to 1840), which rejects duplicates.
- `GOSUB 1850` and `GOSUB 2170` print and evaluate hands, with a sort that compares and swaps cards (lines 2310 to 2400).
- String pieces in `H$` and `I$` (such as "A FLUS" and "H IN") are printed together to name hands.
- `INPUT H$` and `LEFT$(J$,1)="N"` handle the yes and no prompts for continuing and for selling items.

## What you might learn
- How to describe a card with one number and take it apart again with `INT(x/100)` and `x-100*INT(x/100)`.
- Hand evaluation: sort the five cards by rank, then pairs, threes, fours, straights and flushes show up from comparing neighbors.
- A betting model: the computer chooses between checking, opening, raising, seeing or folding using random numbers and the strength of its hand.
- Why this is a big program: many small subroutines share variables, so follow one hand from deal to showdown to see how they fit.

## Try it
- Change the ante from $5 in lines 160 to 220 to something larger.
- Change the starting money (200) in lines 40, 100 and 110.
- Make the computer play less boldly by changing the random chances in its opening and betting routines (lines 340 to 410 and 1220 to 1330).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run POKER.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
