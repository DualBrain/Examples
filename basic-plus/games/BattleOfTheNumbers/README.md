# Battle of the Numbers

A game of taking objects from a pile. You choose the size of the pile, the smallest and largest number of objects allowed per turn, whether taking the last object wins or loses, and who goes first. The computer then plays by a fixed arithmetic rule against you.

**Level:** 201

## What it shows
- Several prompted `INPUT` statements (`INPUT "ENTER PILE SIZE";N`, `INPUT "ENTER MIN AND MAX ";A,B`) set up the rules, with `INT` checks (`IF N<>INT(N)`) for whole numbers.
- Two subroutines, `GOSUB 600` (computer's turn) and `GOSUB 810` (your turn), alternate in a loop (lines 550 to 590).
- `P=Q-C*INT(Q/C)` computes a remainder using only `INT`.
- A flag `W` marks the end of a game, and an illegal move is rejected and asked again (`ILLEGAL MOVE, REENTER IT`).

## What you might learn
- The classic strategy for this family of take-away games: leave a pile that is a multiple of `A+B` (the minimum plus the maximum) after your move. The computer's move is the remainder of the pile modulo `A+B`, forced into the range `A` to `B`.
- How the rule shifts for the 'avoid the last object' variant: the program subtracts 1 from the pile first (`Q=Q-1`).
- Why you can still win: the computer's rule only helps it when the pile it faces is a winning position, so try different start sizes and see who can force the win.
- Input validation as design: whole numbers only, minimum at least 1, minimum not above maximum.

## Try it
- Play with min 1 and max 3 on a pile of 21 and work out who wins from each starting player.
- Add a limit on the pile size, for example send the player back to the prompt if `N>100` by adding a test after line 350.
- Make the computer fallible: add a line 725 such as `IF RND(1)<.2 THEN P=A` so that it sometimes blunders.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BATNUM.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
