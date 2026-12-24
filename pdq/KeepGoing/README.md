# Keep Going

Asks DOS two questions and then makes mistakes on purpose, to show how a P.D.Q. program carries on and reads ERR.

**Level:** 101

## What it shows
- `CALL Interrupt` asking DOS for its version and the date.
- A failed `OPEN` that sets `ERR` and goes on to the next statement, with no `ON ERROR`.
- `ERROR` setting a number of your own, `ASC` of an empty string giving -1, and `PRINT #255` writing to standard error.

## What you might learn
- In P.D.Q. you test `ERR` after the statement that might fail.
- A DOS statement that succeeds clears `ERR`.

## Try it
- Test `ERR` after the first `OPEN` and create the file when it is missing.
- Ask DOS for something else, such as the current drive (`AH = &H19`).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run KEEPGO.BAS --dialect PDQ
```

To make a DOS program of it:

```
basic --build KEEPGO.BAS --target msdos
```
