# Hockey

A simulated game of ice hockey between two teams that you name. You enter the players, the length of the game and then, for each possession, how many passes to make, what kind of shot to take and where to aim; the program narrates the play, the saves and the goals and prints a scoring summary.

**Level:** 301

## What it shows
- `DIM A$(7),B$(7),H(20),T(5),T1(5),T2(5),T3(5)` store the two rosters and each player's goals and assists.
- `ON C GOTO 270,280`, `ON P GOTO 510,540,570` and `ON S GOTO 400,420,440,460` branch on team in control, number of passes and shot type.
- `H(J)=INT(5*RND(X))+1` picks random players to handle the puck, with checks so the same player is not picked twice in a row.
- `PRINT TAB(5);"NAME";TAB(20);"GOALS";TAB(35);"ASSISTS"` formats the final summary, and `PRINT CHR$(7)` sounds the goal horn and siren.

## What you might learn
- A shot scores only if your chosen area matches a random area, and then a divisibility test (`INT(H(20)/Z)=H(20)/Z`) decides between a save and a goal, with Z set by the type of shot.
- The number of passes sets a bonus for Z (the `Z1` values 3, 2 and 1) and chooses the kind of play: breakaway, 3 on 2, or 4 on 2.
- Credits for goals and assists are kept in parallel arrays, a way of turning events into statistics.
- Most of the program is narration: the many `PRINT` branches show how a simulation can be made to read like a broadcast.

## Try it
- Change the number of minutes you enter at the start to make a longer or shorter game.
- Change the `Z` values (such as 4, 2, 3, 2 and 10, 25, 17) to make some shots easier or harder to score.
- Add your own line of commentary to one of the save messages in lines 1230 to 1520.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run HOCKEY.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
