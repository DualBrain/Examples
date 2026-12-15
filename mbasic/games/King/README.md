# King

You are premier of Setats Detinu, a small island, for an eight-year term. Each year you decide how many square miles to sell to foreign industry, how many rallods to give to the people, how much land to plant and how much to spend on pollution control. You can be thrown out of office by famine, by hoarding money while people starve, or by letting foreign workers outnumber your own citizens.

**Level:** 301

## What it shows
- `INPUT Z$` with `LEFT$(Z$,1)="N"` and `Z$="AGAIN"` skips the instructions or restarts from a remembered year.
- Many `INPUT` statements with rule checks (`IF H<=D-1000`, `IF J<=B*2`, `IF U1<A`) that reject choices you cannot afford.
- `RND(1)` throughout for land price, deaths from pollution, workers arriving, harvest and tourist income.
- `IF G1<=2 THEN 1460` chains pick one of five random causes for a drop in tourism.
- `STOP` and `PRINT` blocks give the different endings (revolt, impeachment, success).

## What you might learn
- A simulation with many linked variables: population, money, land, pollution and foreign workers all feed into each other, so a good choice in one place can hurt another.
- Trade-offs: selling land brings cash but cuts farm land, harvests and tourism, and pollution control is a cost with a benefit that is not obvious.
- The end-of-year checks in lines 1500 to 1520 are a good example of reading a long list of rules in order.
- How a long program can let you resume: the AGAIN answer asks for the old numbers and restarts from them.

## Try it
- Change the length of the term by changing `N5=8` in line 6.
- Change the starting treasury in line 50 and see how it changes the first years.
- Change the land price formula in line 100 (`W=INT(10*RND(1)+95)`) to make selling to industry more or less attractive.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run KING.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
