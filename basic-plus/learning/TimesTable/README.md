# Times Table

A multiplication table, written the way almost any line-numbered BASIC would accept it: line numbers, PRINT, INPUT, FOR and IF only.

**Level:** 101

## What it shows

- Every line has a number, and the program runs in number order.
- `INPUT` reads a number, `FOR I = 1 TO 12 ... NEXT I` repeats the lines between them.
- A `;` in a `PRINT` joins the parts with no extra space.
- `IF ... THEN GOTO` jumps back to ask again; `END` stops the program.

## Try it

- Print the table from 0 to 20.
- Print every table from 1 to 12 in one go with a second `FOR` loop around the first.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run TABLE.BAS
```
