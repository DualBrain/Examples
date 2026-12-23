# Tower

The Towers of Hanoi puzzle for 1 to 7 disks. You move disks one at a time between three needles, never putting a larger disk on a smaller one, and the program draws the three towers with asterisks after each move and reports your move count.

**Level:** 201

## What it shows
- A two-dimensional array `DIM T(7,3)` where each column is a needle and each row a position, holding disk codes 3, 5, 7 through 15.
- A drawing subroutine at line 1230 using `TAB(Z-INT(T(K,J)/2))` and a loop that prints each disk as a run of asterisks.
- Rule checks that reject a disk that is below another or a larger-on-smaller placement.
- A product test `IF (D-3)*(D-5)*(D-7)*...=0` to see if the entry is a valid disk code.

## What you might learn
- The minimum number of moves for N disks is `2^N-1`, which is tested on line 1120 to award CONGRATULATIONS.
- Towers of Hanoi has a recursive solution: move N-1 disks aside, move the largest, then bring the N-1 back.
- Error counters (`E`) give the player limited tries before the program quits, a way to handle bad input.
- Representing disk sizes as odd numbers makes the drawing width the same as the disk's value.

## Try it
- Change the disk limit by raising the `7` in the `DIM` and the loops (lines 110-170, 240, 420) to try 8 disks.
- Change the 128 move limit on line 1090.
- Print the minimum number of moves at the start using `2^S-1`.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run TOWERS.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
