# Depth Charge

You captain a destroyer hunting a submarine hidden in a cube of water. You drop depth charges by giving three coordinates, and sonar tells you which direction and depth the shot missed by, until you find the sub or run out of charges.

**Level:** 101

## What it shows
- `INPUT "DIMENSION OF SEARCH AREA";G` lets the player choose the size of the cube.
- `A=INT(G*RND(1)) : B=INT(G*RND(1)) : C=INT(G*RND(1))` hides the submarine at a random three-dimensional point.
- `INPUT X,Y,Z` reads three numbers on one line, and `GOSUB 500` prints a sonar report using `IF ... THEN PRINT` tests.
- `N=INT(LOG(G)/LOG(2))+1` computes the number of shots from a logarithm.

## What you might learn
- The number of shots is the base-2 logarithm of the grid size plus one, which is how many guesses a binary search needs; a good player halves the search area on each shot.
- The sonar report compares each coordinate with the hidden one, giving direction hints on two axes and a depth hint, so every shot removes a large part of the space.
- Extending a one-dimensional guessing game to three dimensions shows how the same idea scales.

## Try it
- Try a search area of 10 and then 100 and note how many shots you are given.
- Change line 30 to give extra shots, for example by adding 2 to the result.
- Make the sonar vaguer by changing the messages in lines 510 to 580, or by leaving out the depth hint.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run DEPTHCHG.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
