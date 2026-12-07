# Snake

The classic snake game, drawn in the console with a character buffer.

**Level:** 201

Inspired by javidx9's [Code-It-Yourself! Snake](https://youtu.be/e8lYLYlrGLg), which is written in C++. This is the same
program in Visual Basic. Windows only: it calls the Win32 console and keyboard functions directly.

![Snake](Snake.png)

## Run it

```
dotnet run
```

Steer with the left and right arrow keys. Eat the food, do not hit the wall or yourself, and press the space bar after a
game over to play again.

## What it shows

- Drawing a whole frame into a character array and writing it to a second console screen buffer with `WriteConsoleOutputCharacter`
- Calling Win32 functions from Visual Basic with `Declare` and `StructLayout`
- Polling the keyboard with `GetAsyncKeyState` instead of waiting for a key press
- A fixed-step game loop with a timer
