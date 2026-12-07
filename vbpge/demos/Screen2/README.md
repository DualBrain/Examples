# SCREEN 2 Demo

A mock-up of a QBasic program screen in 80 by 25 text mode: a "Primality Test" display with counters that tick up and a selection box that moves between three options.

**Level:** 101

The numbers are made up: a counter simply increases, and the program does not test any numbers for primes. It only imitates how a QBasic program would lay out its screen.

## Run it

```
dotnet run
```

Press the space bar to move the box between SINGLE, RANDOM and RANGE. The window is 640 by 400 pixels.

## What it shows

- QBasic-style `Locate` and `Print` written on top of the engine's `Draw`
- Drawing text from an 8 by 8 bitmap font in the `CharMap` class
- Interpolated strings with number formatting for the counters
- Drawing a selection rectangle and moving it with a key press
