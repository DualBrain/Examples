# Guess the Word

A letter guessing game for Nintendo's Family BASIC: find the hidden word before four misses.

**Level:** 101

## What it shows
- `LOCATE x,y` counting columns and rows from 0 on the 28 by 24 screen (lines 10, 40 and 90-110).
- `IF` with a statement and no `THEN` (line 60).
- `RND(5)`, a whole number from 0 to 4, choosing a word from `DATA` (line 20).
- `INSTR`, `MID$` and `LEFT$` (lines 50-140).

## What you might learn
- The game keeps only the letters guessed; the pattern of dashes is worked out each time it is drawn.
- A line can be blanked by printing spaces over it (line 100).

## Try it
- Add words to line 200 and raise the 5 in line 20 to match.
- Show the letters already guessed.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run GUESS.BAS --dialect FAMILY
```
