# Quadratic Roots

Solves a list of quadratic equations in Dartmouth's first BASIC, from May 1964, and says when there is no real root.

**Level:** 101

## What it shows
- `READ` and `DATA` feeding one equation after another until the data runs out (lines 130 and 220).
- `DEF FND` naming a one line function (lines 120 and 140).
- Commas lining the output up in five columns of 15 (lines 110 and 180).

## What you might learn
- The 1st edition has no `INPUT`: the numbers are part of the program.
- `LET` is required, and after `THEN` comes only a line number.
- Whole numbers print with a trailing point, as in `2.`.

## Try it
- Add more equations to the `DATA` line.
- Print the discriminant as a sixth column.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run QUAD.BAS --dialect BASIC1
```
