# Hello World

A first tour of the pixel engine: random noise, colored squares, a square you move with the arrow keys, and a mouse cursor, switched with the space bar.

**Level:** 101

Written while following javidx9's [olcPixelGameEngine mouse video](https://youtu.be/tdqc9hZhHxM), which is written in C++. This is the same kind of introduction in Visual Basic.

## Run it

```
dotnet run
```

The window starts with every pixel filled with a random color. Press the space bar to move to the next demo: a column of random colored squares, then a white square you move with the arrow keys, then a small cross that follows the mouse (hold the left button to draw a filled rectangle). Another press starts over.

## What it shows

- Drawing single pixels with `Draw` and rectangles with `FillRect`, using `Pixel.Random()` for colors
- Reading the keyboard with `GetKey(...).Pressed` and `.Held`
- Reading the mouse position and button with `GetMouseX`, `GetMouseY` and `GetMouse`
- Frame-rate independent movement by scaling with `elapsedTime`
- A `Select Case` state machine with `Static` variables to keep state between frames
