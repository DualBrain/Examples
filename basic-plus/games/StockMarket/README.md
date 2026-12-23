# Stock Market

A stock market simulation with five fictional companies (IBM, RCA, LBJ, ABC and CBS). You start with 10,000 dollars and each day type a number of shares to buy (positive) or sell (negative) for each stock. A 1 percent brokerage fee is charged, prices then change at random, and your total assets are reported.

**Level:** 301

## What it shows
- Parallel arrays `DIM S(5),P(5),Z(5),C(5)` for prices, holdings, today's transactions and price changes.
- A price-update subroutine called with `GOSUB 830` that applies a market trend, random noise and occasional big jumps.
- Rounding to cents with `INT(100*X+.5)/100` throughout.
- Validation of transactions: selling more than you hold (`YOU HAVE OVERSOLD A STOCK`) and spending more than your cash.

## What you might learn
- A market trend: a slope `A` shared by every stock that lasts a random number of days `T8` before a new slope and direction are picked.
- Randomness at several levels: daily noise, a random stock rising by 10 points, another falling by 10, each after a random number of days.
- Brokerage fees penalize heavy trading, so doing nothing is sometimes the best move.
- Total assets are cash plus the sum of shares times price; keeping track of both is how you judge your play.

## Try it
- Change the starting cash on line 335 from 10000 to another value.
- Change the 1 percent fee on line 640 (`.01`) to 2 or 5 percent.
- Add a sixth stock by raising the `DIM`, the loops that run to 5, and the tables.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run STOCK.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
