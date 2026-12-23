# War

The card game of War. You and the computer each turn up one card from a shuffled deck of 52, and the higher card wins a point. Cards are shown as suit and rank, such as S-7 for the seven of spades, and you can stop at any time or play through the whole deck.

**Level:** 201

## What it shows
- `DATA` lines list all 52 cards as strings, and `READ A$(I)` loads them into an array (`DIM A$(52),L(54)`).
- `L(J)=INT(52*RND(1))+1` with a `FOR K=1 TO J-1` check shuffles the deck by drawing numbers that have not been used yet.
- `N1=INT((M1-.5)/4)` turns a card number into its rank, since the four suits of one rank are listed together.
- `INPUT V$` and `IF V$="YES"` handle the continue question, and `IF L(P+1)=0` detects the end of the deck.

## What you might learn
- Shuffling by rejection: pick a random card, and if it was already picked, try again. It is simple but slows down near the end of the deck.
- Encoding order in data: the cards are listed from 2 up to ace, four suits each, so the rank is the position divided by four.
- Comparing ranks rather than suits, with ties scoring nothing.
- A pointer `P` stepping through the shuffled list is all you need to deal cards.

## Try it
- Add a count of ties and print it with the final score.
- Add a closing line at 650 that says who won overall by comparing `B1` and `A1`.
- Replace the suit letters in the DATA statements (S, H, C, D) with other marks and see the cards change.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run WAR.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
