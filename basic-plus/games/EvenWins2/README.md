# Even Wins 2

A game of taking chips from a pile: you and the computer alternate taking one to four chips, and whoever ends up with an even number of chips wins. The computer starts knowing only the rules and learns from its losses, so it gets harder to beat after a number of games.

**Level:** 201

## What it shows
- `DIM R(1,5)` and `R(1,I)=4 : R(0,I)=4` create a small table of numbers that serves as the computer's memory.
- `P=INT((13*RND(1)+9)/2)*2+1` picks a random odd starting pile from 9 to 21.
- `E=(A/2-INT(A/2))*2` and `L=INT((P/6-INT(P/6))*6+.5)` compute a parity and a remainder to use as table indexes.
- Lowering a table entry with `R(E,L)=R(E,L)-1` after a loss is the learning step.

## What you might learn
- The computer's strategy is a lookup table: for each situation (parity of the chips you have taken, and the pile size modulo 6) it stores the most chips it will take.
- After a loss it reduces the entry it used, so that move is less likely to be repeated; this is trial-and-error learning in a few lines.
- The game has a winning strategy based on parity, and the table slowly moves toward it as games are played.
- Variables E1 and L1 remember the previous situation so an earlier decision can also be corrected.

## Try it
- Change the starting pile in line 90 to allow larger piles.
- Change the maximum take of 4 (lines 260 and 460) and the table size to match.
- Play twenty games, then add a loop that prints the table `R` to see what the computer has learned.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run EVENWIN2.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
