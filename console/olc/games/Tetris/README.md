# Tetris

Tetris in the console, with the pieces and the playing field kept in plain arrays.

**Level:** 201

Inspired by javidx9's [Code-It-Yourself! Tetris](https://youtu.be/8OK8_tHeCIA), which is written in C++. This is the same
program in Visual Basic. Windows only: it calls the Win32 console and keyboard functions directly.

![Tetris](Tetris.png)

## Run it

```
dotnet run
```

Move with the left and right arrow keys, drop with the down arrow and rotate with Z. Completed lines are marked and
then removed, and the pieces fall faster the longer you play.

## What it shows

- Tetromino shapes stored as strings, with a function that maps a position to a rotated index
- Collision testing between a piece and the field
- Drawing a frame into a character array and writing it to a second console screen buffer
- Polling the keyboard with `GetAsyncKeyState`
