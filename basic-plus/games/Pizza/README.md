# Pizza

A pizza delivery game: the program prints a map of a small town with sixteen houses lettered A to P, then five times a customer calls and you must tell the driver the grid coordinates of that house.

**Level:** 201

## What it shows
- Arrays of strings: `DIM S$(16),M$(4)` loaded by `READ` from the `DATA` lines at 200 and 210 (house letters, then the numbers 1 to 4 for the map edges).
- Drawing a map with nested `FOR I=1 TO 4` and `PRINT` pieces separated by semicolons and spaces.
- Using the player's name with `INPUT "WHAT IS YOUR FIRST NAME";N$` and printing it in every message.
- A random house chosen with `S=INT(RND(1)*16+1)` and an answer entered as a pair with `INPUT A(1),A(2)`.
- A conversion from the x,y answer to a house number: `T=A(1)+(A(2)-1)*4`.

## What you might learn
- How two coordinates (x across, y up) map onto one position in a list of sixteen items: the formula uses rows of four.
- Why the map is printed from the top row down while the coordinates count up from the bottom, which is why the loop uses `K=K-1`.
- How the program gives a useful wrong-answer reply: it tells you which house you named and where it lives, so you can learn the grid.
- How a game loop of five rounds can be repeated at the end with a yes or no question.

## Try it
- Change `FOR I=1 TO 5` in line 750 to deliver more or fewer pizzas per round.
- Add a count of wrong tries and print it at line 930.
- Change the map to 5 by 5 by extending the `DATA`, the `DIM`, the `INT(RND(1)*16+1)` and the map loops together.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run PIZZA.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
