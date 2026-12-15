# Animal

Think of an animal and the computer tries to guess it by asking yes/no questions. When it is wrong it asks you for a new question that tells your animal apart from its guess, and it remembers the answer for the rest of the run. Type LIST to see the animals it knows.

**Level:** 301

## What it shows
- `DIM A$(200)` and `READ A$(I)` to hold the whole knowledge base in one string array (lines 70-100, DATA in line 530).
- String functions `LEFT$`, `RIGHT$`, `MID$`, `LEN` and `VAL` to take stored records apart (lines 190-200, 410-460, 510).
- `GOSUB 390` to ask a question and follow the yes or no answer to the next record.
- `A$(0)=STR$(Z1+2)` to keep a count of used slots, and `STR$` with string concatenation to build new records (lines 340-370).
- `INPUT` with `LEFT$(A$,1)` so any answer starting with Y or N is accepted.

## What you might learn
- The program is a binary decision tree stored in an array: each record is either a question (`\Q...` with the record numbers to visit for Y and N) or an animal (`\A...`).
- Learning happens by splitting a leaf: the wrong guess becomes a question node with two children (lines 350-370), so the tree grows with each game.
- Storing a structure inside strings with `\` as a delimiter is a small form of serialization; lines 455-510 are a tiny parser.
- Nothing is saved when the program ends, so the knowledge lasts only for the run.

## Try it
- Change the two starting animals and their question in the DATA line (530).
- The LIST command prints four animals per row (`IF X=4`, line 645); change it to three.
- As a challenge, save the array to a file at the end of a game and reload it at the start so the computer keeps what it learned.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run ANIMAL.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
