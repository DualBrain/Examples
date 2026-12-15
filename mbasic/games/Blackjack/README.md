# Blackjack

The card game 21 for one to seven players against a dealer. You place bets, then stand, hit, double down or split pairs; the program also handles insurance, dealer blackjack, a reshuffling deck and a running total of winnings for each player and the dealer.

**Level:** 301

## What it shows
- `DIM P(15,12),Q(15),C(52),D(52),T(8),S(7),B(15)` and `R(15)` hold the hands, deck, discard pile and bets in arrays.
- `DEF FNA(Q)=Q+11*(Q>=22)` and expressions like `Q1-11*(Q1>=11)` use comparisons as 0 or -1 in arithmetic.
- `D$="N A  2  3 ..."` with `MID$(D$,3*X-2,3)` prints card names from one packed string, and `I$="H,S,D,/,"` drives the reply check.
- `GOSUB 100` deals a card (reshuffling with `RND` when the deck runs low), and `ON H GOTO 2550,2410,2510,2600` dispatches the player's choice.

## What you might learn
- A hand total is packed into one number: 2 to 10 hard, 11 to 21 soft (an ace counted as 11), 22 to 32 hard 11 to 21, and a negative value means bust.
- The shuffle at lines 170 to 220 swaps each position with a randomly chosen remaining card, a standard way to shuffle without repeats.
- The dealer follows a fixed rule: draw until the total reaches 17 or more.
- Split hands use extra rows of the arrays (hand I plus the number of players plus one), a simple way to add hands without changing the structure.

## Try it
- Change the dealer's stand total in lines 3040 and 3095 and watch the dealer's results over many hands.
- Change the bet limit of 500 in line 1910.
- Change the 1.5 in line 2450 to pay a different blackjack bonus.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run BLACKJCK.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
