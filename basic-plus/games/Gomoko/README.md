# Gomoko

A five-in-a-row game on an N by N board, N from 7 to 19. You play 1's by typing row and column, the computer plays 2's, and the board is printed after each computer move. The program does not announce a winner, so you check the board yourself; type -1,-1 to quit.

**Level:** 201

## What it shows
- A two-dimensional board `DIM A(19,19)` with 0 for empty, 1 for you and 2 for the computer.
- A bounds-checking subroutine at line 910 that sets `L` to 1 or 0, called with `GOSUB 910`.
- Computer play by `RND`: it looks at the squares next to your move and, if one holds your marker, tries the square on the opposite side; otherwise it picks random squares until it finds an empty one.
- A board-printing subroutine at line 810 with nested `FOR` loops.

## What you might learn
- A game board is just a two-dimensional array; each rule becomes a test of array cells.
- A simple heuristic (play next to the opponent) can make a computer opponent seem purposeful with little code, but it can also be beaten easily.
- A subroutine for checking the edges keeps the same test out of every part of the program.
- The program does not check for a winning row; adding that is an algorithm exercise, scanning four directions from each stone.

## Try it
- Print a coordinate header above the board in the subroutine at line 810 so it is easier to read.
- Print `.` instead of `0` when a square is empty by using an `IF` in line 810.
- Try to write a check for five in a row horizontally after line 440.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run GOMOKO.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
