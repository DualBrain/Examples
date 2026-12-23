# Two-Part Tune

A rising scale with a second, alternating note after every step.

**Level:** 101

## What it shows

- A counter, `A`, used as the note.
- `Mod` to tell odd from even.
- `If ... Then ... Else` as a statement.

## What you might learn

- `(A Mod 2) = 0` is 1 when `A` is even and 0 when it is odd.
- The counter goes on past 7: only its value modulo 8 is heard.

## Try it

- Change 4 to another note.
- Use `A Mod 3` for a three-beat pattern.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run Tune.BAS --dialect ATARI2600
```

The keypad, the picture and the sound are what the browser edition and VS Code are for: a plain command line shows only what the program prints.
