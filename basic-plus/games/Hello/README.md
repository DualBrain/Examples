# Hello

A conversation with a make-believe computer psychologist. It asks your name, asks if you are enjoying yourself, and offers advice on sex, health, money or job problems, then charges you five dollars for the advice and asks if you left the money.

**Level:** 101

## What it shows
- `INPUT` of names and answers into the strings `N$`, `B$`, `C$`, `D$`, `E$` and `G$`.
- `IF B$="YES" THEN 70` style tests that choose which reply to print.
- Repeated reply with the user's name inserted using `PRINT ... N$ ...` to make the program seem personal.
- A pause using an empty loop, `FOR I=1 TO 2000: NEXT I`, before the bill.

## What you might learn
- A program can feel conversational with nothing more than string comparison and canned replies.
- Reprompting on bad input (lines 60, 215, 275 and 335) is a basic pattern: keep asking until the answer is understood.
- The same answer routine is reused by jumping back to line 125 for further problems.
- Putting the user's input back into the output is the idea behind simple chatbots.

## Try it
- Add a new problem type, such as GAMES, by adding a test after line 136 and a new block of replies.
- Change the price on line 302.
- Make answers case-insensitive by converting with `UCASE$` or by accepting a lowercase `yes` as well as `YES`.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HELLO.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
