# Game Loop

A drawing benchmark in a Windows Forms game loop: each frame it clears a double-buffered surface, draws 1,400 random
shapes and shows how many frames per second it managed.

**Level:** 301

Windows only: it is a Windows Forms program that draws to a `PictureBox` with `BufferedGraphics`. The drawing is done by
a small `QbScreen` class that offers QBasic-style `Line`, `Circle` and `Pset` statements.

## Run it

```
dotnet run
```

The window fills with random colored lines, and the label shows the frame rate. Resize the window and the drawing
surface follows it. To see circles or single points instead of lines, change the starting value of `mode` in
`Form1.vb` (1 is lines, 2 is circles and 3 is points).

## What it shows

- A game loop written as an `Async` method that does one frame of work and then awaits `Task.Delay`, so the form stays responsive
- Manual double buffering with `BufferedGraphicsContext` and `BufferedGraphics`, and rebuilding the buffer when the window changes size
- Timing each frame with a `Stopwatch` and turning the result into frames per second
- Wrapping drawing in a class with QBasic-style statements
