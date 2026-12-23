# Splat

A parachute jump simulation. You set (or let the computer choose) your terminal velocity and the planet's gravity, then say how many seconds to free fall before opening the chute. Wait too long and you go splat; open it low and the program ranks your jump against earlier jumps in the same session.

**Level:** 201

## What it shows
- `ON INT(1+(10*RND(1))) GOTO 151,152,...` jumps to one of ten worlds, each with its own gravity.
- `DIM A(42)` stores the heights of earlier successful jumps to rank the latest one.
- `FOR I=0 TO T STEP (T/8)` prints about eight steps of the fall under the header `PRINT "TIME (SEC)","DIST TO FALL (FT)"`.
- `V1=V1*(5280/3600)` converts miles per hour to feet per second, and `RND(1)` adds an error of up to 5 percent.
- `INPUT A1$` with `IF A1$="NO"` and a `YES OR NO` re-ask checks answers.

## What you might learn
- Free fall physics: the height drops by half the acceleration times time squared, `D=D1-((A/2)*I^2)`, until terminal velocity is reached at time V/A.
- After that the fall is steady: `D=D1-((V^2/(2*A))+(V*(I-(V/A))))` adds the distance covered while speeding up to the constant-speed distance.
- Why the display says +/-5%: random error is added so the player cannot calculate the answer exactly.
- Ranking against a history: counting how many earlier jumps were higher or lower picks a message, from 'WOW' to 'YOU PULLED THE RIP CORD MUCH TOO SOON'.

## Try it
- Choose your own gravity of 896 (the Sun) or 5.15 (the Moon) and see how the time you can wait changes.
- Change the 8 in line 300 to 4 or 16 to show fewer or more steps.
- Change the 5 percent error (the `/20` in lines 125, 131 and 145) to make the numbers more or less reliable.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SPLAT.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
