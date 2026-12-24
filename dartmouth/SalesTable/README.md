# Sales Table

Reads what three salesmen sold of four products into a table and totals each row, in Dartmouth BASIC's 2nd edition of October 1964.

**Level:** 101

## What it shows
- `DIM S(3,4)`, a two dimensional table filled by nested loops (lines 110-160).
- `GOSUB` and `RETURN` to print the ruling twice (lines 180, 280 and 500).
- A semicolon packing numbers close together, next to the comma's wide columns (line 230).
- `STOP` ending the run before the subroutine (line 300).

## What you might learn
- After a loop, the 2nd edition leaves the control variable at the last value used: `I` is 3 and `J` is 4, not 4 and 5 (line 290).

## Try it
- Add a fifth product.
- Total each column as well as each row.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SALES.BAS --dialect BASIC2
```
