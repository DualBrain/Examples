# Literature Quiz

A four-question multiple-choice quiz on children's literature, covering Pinocchio, Bugs Bunny, The Wizard of Oz and Snow White. You type 1 to 4 for each answer, the program tells you whether you were right, and a final comment depends on your score.

**Level:** 101

## What it shows
- `INPUT A` followed by `IF A=3 THEN 46` style tests to check each answer (lines 43, 53, 63, 73).
- A counter `R=R+1` that adds one for each correct answer (lines 47, 57, 67, 77).
- `GOTO` to skip the right-answer text after a wrong answer (lines 44, 54, 64, 75).
- A final set of `IF R=4` and `IF R<2` tests to choose the closing message (lines 85-90).

## What you might learn
- A quiz is a list of questions, a correct-answer check and a score, and every question has the same shape.
- Branching on a score into perfect, poor and in-between outcomes is a three-way decision made with two `IF` statements.
- A wrong answer prints the correct one, so the quiz teaches as it goes.
- The program is a model for turning a list of facts into an interactive test.

## Try it
- Add your own question by copying a block (lines 40-47) with new line numbers and the right answer, and raise the perfect score test in line 85.
- Change the program to ask the questions in a random order using `RND`, `DATA` and `READ`.
- Add a loop at the end that asks whether to take the quiz again.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run LITQUIZ.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
