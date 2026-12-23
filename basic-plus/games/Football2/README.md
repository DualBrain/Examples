# Football 2

A two-person football game in which each team has a scrambled chart of 20 numbered plays. Both players choose an offensive and a defensive play number each down, and similar choices gain few yards. It supports punts, field goals, touchdowns, safeties and a score limit that ends the game.

**Level:** 301

## What it shows
- Several arrays declared with `DIM` (`A`, `B`, `C`, `H`, `T`, `W`, `X`, `Y`, `Z`, `P$`) that hold the play charts, scores and the direction of each team (lines 120-130).
- `DATA` and `READ` for two scrambled play orders and for 20 play names (lines 300-370, 1770-1798).
- `RND` formulas for yardage, kick distances and chance events such as a loss of possession (lines 780, 1000, 1070, 1190, 1650).
- `GOSUB` routines to print the score and the field with `TAB` and `FOR`/`NEXT` loops (lines 1810, 1850, 1900).
- `INPUT` of two play numbers with special values 77 (kick) and 99 (score), validated before use (lines 940-995).

## What you might learn
- Yardage comes from the difference between the offense's chart position and the defense's (`ABS(A(P1)-B(P2))/19`) times a random factor, so matching plays hurts the offense (line 1000).
- Each team has its own direction of play stored as signs in `W(T)` and `Y(T)`, so the same code serves both teams.
- Football is modeled as a sequence of states (down, distance, field position) that change by rules, a good example of a game as a state machine.
- Mapping each play to a position in a scrambled list gives each player hidden information in a two-player game.

## Try it
- Change the DATA in lines 1770 and 1780 to reshuffle the charts so that players can try to guess each other's.
- Change the kickoff or punt distances in lines 780 and 1195 to see how field position changes.
- Change the extra-point odds in line 1340 (`G>.1`) or the field goal odds in line 1690.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run FOOTBAL2.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
