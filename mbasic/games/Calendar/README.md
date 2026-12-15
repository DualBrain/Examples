# Calendar

Prints a full-year calendar for 1979, one month at a time, with each month's header showing how many days of the year have passed and how many remain. The weekday columns run Sunday through Saturday.

**Level:** 201

## What it shows
- `DATA` and `READ` with `FOR N=0 TO 12: READ M(N): NEXT N` to load the length of each month into an array.
- `ON N GOTO 230,240,...` to print a month name for each month number.
- `TAB(4+8*G)` to line numbers up in seven columns, and `CHR$(10)` for extra line feeds.
- A running total `S=S+M(N-1)` used to number days and to print `365-S` days remaining.

## What you might learn
- A calendar is arithmetic: the day number minus the days already used by earlier months gives the date within the month.
- Keeping the weekday in a counter `D` that carries from one month into the next is how the next month starts on the right column.
- Months are stored as data, not code, so a leap year is only a change in the DATA line (the program's comments say so).
- The year is fixed by the starting weekday value on line 130.

## Try it
- Make it a leap year by changing 28 to 29 on line 620 and 365 to 366 on line 360.
- Change line 130 to start the year on a different weekday and print another year, such as 1980 (a leap year starting on Tuesday).
- Replace the `ON N GOTO` list with a `DATA` list of month names read with `READ`.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run CALENDAR.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
