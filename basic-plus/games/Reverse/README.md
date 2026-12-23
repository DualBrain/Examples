# Reverse

A puzzle in which the computer shuffles the numbers 1 to 9 into random order and you try to sort them into ascending order. Each move you say how many numbers, counting from the left, to reverse, and the program reports how many moves you took.

**Level:** 201

## What it shows
- An array `DIM A(20)` filled with random numbers using `INT(N*RND(1)+1)` and retried on duplicates (`IF A(K)=A(J) THEN 230`).
- Swapping elements with a temporary variable in the loop `FOR K=1 TO INT(R/2)` to reverse the front of the list.
- Subroutines for printing the list (`GOSUB 610`) and the rules (`GOSUB 710`).
- A win check by looping through the list and testing `A(K)<>K`.

## What you might learn
- Generating a random shuffle without repeats by drawing and re-drawing until a number is new.
- Reversing the first R items is a pancake-flip; there is a systematic way to sort any list with such flips, taking about two flips per number.
- Using `INT(R/2)` swaps to reverse a segment is the standard in-place method.
- A game state kept in one array makes the display and the win test simple.

## Try it
- Change `N=9` on line 150 to 6 or 12 for a shorter or longer puzzle.
- Add a limit on moves and tell the player when they exceed it.
- Try to find a method that always wins within 2*N moves and test it.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run REVERSE.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
