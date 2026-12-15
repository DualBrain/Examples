# Word

A word-guessing game. The computer picks one of twelve five-letter words, and after each guess it tells you how many letters match and which letters they are, and shows the letters that are in exactly the right place. Type ? to give up and see the answer.

**Level:** 201

## What it shows
- `DATA 12,...` with the count first, then `READ N` and a loop of `READ S$` to pick a random word with `INT(RND(1)*N+1)`.
- `ASC(MID$(S$,I,1))` to store each letter as a code in the arrays `S` and `L`.
- Nested loops comparing every guess letter with every secret letter (lines 210-265), plus `CHR$` to rebuild strings of matches.
- `LEN(L$)` to check the guess is five letters, and `RESTORE` to re-read the list for a new game.

## What you might learn
- Two kinds of clue: common letters anywhere (a count) and exact position (the hint pattern), as in many word games since.
- Comparing every letter to every other letter is a nested loop; the cost grows as the word length squared.
- Treating letters as numbers with `ASC` and `CHR$` makes comparisons and string-building simple.
- A good guess strategy uses each clue to eliminate words from the list of candidates.

## Try it
- Add more words to the `DATA` lines and change the count 12 in line 530.
- Print the number of guesses when the player gives up.
- Change the word length from five to six by editing lines 110-140, 150, 200 and 210-220.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run WORD.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
