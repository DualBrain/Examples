# Synonym

A vocabulary drill: the computer shows a word and you type a synonym for it; typing HELP gives you one, and a correct answer earns a random word of praise, until all ten word groups have been used.

**Level:** 201

## What it shows
- A word bank in `DATA` where each line starts with a count and then the words, such as `DATA 5,"FIRST","START","BEGINNING","ONSET","INITIAL"`, read with `READ N2` and `READ W$(J)`.
- `RESTORE` at line 150 to go back to the start of the data for every question, and a skip loop (`FOR I=1 TO N1`) to reach the chosen group.
- An array `R(30)` of flags that remembers which groups have been used, with `IF R(N1)=1 THEN 170` to pick again.
- Praise picked at random with `R$(INT(RND(1)*5+1))` from five stored words.
- A loop over the group with `FOR K=1 TO N2`, skipping the word shown (`IF G=K`), to check the answer against every other word.

## What you might learn
- How data can be self-describing: each group says how many words it has, so groups can have different lengths.
- How to ask each question only once without sorting: mark each used group and re-draw the random number when it comes up again.
- How to give hints without repeating them: the list `L` holds the hint words, and each hint is removed with `L(G1)=L(L(0))` and `L(0)=L(0)-1`.
- Why any other word in the group is accepted, not just one stored answer.

## Try it
- Add an eleventh group of words, and change the first `DATA 10` in line 500 to 11.
- Add more praise words to `R$` and change the `5` in line 320 and the `DIM R$(5)` in line 10 to match.
- Print the number of right answers at the end by adding a counter in line 320.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SYNONYM.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
