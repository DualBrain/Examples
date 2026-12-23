# Change

Asks for the cost of an item and the amount paid, then prints the change owed and how many ten dollar bills, five dollar bills, one dollar bills, half dollars, quarters, dimes, nickels and pennies make it up.

**Level:** 101

## What it shows
- Reading two numbers with `INPUT A` and `INPUT P` and subtracting them: `C=P-A`.
- Whole-number division with `INT`, as in `D=INT(C/10)` for the number of ten dollar bills.
- Printing a line only when it matters: `IF D=0 THEN 155` skips denominations that are not used.
- Looping the whole program with `GOTO 10`, and a check for short payment that prints the amount owed and asks again.

## What you might learn
- The greedy method for making change: take as many of the biggest denomination as fit, subtract, and repeat with the next smaller one.
- Why the remainder is recomputed from the original `M` each time (`C=M-(D*10)`) instead of repeatedly subtracting.
- Why money in a program is awkward: line 220 multiplies the cents by 100 and line 350 uses `INT(C+.5)` to round, because decimal fractions are not stored exactly.
- How a three-way test (exact, short, or change due) is handled with `IF C<>0` and `IF C>0`.

## Try it
- Add a twenty dollar bill by inserting a new denomination step before line 130.
- Remove the half dollar (lines 230 to 255) and fix the lines after it so the cents still add up.
- Print a total count of bills and coins at the end.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run CHANGE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
