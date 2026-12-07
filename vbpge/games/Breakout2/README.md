# Breakout

A Breakout clone modeled on the Atari 2600 version: six rows of colored bricks, a four-section paddle that decides the rebound, a ball that speeds up as you play, and a score and lives counter drawn with hand-made digits.

**Level:** 201

## Run it

```
dotnet run
```

A 320 by 210 playfield, scaled up four times, shows the walls, the colored bricks, the paddle and the ball. The paddle follows the mouse, or you can use the left and right arrow keys; Space or the left mouse button serves the ball (and starts a new game after the last life), and Escape quits.

The paddle has four sections and the section the ball touches alone decides the rebound: the outer sections send it off at about 30 degrees from the horizontal, the inner sections at about 60, and never straight up or sideways. The ball speeds up after the 8th, 16th and 48th paddle hit and when it breaks a brick in the top two rows, and the paddle shrinks to half its width when the ball touches the top wall. The sounds imitate the Atari 2600's TIA chip (square waves and noise built in memory from its 31.4 kHz clock dividers), with a higher pitch for each higher row. Bricks are worth 1, 3 or 5 points by row, and the wall is rebuilt when it is cleared.

## What it shows

- Small `Block`, `Ball` and `Paddle` classes that draw themselves into the engine
- Building a block wall from rows and columns with a color per row
- Drawing the score and lives from string bitmaps, one digit at a time
- Moving the ball and the paddle by elapsed time (pixels a second), so the speed does not depend on the frame rate
- A rebound table indexed by paddle section and speed step, instead of reflecting the angle
- Moving the ball in steps of at most a pixel so that it cannot jump over a brick
