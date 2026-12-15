# Letter

The computer thinks of a letter from A to Z and you guess it. After each guess you are told to try a higher or lower letter, and when you win the game tells you whether it took more than five guesses.

**Level:** 101

## What it shows
- `L=65+INT(RND(1)*26)` chooses a random ASCII code from 65 (A) to 90 (Z).
- `A=ASC(A$)` converts your typed letter to its code so it can be compared by size.
- `IF A>L THEN 480` and the TOO HIGH or TOO LOW messages give feedback after each guess.
- `FOR N=1 TO 15: PRINT CHR$(7);: NEXT N` rings the bell for a good score.

## What you might learn
- Letters are numbers in disguise; comparing their ASCII codes makes alphabetical order easy to test.
- Halving the range at each guess finds any of 26 letters in at most five guesses, which is why the program says it should not take more than five.
- This is the binary search idea in its simplest form.

## Try it
- Change the range in line 310 to pick only from the first half of the alphabet.
- Type a lowercase letter and see what happens, then convert it by subtracting 32 when its code is over 96.
- Add a limit on guesses and print the answer when it is reached.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run LETTER.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
