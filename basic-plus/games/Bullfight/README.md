# Bullfight

A bullfight in text: you draw a bull of some quality, watch the picadores and toreadores do their work, make cape moves on each pass, then try for the kill, and the crowd awards you ears or boos you based on how you did.

**Level:** 201

## What it shows
- `DATA` and `READ` filling an array: `DIM L$(5)`, `READ L$(I)` and `DATA "SUPERB","GOOD","FAIR","POOR","AWFUL"` supply the quality words used for both the bull and its helpers.
- User-defined functions with `DEF FNA(K)=INT(RND(1)*2+1)` for coin flips, and `DEF FND(Q)` and `DEF FNC(Q)` for the final crowd score.
- A subroutine at 1610 (`GOSUB 1610`) called twice, once for the picadores and once for the toreadores, with the names passed in `A$` and `B$`.
- A reusable yes/no routine at 1930 that keeps asking until the answer is `YES` or `NO`, returning `Z1`.
- `ON FNA(0) GOTO 980,1010` to branch on a random coin flip (dead or only gored).

## What you might learn
- How several small numbers (helper quality `D(1)`, `D(2)`, pass count `D(3)`, bravery `D(4)`, kill `D(5)`) are combined into a single formula that produces the final award.
- How risk and reward are linked: the riskier cape moves (`M` of 3 for the veronica) raise the bravery score `L` and also raise the chance of being gored.
- How a game state is kept in a small array of flags instead of many named variables.
- How a randomized judge works: the award is `FND(Q)*RND(1)` compared against thresholds 2.4, 4.9 and 7.4.

## Try it
- Change `IF D(3)<3` in line 710 to allow the kill attempt on an earlier or later pass.
- Change the thresholds in lines 1460 to 1480 to make ears harder or easier to earn.
- Add a new line to the `DATA` at 470 and a matching sixth word, then adjust `DIM L$(5)` and the loop.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BULLFGHT.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
