# Diamond

Asks for an odd number between 5 and 21 and fills the page with a grid of small diamonds of that width, each drawn with rows that grow and then shrink. Each row is printed as the letters CC followed by exclamation marks.

**Level:** 201

## What it shows
- Nested `FOR` loops, including a loop that counts down with `FOR N=X TO Y STEP Z` after `Z=-2` is set on line 85.
- `TAB((R-N)/2)` to indent each row so the diamond is centered.
- `MID$(A$,C,1)` and `LEN(A$)` to print the characters of `A$="CC"`, switching to `"!"` once the string runs out.
- `Q=INT(60/R)` to decide how many diamonds fit across and down the page.

## What you might learn
- A diamond is rows of width 1, 3, 5 and so on up to R, then back down; the growth and shrinking are both handled by one loop with a changed step.
- Centering is arithmetic: the indent is half of the leftover width.
- Reusing a loop by changing its limits (lines 10 and 85) is a way to avoid writing the same code twice.
- The whole pattern repeats `Q` times across the line, so tiling is just another nested loop.

## Try it
- Change `A$="CC"` on line 6 to a longer string, such as `"DIAMOND"`, and see how the rows fill with it.
- Replace the `"!"` on line 32 with another filler character.
- Remove the outer `FOR L=1 TO Q` loop to print only a single row of diamonds.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run DIAMOND.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
