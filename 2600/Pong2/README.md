# Catch the Ball

A ball climbs the screen at a slant; slide your square along the top with the keypad to meet it, and it sounds and starts again from the bottom.

**Level:** 201

## What it shows

- Two squares: yours (`Hor1`, `Ver1`) and the ball (`Hor2`, `Ver2`).
- `Key` to move your square by that many places.
- `Hit` and `Note` to notice a catch and sound it.

## What you might learn

- Your square never leaves the top, because `Ver1` is never changed and starts at 0.
- Numbers run from 0 to 99 and wrap: `Ver2 - 3` takes the ball from the top back to the bottom, and `+ 8` takes it from the right back to the left.
- Both commands after `Then` on line 4 happen only on a hit: a false `If` skips the rest of its line.
- The two squares start in the same place, so the first pass already counts as a catch.

## Try it

- Change 8 and 3 to give the ball another path.
- Count your catches in a variable.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run Pong2.BAS --dialect ATARI2600
```

The keypad, the picture and the sound are what the browser edition and VS Code are for: a plain command line shows only what the program prints.
Keep the graphics region on screen: `Hit` is only right while the squares are drawn.
