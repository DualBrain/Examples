# Nicomachus

You think of a number from 1 to 100 and give the remainders when it is divided by 3, 5 and 7; the computer works out your number and asks whether it is right.

**Level:** 101

## What it shows
- Three `INPUT` statements, one for each remainder (`A`, `B` and `C`).
- The central formula `D=70*A+21*B+15*C`, followed by a loop `IF D<=105 THEN 140` / `D=D-105` / `GOTO 110` that subtracts 105 until the answer is in range.
- A timing loop `FOR I=1 TO 1500: NEXT I` that makes the computer look as if it is thinking.
- A string answer test: `IF A$="YES"` and `IF A$="NO"`, with a message that echoes any other reply.

## What you might learn
- The Chinese remainder idea, over 1900 years old: remainders by 3, 5 and 7 fix a number uniquely among 105 possibilities, since 3 times 5 times 7 is 105.
- Why those multipliers work: 70 is a multiple of 5 and 7 that leaves remainder 1 when divided by 3, 21 does the same for 5, and 15 does the same for 7.
- How to reduce a large sum to a small range by repeated subtraction, which is what the modulo operation does.
- How a puzzle that looks like mind reading is plain arithmetic.

## Try it
- Replace the repeated subtraction at lines 110 to 130 with `D=D MOD 105` and compare the answers.
- Pick a number, work out its remainders by hand and check the answer.
- Change the delay count in line 90 to speed up or slow down the pause.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run NICOMA.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
