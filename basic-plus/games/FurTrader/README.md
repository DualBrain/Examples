# Fur Trader

You lead a French fur trading expedition in 1776 with 190 pelts (mink, beaver, ermine and fox) and $600. You choose which of three forts to sell at, facing different prices, supply costs and dangers, then decide whether to trade again the next year.

**Level:** 201

## What it shows
- `DIM F(4)` with `READ B$` from `DATA "MINK","BEAVER","ERMINE","FOX"` and `RESTORE` to ask how many pelts of each kind you have.
- `GOSUB 1430` zeroes the pelt array, and other subroutines print repeated messages.
- `LET E1=INT((.15*RND(1)+.95)*10^2+.5)/10^2` produces a random price rounded to two decimals.
- `LET P=INT(10*RND(1))+1` followed by `IF P<=2`, `IF P<=6` and so on turns a die roll into events with set probabilities.
- `INPUT B$` with `IF B$="YES"` handles the yes or no questions.

## What you might learn
- Risk against reward: Fort Hochelaga is safe but pays least; Fort New York pays most but has a 20% chance of an ambush that ends the game, 20% of losing all your furs and 20% of half price for mink and beaver.
- Probability thresholds: a roll of 1 to 10 with cutoffs at 2, 6, 8 and 10 gives chances of 20%, 40%, 20% and 20%.
- Simulating prices with a base value plus a random range, then rounding to cents with `INT(x*100+.5)/100`.
- State carried between years: your money in `I` is kept and the pelts are asked for again each year.

## Try it
- Change the chance of the Iroquois attack at Fort New York by changing the 2 in line 1271.
- Change the trip costs at the forts (lines 1160, 1198, 1250) and see which fort becomes the best choice.
- Add a year counter and end the game after ten years with a final score.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run FURTRADR.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
