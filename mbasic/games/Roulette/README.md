# Roulette

A roulette table with 38 pockets (1 to 36, 0 and 00) and 50 bet types, including straight numbers, dozens, columns, odd, even, red and black. You place several bets per spin against the house, and your winnings and the house's bank are shown after each spin.

**Level:** 201

## What it shows
- `INPUT` of bets as a number and an amount, stored with `DIM B(100),C(100),T(100),X(38)` (lines 1580-1790).
- `DATA` with the 18 red numbers, read with `RESTORE` and `READ R` to test for red or black (lines 1920-1960, 2560-2690, 2950).
- `ON T(C)-36 GOTO ...` to jump to the payoff routine for each type of bet (lines 2050-2060).
- `INT(RND(1)*100)` repeated until a result from 1 to 38 appears (lines 1830-1840).
- `FOR I=1 TO 72: PRINT "-";` and `TAB` to print a check if you break the house (lines 3000-3170).

## What you might learn
- Each bet type has its own payoff: 35 to 1 for a number, 2 to 1 for dozens and columns, and even money for the rest (lines 2150, 2430, 2780).
- The wheel's 0 and 00 are stored as 37 and 38 and pay only on their own bets, which gives the house its edge.
- Throwing away random numbers outside 1 to 38 keeps every pocket equally likely without needing a modulus.
- Tracking both `P` (you) and `D` (the house) lets the program model a house with a finite bank.

## Try it
- Change the starting funds in lines 1610-1620.
- Change the minimum and maximum bets in line 1740 and in the instructions in line 1530.
- Add a bet type, such as the first six numbers, by extending the `ON ... GOTO` list and adding a routine.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run ROULETTE.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
