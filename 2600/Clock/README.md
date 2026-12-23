# Clock

Counts seconds and minutes and prints them in the OUTPUT region.

**Level:** 101

## What it shows

- `Clear` empties OUTPUT so the time is redrawn in place.
- `Print B, A` puts two values on one line.
- `Mod 60` to wrap a counter.

## What you might learn

- `A + 1 Mod 60` adds before it takes the remainder, so no parentheses are needed.
- `B` counts up only when `A` has come back to 0.
- It keeps count, not time: it ticks as fast as the program runs.

## Try it

- Change the speed and watch the clock.
- Find how many steps one tick takes, and pick a speed that comes near a second.
- Add hours, if the program still fits in memory.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run Clock.BAS --dialect ATARI2600
```
