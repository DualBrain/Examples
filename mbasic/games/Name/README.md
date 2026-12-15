# Name

Asks for your name, prints it backward, then prints the letters sorted into alphabetical order, and finishes with a pleasant sign-off. It teaches nothing about courtesy but a good deal about handling strings letter by letter.

**Level:** 201

## What it shows
- Splitting a string into an array with `B$(I)=MID$(A$,I,1)` in a `FOR` loop.
- `FOR I=L TO 1 STEP -1` to print the characters in reverse.
- An insertion sort (lines 100-130) that compares characters with `IF T$>B$(I)`.
- `INPUT` of the whole name and `LEN(A$)` to count its letters.

## What you might learn
- Strings can be compared with the same operators as numbers, using alphabetical (ASCII) order.
- An insertion sort picks up each item and slides it left past larger ones; here the items are letters.
- Because capital and lowercase letters have different codes, a name with mixed case sorts capitals first.
- Reversing is a loop that counts down instead of up.

## Try it
- Print the first letter and last letter of the name on their own lines.
- Change line 110 to `IF T$<B$(I)` to sort the letters in reverse order.
- Count how many vowels are in the name with `IF INSTR("AEIOU",B$(I))>0`.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run NAME.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
