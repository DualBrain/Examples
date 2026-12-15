# Line Numbers

The same kind of loop written the old way, with a number on every line as in GW-BASIC and the first BASICs. QBasic still reads it.

**Level:** 101

## What it shows

- Every line starts with a number, and the program runs in number order; the numbers are also what `GOTO` and `GOSUB` aim at.
- `FOR I = 1 TO 10 ... NEXT I` repeats the lines between them.
- `PRINT I; I * I` prints a number and its square, separated by the space `PRINT` leaves before a positive number.

## Try it

- Count to 20, or use `STEP 2` to skip.
- Add a line `35 IF I = 5 THEN GOTO 50` and see what it does.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run LINENUMS.BAS
```
