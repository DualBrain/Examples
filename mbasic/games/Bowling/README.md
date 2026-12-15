# Bowling

A game of ten-pin bowling for one to four players. You type ROLL to send each ball, the program draws the ten pins (O for down, + for standing), calls out gutter balls, strikes and spares, and prints a table of the balls rolled at the end.

**Level:** 201

## What it shows
- `DIM C(15),A(100,6)` gives a pin array and a two-dimensional table for the scores.
- `X=INT(RND(1)*100)` with a `FOR J=1 TO 10` search for the first `X<15*J` chooses which pin position is hit, twenty times per ball.
- `PRINT TAB(I+1);` and nested `FOR I`/`FOR J` loops draw the triangle of pins in rows of 4, 3, 2 and 1.
- `INPUT Z$` and `LEFT$(A$,1)="Y"` handle the instructions prompt and the play-again question.
- A player loop `FOR P=1 TO R` inside a frame counter `F` drives ten frames for every player.

## What you might learn
- A cheap chance model: twenty random hits are mapped onto 15 positions (a position hit twice counts once), and only the first 10 positions are real pins, so most balls knock down several pins.
- How to display a board from an array of 0s and 1s.
- Marking special results: a code in `Q` (3 strike, 2 spare, 1 error) is stored with the two ball counts.
- The score table is the raw pin counts per ball; the program does not add the strike and spare bonus pins, which makes a good addition.

## Try it
- Change the 20 in line 2880 to a smaller number to make strikes rarer, or a larger one to make them more common.
- Print a total after each player's game by adding the two ball counts in the table.
- Add the bonus rule for a strike or spare: add the next ball or balls to the frame score when printing the table.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run BOWLING.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
