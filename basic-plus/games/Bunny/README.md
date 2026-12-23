# Bunny

Prints a large picture of a bunny at the top of the screen, drawn with the letters B, U, N, N and Y repeated across its outline.

**Level:** 201

## What it shows
- `DATA` statements hold the whole picture as column numbers, and `READ X` and `READ Y` fetch them one value at a time.
- `PRINT TAB(X);` jumps to a starting column and a `FOR I=X TO Y` loop prints a run of letters.
- `CHR$(L+B(J))` with `L=64` builds letters from character codes, and `J=I-5*INT(I/5)` cycles through the five letters of BUNNY.
- Special values in the data: `-1` ends a line of the picture and `4096` ends the picture, tested with `IF X<0` and `IF X>128`.
- `GOSUB 260` prints blank lines before and after the picture.

## What you might learn
- Data-driven drawing: the picture is described by numbers, not by code, so changing the picture means changing only the data.
- Run-length ideas: each pair of numbers says 'from this column to that column print letters', which is much shorter than listing every character.
- Modular arithmetic: `I` modulo 5 picks the letter, so letters line up in columns no matter where a run starts.
- Sentinel values: a negative number and a very large number act as end-of-line and end-of-data markers.

## Try it
- Change the five letter codes in line 290 (`2,21,14,14,25`) to spell another five-letter word; A is 1, B is 2 and so on, so `8,5,12,12,15` gives HELLO.
- Change `L=64` in line 140 to another value to shift every letter along the alphabet.
- Edit one pair of numbers in a DATA line to move or lengthen a run and see which part of the picture changes.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BUNNY.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
