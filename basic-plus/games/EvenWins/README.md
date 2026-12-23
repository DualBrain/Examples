# Even Wins

A two-person game with 27 marbles. You and the computer take turns removing one to four marbles, and whoever ends with an even number of marbles in total wins. The computer plays by a fixed strategy that depends on how many marbles are left and whether your total so far is odd or even.

**Level:** 201

## What it shows
- `INPUT C` chooses who goes first, and `INPUT Y` reads each of your moves with range checks (`IF Y<1`, `IF Y>4`, `IF Y<=T`).
- Running totals `M1` and `Y1` for the computer and you, and `T` for the marbles left.
- `R=T-6*INT(T/6)` computes the remainder of the pile divided by 6, which drives the computer's choice of move.
- `IF INT(Y1/2)=Y1/2` tests for an even number, the key trick of the whole game.

## What you might learn
- Parity: a number is even when half of it has no remainder, and this whole game is about controlling the parity of the final totals.
- Strategy by remainders: since each turn takes one to four marbles, the computer's reply depends on the pile size modulo 6 and on whether your total is odd or even.
- How to encode a strategy as a table of IF tests with separate branches for the odd and even cases.
- Why going first matters: try both choices at the first prompt and see whether you can ever win.

## Try it
- Change the 27 in lines 250 and 1060 to another starting pile and see whether the computer still plays well.
- Print the running totals after every move, not just on request, by adding a `PRINT` after line 440.
- Add a score that keeps count of games won across several rounds (the program already asks to play again at line 960).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run EVENWIN1.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
