# Trap

A number-guessing game with a twist: you try to trap the computer's secret number between two numbers of your choosing, and it says whether the number is inside the trap, larger than both or smaller. You have six guesses to find a number from 1 to 100.

**Level:** 101

## What it shows
- `INT(N*RND(1))+1` to choose the secret number (line 180).
- `FOR Q=1 TO G` to count the guesses, with `INPUT A,B` to read two numbers (lines 190-220).
- `GOSUB 360` to swap the two numbers when they are given in the wrong order (lines 240-250, 360-390).
- `IF A <= X AND X <= B` to test whether the secret number lies inside the trap (line 260).

## What you might learn
- Giving a range instead of one number makes each guess return three possible answers (inside, larger, smaller), so a good strategy can narrow the range faster than halving it.
- A trap that covers about a third of what remains leaves roughly a third of the numbers whichever answer you get.
- The swap routine shows how to make a program forgiving about the order of input.
- The program reveals the number when you run out of guesses and then starts a new game.

## Try it
- Change `G` and `N` in lines 10 and 20 to give more or fewer guesses or a larger range.
- Print `Q` in the message at line 400 to say how many guesses you used.
- Add a score by counting wins and losses and printing them each round.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run TRAP.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
