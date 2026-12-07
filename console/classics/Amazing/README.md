# Amazing

The maze generator AMAZING from *BASIC Computer Games*.

**Level:** 201

You give a width and a length, and the program draws a random maze with one entrance at the top and one exit at the
bottom. It is game 02 in the book. The conversion keeps the original's numbered labels and `GoTo` flow, so the code reads
like the listing.

## Run it

```
dotnet run
```

Enter the width and length separated by a comma, for example `10,6`.

## What it shows

- MBASIC-style control flow translated line for line, with labels where the original had line numbers
- Why this project turns **Option Strict** off: the original uses untyped arrays and `Single` variables as array
  indexes, and keeping that makes the code match the listing
- Building a maze with a random walk
