# Salvo

Battleship played with salvos. You place your ships (a battleship, a cruiser and two destroyers) on a 10 by 10 grid by typing their coordinates while the computer hides its own fleet at random; each side fires several shots per turn, and the number of shots depends on the ships still afloat.

**Level:** 301

## What it shows
- `DEF FNA(K)` and `DEF FNB(K)` compute the position and length of each ship from its class number.
- `DIM A(10,10),B(10,10),K(10,10)` hold the computer's fleet, your fleet and a scoring grid for the computer's targeting.
- `X=INT(RND(1)*10+1)` and `V=INT(3*RND(1)-1)` place the computer's ships with a random start and direction, rejecting overlaps with a distance test.
- `READ X1,Y1` from `DATA 1,1,-1,1,1,-3,...` steps through a pattern of squares around a target as the computer searches.

## What you might learn
- The grid stores a ship type (3, 2, 1 or .5) in each square, and a hit marks it with 10 plus the turn number, so the board remembers both the ship and when it was hit.
- The number of shots per turn comes from scanning the board for which ship types remain, letting the state of the game set its rules.
- The computer's play uses a scoring grid (the `K` array) once it has hit something, favoring squares adjacent to earlier hits.
- The spacing rule when hiding ships (the `3.59` distance test) shows how a simple rule can keep random placements fair.

## Try it
- Type `WHERE ARE YOUR SHIPS?` at the 'DO YOU WANT TO START' prompt to list the computer's positions (line 1730) and see how it places them.
- Change the `DATA` offsets on line 3240 to alter the computer's search pattern.
- Change the `3.59` spacing test in line 1430 to make the computer's ships crowd together or spread out.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SALVO.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
