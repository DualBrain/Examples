# Awari

A computer version of Awari, an African pit-and-stones game. You and the computer take turns sowing stones around a board of twelve pits and two home pits, capturing the stones opposite when your last stone lands in an empty pit on your side. The computer shows the board after every move and varies its opening from game to game.

**Level:** 301

## What it shows
- `DIM B(13),G(13),F(50)` holds the board, a saved copy of it, and a record of earlier openings.
- `GOSUB 600` is the sowing and capture routine, shared by your move (line 200) and the computer's trial moves (line 800).
- `PRINT CHR$(42+M)` turns the computer's pit number 7 to 12 into the digits 1 to 6.
- `INPUT M` with the checks in lines 110 to 130 rejects moves outside 1 to 6 and empty pits (`ILLEGAL MOVE`).
- `F(N)=F(N)*6+K` packs the first eight moves of a game into one number in base 6.

## What you might learn
- How a board is stored: one array, pits 0 to 5 for you, 6 your home, 7 to 12 the computer's pits, 13 its home, so the pit opposite pit `M` is simply `12-M`.
- Wrap-around sowing with `M=M+1: IF M>13 THEN M=M-14` treats the board as a circle.
- A shallow look-ahead: for each possible move the computer plays it on a copy of the board, finds your best capture reply, scores `B(13)-B(6)-Q`, and keeps the highest score.
- A simple form of learning: openings recorded from earlier games it did not win are penalized with `Q=Q-2`, so it avoids repeating them.
- Saving and restoring state (`G(I)=B(I)` and back) is how a program tries a move and takes it back.

## Try it
- Change the starting 3 stones per pit in line 25 and see how the game changes.
- Make the computer greedier by removing the `-Q` term in line 850, so it ignores your best reply.
- Change the penalty 2 in line 860, or the number of remembered opening moves (the 9 in line 210 and the 8 in line 850).

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run AWARI.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
