# Chomp

A game of chomping a cookie for one or more human players. The cookie is a grid of up to 9 by 9 squares with a poisoned square in the upper left corner. Each turn a player names a square, and that square and everything below and to its right is eaten; whoever is forced to take the poison loses.

**Level:** 201

## What it shows
- A two-dimensional array `DIM A(10,10)` holding 1 for a cookie square, 0 for an eaten square and -1 for the poison.
- A board-printing subroutine reached with `GOSUB 540`, plus normal reuse by `GOTO 610` each turn.
- Turn rotation with `P1=I1-INT(I1/P)*P`, a hand-written modulo that works for any number of players.
- `INPUT` validation lines 850-890 that reject squares outside the board or already eaten.

## What you might learn
- Chomping fills in a rectangle (`FOR I=R1 TO R`, `FOR J=C1 TO C`), so the board always stays a staircase shape.
- The game is from Scientific American; the first player has a winning strategy on any rectangle bigger than one square, but finding it is hard, which is why it makes a good puzzle.
- A board stored as numbers makes both the display and the rules simple.
- A modulo (remainder) trick cycles through players without special cases.

## Try it
- Change the board limit (lines 440 and 490 and the `DIM` on line 40) to allow 10 by 10.
- Print a different mark than `*` for cookie squares on line 680.
- Try 1 by N and 2 by N boards and see if you can find a winning pattern for the second player.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run CHOMP.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
