# Horse Race

A betting game for up to ten players. A table shows eight horses with their odds, each player names a horse and a wager, and the race is then printed down the page as the horses advance in random bursts. Winners are paid the odds times their bet.

**Level:** 301

## What it shows
- Arrays `S(8)`, `V$`, `D`, `M` and `Y` for each horse's position and name, with `W$`, `Q` and `P` for the bettors' names, horses and wagers.
- `INT(10*RND(1)+1)` to give each horse a random strength, and the sum `R` of these to compute odds as `R/D(N)`.
- A bubble sort (the `FOR L=1 TO 8` and `FOR I=1 TO 8-L` loops at lines 1030-1100) to order the horses by progress so they print in line order.
- `PRINT V$(N),,N,R/D(N);":1"` for the odds table, and `INPUT Q(J),P(J)` with a limit check on bets.

## What you might learn
- Odds are derived from the same random numbers that drive the race, so the favorite is the strongest horse, not just a random label.
- Each turn a random roll of 1 to 100 is compared to thresholds shifted by the horse's strength `S` to choose a move of 1 to 7 steps.
- A bubble sort repeatedly swaps neighbors that are out of order, and sorting an index array `M` avoids moving the data itself.
- Printing a race down a page is a time-ordered plot: the row printed is a time step.

## Try it
- Add more names on lines 490-560 and change the number of horses (the 8s) to match.
- Change the finish distance 28 on lines 1210 and 1250.
- Pay out less than the odds, for example multiply the payout on line 1360 by .9.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HORSRACE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
