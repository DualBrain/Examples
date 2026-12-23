# Hi-Lo

A number guessing game. The computer picks a secret jackpot between 1 and 100 dollars, you have six guesses with too high or too low hints, and a win adds the jackpot to your winnings and lets you play again.

**Level:** 101

## What it shows
- `Y=INT(100*RND(1)+1)` picks the secret number from 1 to 100.
- `INPUT A` and a guess counter `B` limited by `IF B<6 THEN 200`.
- `IF A=Y` and `IF A>Y` give the three possible results of each guess.
- `INPUT A$` with `IF A$="YES"` asks to play again, and `R=R+Y` keeps a running total of winnings.

## What you might learn
- Binary search: guessing the middle of what is left halves the range each time. Six guesses can cover at most 63 numbers, so even a perfect player sometimes loses on a range of 1 to 100.
- How feedback drives decisions in a loop.
- State across rounds: the winnings in `R` survive a win and reset to zero on a loss (line 295).

## Try it
- Change the 6 in line 280 to 7, which is enough for the halving strategy to find any number from 1 to 100.
- Change `100` in line 180 to `1000` and give the player more tries to match.
- Add a message that says WARM when the guess is within 5 of the secret number.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HILO.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
