# Mugwump

Four mugwumps are hidden on a 10 by 10 grid and you have ten tries to find them. Each guess is a pair of coordinates, and the program tells you how far that guess is from every mugwump still hidden.

**Level:** 201

## What it shows
- `DIM P(4,2)` stores the x and y positions of the four mugwumps, filled by `GOSUB 1000` with `INT(10*RND(1))`.
- `INPUT M,N` reads a coordinate pair, and `FOR I=1 TO 4` checks it against each mugwump.
- `D=SQR((P(I,1)-M)^2+(P(I,2)-N)^2)` computes the straight-line distance, and `(INT(D*10))/10` trims it to one decimal.
- Setting `P(I,1)=-1` marks a mugwump as found, and a second loop checks whether all are found.

## What you might learn
- Distance by the Pythagorean theorem is the clue; from several distances you can locate each mugwump by triangulation.
- Good play means guessing from different positions so that the circles of possible positions intersect at one point.
- A flag value (-1) records state inside an existing array instead of using a separate one.
- Putting setup into a subroutine lets the same code prepare each new game.

## Try it
- Change the grid size by editing `10*RND(1)` in line 1020 (and the instructions).
- Change the number of tries in `IF T<10` (line 470).
- Change the number of mugwumps by changing `DIM P(4,2)` and every loop that counts to 4.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run MUGWUMP.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
