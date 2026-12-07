# Typing Invaders

Letters fall down the window and you shoot them by pressing the matching key.

**Level:** 201

Windows only: it is a Windows Forms program. It is a small complete game with no packages: a form that draws itself,
a timer, and a list of falling letters.

## Run it

```
dotnet run
```

Press the letter you see falling. If more than one of that letter is on screen, the lowest one is hit. A letter that
reaches the bottom is a failure, and a key with no letter to match is a miss. The title bar shows the hits, misses and
failures. Press Escape to quit.

## What it shows

- A game loop driven by `OnPaint`: draw a frame, then ask for the next one with `Invalidate`
- Drawing the whole window yourself, with the paint styles that turn off the form's own background and buffering
- Limiting the frame rate with a `Stopwatch`, so a frame is drawn about every 16 milliseconds
- Keeping the game's things (the falling letters) in a list of small objects that each update and draw themselves
- Reading keys with `KeyPress` and `KeyDown`
