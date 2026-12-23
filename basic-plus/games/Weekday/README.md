# Weekday

You give today's date and a date of interest, such as a birthday. The program tells you the day of the week for that date (it declines dates before 1582), warns of Friday the thirteenth, gives an age in years, months and days, and estimates how long you have spent sleeping, eating and working or playing.

**Level:** 201

## What it shows
- `INPUT M1,D1,Y1` and `INPUT M,D,Y` read two dates, each as month, day and year on one line.
- `DEF FNA(A)=INT(A/4)` and `DEF FNB(A)=INT(A/7)` define helper functions for the calendar arithmetic.
- `READ T(I)` from `DATA 0,3,3,6,1,4,6,2,5,0,3,5` loads a month-offset table used to find the weekday.
- `GOSUB 1370` turns a fraction of your age (`F=.35` for sleep, `.17` for eating) into years, months and days.

## What you might learn
- Finding a weekday by formula combines century, year, month offset and day, then takes the remainder after dividing by 7; the program does that with `INT` since it has no remainder operator.
- Leap years need special handling for January and February, as in lines 360 to 460.
- Dates are compared by turning them into one number such as `(Y*12+M)*31+D`, an easy way to tell whether a date is past, present or future.
- Age is computed by borrowing days and months, like column subtraction.

## Try it
- Add a check that the month is between 1 and 12 before using `T(M)`.
- Change the fractions for sleep and eating in lines 940 and 970 to your own habits.
- Change the retirement age of 65 in line 920.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run WEEKDAY.BAS --dialect BASICPLUS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
