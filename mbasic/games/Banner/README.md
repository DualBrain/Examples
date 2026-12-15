# Banner

Prints a message in giant block letters made of a character you choose, scaled to the width and height you ask for, and optionally centered on the page. Each letter is built from a seven-row bitmap stored in DATA statements.

**Level:** 301

## What it shows
- A font stored as `DATA` lines: a letter followed by seven numbers, found with `READ` in a loop and rewound with `RESTORE`.
- Number-to-bits conversion with `2^K` and subtraction in the loop at lines 210-280.
- String tools `LEN`, `MID$`, `LEFT$` and `ASC` to walk through your statement one letter at a time.
- `TAB` with a computed column (line 447) to center the banner, and repeated `PRINT` of the character for horizontal and vertical scaling.

## What you might learn
- Each number in a DATA line is one row of a letter written as bits: a 1 bit is a printed block, a 0 bit is blank space.
- A bitmap font is a compact way to store pictures; the same idea is used by real screen fonts.
- Scaling is done by repeating: print each block several times across and each row several times down.
- A table lookup by scanning and comparing (`IF P$=S$ THEN 200`) is the simplest way to find a letter in a font.

## Try it
- Add a new letter by writing another `DATA` line in the same format, for example a `"V"`-like shape of your own design.
- Type a small vertical size such as 1 and a large horizontal size and see how the letters stretch.
- Answer the CHARACTER prompt with `ALL` and compare it with a single character.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run BANNER.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
