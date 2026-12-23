# Buzzword

Prints three-word phrases of fancy education-style jargon that you can drop into reports and speeches. Type Y for another phrase or anything else to quit.

**Level:** 101

## What it shows
- `DIM A$(40)` and `FOR I=1 TO 39 : READ A$(I) : NEXT I` load a word list from `DATA` statements.
- `A$(INT(13*RND(1)+1))` picks a random word from the first group of 13; offsets of 14 and 27 pick from the second and third groups.
- `PRINT A$(...);" ";` chains three words onto one line.
- `INPUT Y$ : IF Y$="Y" THEN 110 ELSE GOTO 999` is a one-line loop controlled by the player.

## What you might learn
- Random choice from a list is the heart of a text generator: three groups of 13 words give 13 x 13 x 13 = 2,197 possible phrases.
- Arranging the word list in groups lets each position in the phrase draw from its own set of words.
- The same pattern powers madlibs, name generators and simple procedural text.

## Try it
- Add words by extending the `DATA` and changing 13 and the offsets (keep `DIM` large enough).
- Replace the word list with your own theme, such as space or cooking vocabulary.
- Print a fourth word by adding another group and another `PRINT A$(...)` call.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run BUZZWORD.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
