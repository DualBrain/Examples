# Climbing Notes

A tune that climbs step by step, then jumps back, made with three lines of arithmetic on `Note`.

**Level:** 101

## What it shows

- `Note = ...` plays a sound, and `Note` can be read back like a variable.
- `If ... Then ... Else` used inside an expression: it chooses the value to assign.
- `Goto 1` to repeat for ever.

## What you might learn

- Only the value modulo 8 is heard, so there are eight notes, 0 to 7.
- Lines 2 and 3 go up two and come back, so each pass of the loop moves the tune by line 1 alone.
- There are no negative numbers: `Note - 11` wraps round from 0 to 99.

## Try it

- Change the 4 in line 1 to 2 or 6.
- Change lines 2 and 3 to use 3 instead of 2.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run Notes.BAS --dialect ATARI2600
```
