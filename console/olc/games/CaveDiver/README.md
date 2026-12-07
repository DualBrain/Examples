# Cave Diver

A tiny game in which you fall down a winding cave and steer with the arrow keys to stay inside it.

**Level:** 301

Inspired by javidx9's [A Request! Then Some Terrible Code](https://youtu.be/oJGx8cqaJLc), a game squeezed into as little
C++ as possible. This is a translation of it into Visual Basic, short names and all, so it is meant to be read as a
puzzle rather than as a model of style. Windows only: it calls the Win32 console and keyboard functions directly.

## Run it

```
dotnet run
```

Use the left and right arrow keys to stay between the `#` walls. Touching the `.` rock costs health, and the game ends
when it runs out.

## What it shows

- A very compact game loop: timing, world update, drawing and collision in one procedure
- Using a single character array as a scrolling screen
- Reading the arrow keys with `GetAsyncKeyState`
