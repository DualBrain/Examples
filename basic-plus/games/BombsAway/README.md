# Bombs Away

A World War II bomber mission game: pick a side (Italy, the Allies, Japan or Germany), a target or aircraft and how many missions you have flown, and the computer decides whether you hit the target and survive the flak.

**Level:** 201

## What it shows
- Menu-style input with `INPUT` followed by a range test and `ON A GOTO 30, 110, 200, 220` to jump to the section for the chosen side.
- Chance in two places: `IF D<160*RND(1)` decides if you hit, and `IF S+T>100*RND(1)` decides if the flak shoots you down.
- Messages built from numbers inside text, as in `PRINT "MISSED TARGET BY"INT(2+30*RND(1))"MILES!"`.
- Repeated validation with the pattern `IF G>0 AND G<5 THEN 125` and `PRINT "TRY AGAIN..." : GOTO 110`.
- A play-again loop: `INPUT "ANOTHER MISSION (Y OR N)";U$` and `IF U$="Y" THEN 8`.

## What you might learn
- How a branching story is a tree of `ON ... GOTO` choices that all end at the shared mission code at line 280.
- How your answers feed a probability: more missions flown (`D`) means a better hit chance, because a random number up to 160 must exceed `D` for you to miss.
- How an enemy's gunner hit rate `S` and a flat 35 points for missiles `T` add together into one danger score.
- How to handle silly input: more than 160 missions gets a joke and a new question, and a hit rate under 10 is called a lie and punished.

## Try it
- Change the 160 in lines 290 and 320 to make missions easier or harder to complete.
- Add a fifth choice to the side menu at line 10 (and extend `ON A GOTO` and the range test at line 20).
- Change `T=35` in line 360 to see how much deadlier missiles are than guns.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BOMBSAWY.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
