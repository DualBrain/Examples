# Love

Prints a large picture of the word LOVE in the style of artist Robert Indiana, built out of a message you type, up to 60 characters. The message repeats to fill the whole picture.

**Level:** 201

## What it shows
- `INPUT "YOUR MESSAGE, PLEASE";A$: L=LEN(A$)` reads the message and measures it.
- `DIM T$(120)` and `MID$(A$,I,1)` copy the message one character at a time into an array, repeating it to fill the cells.
- `READ A` and `DATA` lines hold the picture as alternating counts of characters and spaces.
- `PRINT T$(I);` inside a `FOR` loop prints a run of letters, and `PRINT " ";` prints a run of spaces.

## What you might learn
- Run-length encoding: each row is stored as lengths of text and blank runs rather than as characters, and each row adds up to 60 columns.
- A toggle variable `P` alternates between 'print text' and 'print blanks' for each number read.
- Why the text is repeated into an array first: the picture can then pick any stretch of it without worrying about the message length.
- A counter as a stopper: `C=37` ends the picture after 36 rows.

## Try it
- Type a different message, such as your name, and compare how the picture looks.
- Change the 10 blank lines at the start (line 70) and end (line 999).
- Change one number in the DATA lines (600 to 710), keeping each row's runs adding up to 60, and see which part of the picture shifts.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run LOVE.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
