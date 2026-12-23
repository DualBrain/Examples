# Math Dice

A math drill that shows two dice as pictures made of characters, one after the other, and asks you for the total. You get two tries before the program tells you the answer, and then the dice roll again until you press Control-C.

**Level:** 101

## What it shows
- `D=INT(6*RND(1)+1)` rolls a die.
- A chain of `IF D=1 THEN 200`, `IF D=2 THEN 180` and similar tests builds each row of the die face from `PRINT "I * * I"` lines.
- A counter `N` shows two dice before asking, and `A=D` remembers the first die.
- `INPUT T1` and `INPUT T2` give two attempts, compared with `IF T1=T`.

## What you might learn
- Drawing with text: each die face is three rows, and each row follows a rule. For example the middle row has a center spot for 1, 3 and 5, two spots for 6 and none for 2 and 4.
- A small teaching loop: question, answer, hint, second answer, correction.
- Using a variable to remember an earlier value (the first die) while the next is rolled.

## Try it
- Add a score: count right answers with a new variable and print it after `RIGHT!`.
- Change `INT(6*RND(1)+1)` in line 110 to `INT(4*RND(1)+1)` for easier sums (faces 5 and 6 never appear).
- Change the messages in lines 540 and 570 to something friendlier or funnier.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run MATHDICE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
