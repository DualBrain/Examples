# Basketball

A text game of Dartmouth College basketball: you call the shots (long or short jump shot, lay up, set shot) and the defense, and the computer plays your chosen opponent through two halves with a score kept for each side.

**Level:** 301

## What it shows
- A score array `S(0)`, `S(1)` indexed by a flag `P`, so one subroutine (`S(1-P)=S(1-P)+2` in the foul-shooting routine at 4000) credits the right team.
- Chance everywhere: shot outcomes are compared with `RND(1)` against thresholds that depend on the defense, such as `IF RND(1)>.341*D/8 THEN 1090`.
- `ON Z GOTO 1040,1040` to dispatch on the shot you typed, and `GOSUB 600`, `GOSUB 6000`, `GOSUB 7000` for the "two minutes left" message and for scoring.
- A clock `T` that counts plays and triggers `IF T=50 THEN 8000` (halftime) and `IF T=92` (two minutes left), plus an overtime reset `T=93`.
- Input checking at line 445: `IF Z<>INT(Z)` and `IF Z<0 OR Z>4` reject an invalid shot.

## What you might learn
- How a simulation turns percentages into code: each shot is a chain of random tests, each with a lower probability, ending in good, off target, blocked, fouled or a charging foul.
- How one number, the defense `D` (6 press, 6.5 man-to-man, 7 zone, 7.5 none), nudges every probability through the factor `D/8` or `7/D`.
- How a program with many GOTO targets keeps its state: whose ball it is (`P`), the score and the clock are the only things that survive from play to play.
- Why two different branches handle your turn and the opponent's turn: the opponent's play is chosen at random with `Z1=10/4*RND(1)+1`.

## Try it
- Change the 100 in line 480 (`IF T<100`) to make the game end sooner or later.
- Change the `.341` in line 1060 to a larger value to make your jump shots go in more often.
- Change the free throw chances in lines 4010 and 4050 (`.49`, `.75`) and see how scores move.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run BASKETBL.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
