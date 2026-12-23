# Guess

The computer picks a secret number between 1 and a limit you choose, you keep guessing and it says too low or too high, then it tells you how your number of tries compares with the best possible.

**Level:** 101

## What it shows
- A random whole number in a range with `M=INT(L*RND(1)+1)`.
- Comparing the guess with `IF N=M`, `IF N>M` and a counter `G=G+1` that tracks the number of tries.
- A math function: `L1=INT(LOG(L)/LOG(2))+1` computes the best number of guesses.
- A small subroutine, `GOSUB 70`, that prints five blank lines with a `FOR H=1 TO 5` loop, and a guess of zero or less (`IF N>0`) that restarts the game.

## What you might learn
- Binary search: if you always guess the middle of what is left, every guess halves the possibilities, so you need about log base 2 of the limit tries.
- How to get a base 2 logarithm from the natural logarithm: `LOG(L)/LOG(2)`.
- How a program judges you against an ideal: it prints "VERY GOOD" if you beat `L1`, "GOOD" if you match it, and tells you the target if you were slower.
- Why a limit of 100 needs at most 7 guesses, and 1000 needs at most 10.

## Try it
- Play with a limit of 100 and always guess the midpoint of the remaining range, and see whether you hit the target in `L1` tries.
- Print the secret number when you give up by changing the restart at line 22.
- Change the messages at lines 32 and 40 to give a warmer or colder hint based on how far off the guess is.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run GUESS.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
