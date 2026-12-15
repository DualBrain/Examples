# Hangman

The classic word-guessing game. The computer picks a word from a built-in list, you guess letters one at a time, and each wrong guess adds a part to a gallows figure drawn on the screen. You lose after ten misses.

**Level:** 201

## What it shows
- `DATA` word lists are searched with `RESTORE` and `FOR I=1 TO Q: READ A$: NEXT I`, reading until the chosen word is reached.
- `DIM P$(12,12)` is a character grid for the gallows, and statements such as `P$(3,6)="-"` draw figure parts into it before it is printed.
- `MID$(A$,I,1)` splits the word into letters held in `L$()`, and `D$()` holds the dashes and revealed letters.
- `ON M GOTO 415,420,...` and `ON M GOTO 480,490,...` pick the message and the drawing for each wrong guess.

## What you might learn
- The gallows picture is data in a 12 x 12 array of characters, updated and reprinted each time, a simple model of a screen.
- The `U(Q)` array remembers which words have been used so the same one does not come up twice in a session.
- Keeping the letters already tried (`N$`) lets the program catch repeated guesses.
- After each correct letter, the program offers a chance to guess the whole word, a choice that risks nothing but a wrong answer.

## Try it
- Add words at the end of the `DATA` and change `N=50` in line 40 to match.
- Change the limit of ten wrong guesses by editing the drawing steps or adding new body parts.
- Draw a different figure by changing the characters in lines 480 to 570.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run HANGMAN.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
