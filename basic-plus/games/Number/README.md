# Number

A guessing game of chance. You start with 100 points and guess a number from 1 to 5. The computer draws five random numbers, and which one you match decides whether you gain, lose, double or halve your points. You win when you pass 500.

**Level:** 101

## What it shows
- `DEF FNR(X)=INT(5*RND(1)+1)` defines a function for a random number from 1 to 5, called five times (`R`, `S`, `T`, `U`, `V`).
- `INPUT "GUESS A NUMBER FROM 1 TO 5";G` prompts and reads the guess in one statement.
- A chain of `IF G=R THEN 30`, `IF G=S THEN 40` and so on gives a different result for each match.
- `P=P+P` doubles the score and `P=P-(P*.5)` halves it.

## What you might learn
- How the order of tests matters: the first match decides the result, and a guess that matches none falls through to the lose-5 line.
- The expected value of a game: some outcomes lose, some gain, one doubles and one halves, so you can reason about whether points trend up or down.
- User-defined functions: `FNR` hides the formula for a random whole number in a range.
- A win condition checked after every turn (`IF P>500`).

## Try it
- Change the winning score 500 in line 80 (and the text in line 8) to 200 for a quicker game.
- Change the amounts in lines 30, 40 and 60 and see how often you win.
- Make it a guess from 1 to 10 by changing `5*RND(1)` in line 10 and the checks that use 5.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run NUMBER.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
