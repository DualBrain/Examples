# Digits

A guessing game in which you write 30 digits (0, 1 or 2) at random on paper and type them in ten at a time. The computer tries to predict each next digit from what you typed before, and you see whether it beats the one-in-three chance of luck.

**Level:** 201

## What it shows
- `READ A,B,C` from `DATA 0,1,3` for the weights that combine three predictors (lines 360-370).
- `DIM M(26,2),K(2,2),L(8,2)` for tables of counts keyed to the last 1, 2 or 3 digits (lines 380-450).
- `INPUT N(1),...,N(10)` to take ten numbers at once, with `SGN` used to check each is 0, 1 or 2 (lines 550-620).
- `RND(1)<.5` to break ties between equal predictions (line 730).
- `Z-INT(Z/9)*9` as a modulus to keep the context state in range (lines 860, 880).

## What you might learn
- The program learns your habits: it keeps counts of which digit followed each recent pattern and guesses the digit with the highest weighted total.
- Three contexts (last digit, last two, last three) are blended with weights 0, 1 and 3, so the shortest context is ignored unless you change the DATA.
- People are poor random number generators, so a program that watches for patterns can beat chance.
- A plain guess is right a third of the time, so the program compares its total with 10 out of 30.

## Try it
- Change the weights in the DATA statement (line 370), for example to `1,1,3`, and see whether the computer does better or worse against your sequences.
- Type digits from a real coin or die and then a deliberate pattern, and compare the computer's scores.
- Change the 10 in lines 930-940 and the loops if you want a longer round.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run DIGITS.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
