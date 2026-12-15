# Guess the Number

The computer thinks of a number from 1 to 100 and says too high or too low until you find it. Shows RANDOMIZE, RND, DO...LOOP and IF...ELSEIF.

**Level:** 101

## What it shows

- `RANDOMIZE TIMER` seeds the random numbers from the clock, so each game differs; `RND` gives a number from 0 up to (not including) 1, and `INT` drops the fraction.
- A `DO ... LOOP UNTIL` loop runs its body at least once and stops when the condition becomes true.
- A one-line `IF ... THEN ... ELSEIF ...` picks between "too low" and "too high".
- Names ending in `%` hold whole numbers.

## Try it

- Make the range 1 to 1000.
- Stop after 7 guesses and reveal the number.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run GUESS.BAS
```
