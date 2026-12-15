# 23 Matches

You and the computer take turns removing one, two or three matches from a pile of 23, and whoever is forced to take the last match loses. A coin flip decides who starts, and the computer plays a perfect strategy when it can.

**Level:** 101

## What it shows
- `INT(2*RND(5))` for the coin flip that decides who goes first (line 170).
- `INPUT K` with range checks that reject anything over 3 or under 1 and scold the player (lines 320-330, 430-460).
- `IF ... THEN` line jumps and `GOTO` to build the turn loop, with special cases for 4, 3 and 2 matches left (lines 351-385).
- `PRINT` with `;` and `,` separators to show the match count (lines 270, 300, 350).

## What you might learn
- The computer answers each of your takes with `4 - K` (line 370), so every pair of moves removes exactly 4 matches.
- Piles of the form 4n+1 (21, 17, 13, ..., 1) are losing for whoever has to move, which is why the computer opens by taking 2 when it wins the toss.
- Near the end the formula would overshoot, so lines 351-385 handle 4, 3 and 2 matches left by hand to leave exactly 1.
- Once you see the trick you can beat the computer when you go first: take 2, then keep leaving a pile of the form 4n+1.

## Try it
- Change the starting pile in line 165 (`N = 23`) to another number and work out who should win.
- Replace line 170 with `Q = 1` so the computer always wins the toss, and see whether you can still beat it.
- Rewrite the taunts in lines 210-220 and 480-550 in your own words.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run 23MATCH.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
