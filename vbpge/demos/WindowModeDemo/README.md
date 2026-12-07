# Window Mode Demo

The two window options of `Construct`, cohesion and a real window, so you can resize the window and see how each one behaves.

**Level:** 101

## Run it

```
dotnet run
```

With no argument the picture is stretched to fit the window, keeping its shape. Start it with `dotnet run -- cohesion` and the picture grows by whole pixels only (2x, 3x and so on) and sits in the middle with a border. Start it with `dotnet run -- real` and the screen is as big as the window, so resizing gives you more or fewer pixels to draw on. Resize the window to see the difference. The screen shows a yellow border, crossed diagonals, a red dot at the mouse and the current screen, pixel and window sizes. Escape quits.

## What it shows

- The `cohesion` and `realWindow` arguments of `Construct`
- Reading the sizes at run time with `ScreenWidth`, `ScreenHeight`, `GetScreenPixelSize` and `GetWindowSize`
- Choosing the mode from a command line argument
- Drawing with `DrawRect`, `DrawLine`, `FillCircle` and `DrawString`
