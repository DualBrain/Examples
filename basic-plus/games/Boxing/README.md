# Boxing

A three-round Olympic boxing match. You name both boxers and choose your man's best punch and his vulnerability; each round you pick a punch (full swing, hook, uppercut or jab) while the computer's boxer throws at random, and the points decide each round and the match.

**Level:** 201

## What it shows
- `INPUT J$` and `INPUT L$` take the boxers' names, which are worked into the commentary with statements like `PRINT L$;" JABS AT ";J$`.
- `B1=INT(4*RND(1)+1)` and `D1=INT(4*RND(1)+1)` pick the computer boxer's best punch and weak spot, redrawn if they match.
- `FOR R=1 TO 3` with an inner `FOR R1=1 TO 7` run three rounds of seven exchanges, with `INPUT P` for each of your punches.
- Chains of `IF P=1 THEN 340` and `IF J7=1 THEN 720` choose a punch routine, and rolls such as `INT(30*RND(1)+1)` decide hits and blocks.

## What you might learn
- Each exchange is a weighted dice roll: a punch aimed at the opponent's weak spot always lands, while other punches land only part of the time.
- Scores X and Y add up through a round and the higher total wins it; the first boxer to win two rounds wins the match.
- A large score before a big hit (over 35) produces a knockout, showing how a threshold can end a game early.
- The whole program is a branching story controlled by GOTOs, a good example of flow control before structured programming.

## Try it
- Change the `FOR R=1 TO 3` rounds and the win counts of 2 to make a longer match.
- Change point values such as `X=X+15` in line 425 to make full swings more or less valuable.
- Edit the commentary strings to give each punch your own description.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BOXING.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
