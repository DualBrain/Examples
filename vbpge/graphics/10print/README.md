# 10 PRINT

The classic one-line BASIC maze, `10 PRINT CHR$(205.5+RND(1));:GOTO 10`, drawn as random diagonal line segments that fill the screen and then scroll upward.

**Level:** 201

## Run it

```
dotnet run
```

A blue screen fills row by row with white diagonal strokes, each one leaning left or right at random. When the screen is full it scrolls up one row at a time. There are no controls.

## What it shows

- Drawing into an off-screen `Sprite` with `SetDrawTarget` and copying it to the screen with `DrawSprite`
- Scrolling the picture with `DrawPartialSprite` and clearing the new row with `FillRect`
- Choosing a stroke at random with `Rnd` and drawing it with `DrawLine`
- Pacing the animation with an accumulated `elapsedTime` delay
- Alternate stroke patterns left in the source as comments
