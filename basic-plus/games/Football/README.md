# Football

A text version of Dartmouth football: you name an opponent, call plays (runs, passes, punt, quick kick or place kick) each down, and the computer runs the other team, keeping down, field position, penalties and the score.

**Level:** 301

## What it shows
- `DATA` and `READ` loading twenty text pieces into `L$`, which are printed over and over to build the play-by-play messages.
- User-defined functions: `DEF FNF(X)=1-2*P` flips the field direction for whichever team has the ball, and `DEF FNG(Z)` gives the yards gained since the first down.
- `ON Z GOTO 1110,1150,1260,1480,1570,1570,1680` to jump to the code for each of the seven plays.
- A score array `S(0)`, `S(1)` and a possession flag `P` that swaps with `LET P=1-P`.
- Computed branching with `ON 1+E-F*2+P*4 GOTO` to decide among safety, touchdown and touchback.

## What you might learn
- How field position is stored as one number `X` from 0 to 100, with the direction of play taken care of by the sign from `FNF`.
- How yardage can be shaped with a cube, as in `INT(24*(R-.5)^3+3)`: most runs gain a little, a few gain or lose a lot.
- How the computer plays the other side with a small rule set (line 1870 onward): it looks at the down, yards to go and field position to choose a play.
- How rare events (fumbles, interceptions, penalties) are separate random tests layered on top of the main result.

## Try it
- Change the `.05` fumble chance in line 1130 to see how often drives end badly.
- Change the 30 and 50 in lines 880 and 890 to lengthen or shorten the game.
- Change the 5 yard offsides penalty in lines 3140 and 3160 to 10.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run FOOTBAL1.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
