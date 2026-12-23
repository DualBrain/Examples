# One-Paddle Pong

A ball bounces up and down while you move the paddle at the top with the keypad.

**Level:** 201

## What it shows

- The two squares, `Hor1`, `Ver1` and `Hor2`, `Ver2`, as the graphics.
- `Hit`, which is 1 when the squares overlap on screen.
- `Key` to move the paddle by that many places.

## What you might learn

- Line 4 keeps the direction in whether `Ver1` is odd or even: odd moves down by 8, even adds 92, which is 8 up once it wraps at 100.
- A hit sets `Ver1` to 9, odd, and the ball heads down; the bottom sets it to 88, even, and it heads back up.
- A ball that misses the paddle wraps round from the top to the bottom.

## Try it

- Change 7 in line 5 to change the ball's angle.
- Keep score in a variable.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run Pong1.BAS --dialect ATARI2600
```

The keypad, the picture and the sound are what the browser edition and VS Code are for: a plain command line shows only what the program prints.
Keep the graphics region on screen: `Hit` is only right while the squares are drawn.
