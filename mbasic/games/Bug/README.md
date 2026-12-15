# Bug

You and the computer take turns rolling a die to build an insect piece by piece: body, neck, head, two feelers, a tail and six legs. A part can only be added when the part it hangs from exists, and the first to finish a bug wins. After any change you can ask to see both bugs drawn in text.

**Level:** 201

## What it shows
- `ON Z GOTO 350,430,540,650,760,870` to branch on the die roll.
- Counters and 0/1 flags per body part (`B`, `N`, `H`, `A`, `T`, `L` for you; `P`, `Q`, `R`, `S`, `U`, `V` for the computer).
- A shared drawing subroutine for the head, `GOSUB 2470`, used for both bugs.
- `TAB` and nested `FOR` loops to print feelers and legs the right number of times, and a `FOR DELAY=1 TO 2000` pause between turns.

## What you might learn
- Dependencies between parts: the neck needs the body, the head needs the neck, feelers need the head, and tail and legs need the body.
- The same rules are written out twice, once for each side, which shows why subroutines and arrays are worth learning.
- A finished-bug test only checks the last parts (`A=2 AND T=1 AND L=6`) because the earlier ones are implied by the rules.
- The game is pure chance, much like a race: a die roll decides everything and the order of rolls is what matters.

## Try it
- Change the die in lines 310 and 970 to roll two dice added together and see which parts become hard to get.
- Change the legs needed from 6 to 4 (lines 880, 1530 and the finish tests at 1630 and 1670).
- Change the characters used in the drawing, such as the `B` of the body at lines 1930-1990.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run BUG.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
