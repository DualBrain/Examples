# Hammurabi

You rule ancient Sumeria for ten years, deciding each year how many acres of land to buy or sell, how much grain to feed the people, and how many acres to plant. Famine, rats and plague threaten you, and at the end you are rated on how many people starved and how much land each person has.

**Level:** 201

## What it shows
- `RND(1)` in several lines for the land price (`Y=C+17`), the harvest per acre, the rats and the plague (`Q=INT(10*(2*RND(1)-.3))`).
- `GOSUB 800` is a small routine that returns a random number from 1 to 5, and `GOSUB 710` and `GOSUB 720` print the 'think again' messages.
- `INPUT Q` with checks such as `IF Y*Q<=S` and `IF D<10*P` rejects impossible choices.
- A year counter `Z` ends the term with `IF Z=11 THEN 860`, and running totals `P1` and `D1` track starvation.
- `IF INT(D/2)<=S` checks that you have enough seed, half a bushel per acre.

## What you might learn
- Resource management: grain feeds people (20 bushels each), seeds the land (half a bushel an acre) and buys land, so every choice limits the others.
- A system of limits: one person can tend only 10 acres, so more land is useless without more people.
- Rules that punish and score: starving more than 45% of the people in one year ends your rule, and the final rating uses the average starvation percent and acres per person.
- Why it is a classic: a handful of formulas and a loop produce a surprisingly rich simulation.

## Try it
- Change the length of the term by changing the 11 in line 270 (and the 10-year text).
- Change the 20 bushels per person (`C=INT(Q/20)` in line 540) to see how harsh or easy the game becomes.
- Change the 45% starvation limit (`.45` in line 552) and watch how the game ending changes.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HAMURABI.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
