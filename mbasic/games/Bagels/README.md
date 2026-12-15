# Bagels

The computer picks a secret three-digit number with no repeated digits, and you try to guess it in up to 20 tries. After each guess it gives clues: PICO for a right digit in the wrong place, FERMI for a right digit in the right place, and BAGELS if no digit is right.

**Level:** 201

## What it shows
- `A(I)=INT(10*RND(1))` with a repeat check (`IF A(I)=A(J) THEN 160`) builds a secret number with three different digits.
- `ASC(MID$(A$,Z,1))` pulls each typed character apart, and the range test against 48 and 57 rejects anything that is not a digit.
- `IF LEN(A$)<>3 THEN 630` and the `WHAT?` message validate the guess before it is scored.
- `FOR I=1 TO 20 ... NEXT I` limits the player to twenty guesses, and `PRINT "PICO ";` inside a loop prints one clue word per match.

## What you might learn
- Scoring is two separate counts: exact matches (D, same position) and misplaced matches (C, cross-position comparisons).
- Because the secret has no repeated digits, simple pairwise comparison counts clues correctly; that is why guesses with repeated digits are rejected.
- The clue words give counts, not which digit they refer to, so the game is a small logic puzzle where each reply eliminates many possible numbers.
- Line 720 compares `LEFT$(A$,1)` to the three-letter string "YES", which can never match, so as written the game does not offer a second round; spotting that is a good debugging lesson.

## Try it
- Change `FOR I=1 TO 3` (line 150) and the matching loops to make a four-digit secret; the scoring section needs extending too.
- Change `FOR I=1 TO 20` and the text on lines 610 and 615 to allow more or fewer guesses.
- Fix the play-again test on line 720 by comparing `LEFT$(A$,1)` with "Y", and see the replay work.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run BAGELS.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
