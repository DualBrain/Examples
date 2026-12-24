# Name Sort

Sorts five pioneers of computing into order and spells each name out as character codes, in Dartmouth BASIC's 4th edition of 1968.

**Level:** 101

## What it shows
- A list of strings, `N$(20)`, compared with `<=` and swapped (lines 180-210).
- `CHANGE N$(I) TO A`, which turns a string into a list of codes with its length in `A(0)` (line 260).
- `TAB` placing columns (lines 240 and 270).

## What you might learn
- The 4th edition has strings but no string functions; `CHANGE` is how a program looks inside one.
- A bubble sort needs only two loops and one spare variable.

## Try it
- Add your own name to the `DATA` and raise the count in line 800.
- Change the codes and use `CHANGE A TO N$(I)` to make a secret message.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run NAMESORT.BAS --dialect BASIC4
```
