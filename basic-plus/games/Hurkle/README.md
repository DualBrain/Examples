# Hurkle

A hidden creature, the hurkle, sits on a 10 by 10 grid; you have five tries to guess its position as a pair of numbers, and after each wrong guess the computer tells you which compass directions to look in.

**Level:** 101

## What it shows
- Two random coordinates from `A=INT(G*RND(1))` and `B=INT(G*RND(1))`, with the grid size in the variable `G` and the number of tries in `N`.
- `INPUT X,Y` reading a pair of numbers separated by a comma, and a `FOR K=1 TO N` loop that counts the tries.
- A subroutine, `GOSUB 610`, that compares the guess with the hidden point and prints combinations such as NORTH and WEST.
- `PRINT "GO ";` followed by `PRINT "SOUTH";` with semicolons, so the pieces join on one line.

## What you might learn
- Using clues to narrow a search in two dimensions: each reply tells you about the vertical and the horizontal separately.
- That a search can be done on each axis independently, which is why you can win in fewer guesses than the 100 squares suggest.
- How setting `N` and `G` once at the top (lines 110 and 120) makes both the rules and the printed text change together.
- How a reply is made of two independent tests, one on `Y` and one on `X`.

## Try it
- Change `G=10` in line 120 to 20 and `N=5` in line 110 to 8 to play on a bigger grid.
- Add a distance clue by printing `ABS(X-A)+ABS(Y-B)` after each guess.
- Keep a count of games won and print it each time a new round starts at line 450.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HURKLE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
