# Note Walker

A scale that runs by itself and changes its step while you hold a key.

**Level:** 101

## What it shows

- `Note` read and assigned in one line.
- `Key` used as a number in a sum.

## What you might learn

- Adding 7 sounds like going down one note, because only the value modulo 8 is heard.
- Numbers wrap after 99, and 100 is not a multiple of 8, so the run shifts when it wraps.
- Holding key 1 adds 8 and repeats one note.

## Try it

- Change 7 to 1, 2 or 5.
- Listen for where the scale shifts.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run Note_Key.BAS --dialect ATARI2600
```

The keypad, the picture and the sound are what the browser edition and VS Code are for: a plain command line shows only what the program prints.
