# Nibbles

Microsoft's QBasic Nibbles, a snake game for one or two players, converted to Visual Basic.

**Level:** 201

The conversion keeps the original comments, procedure names and structure with as little change as possible.

Steer your snake around the board eating the numbers while avoiding the walls and the other snake: each number eaten
makes the snake longer and adds to the score. It shipped with MS-DOS 5.0. It runs in the terminal, using
[QB.Compatibility](https://github.com/DualBrain/QB.Compatibility), the library that provides the QBasic statements
(`LOCATE`, `COLOR`, `PLAY`, `INKEY$`, ...) as Visual Basic methods.

## Run it

```
dotnet run
```

Player one steers with the arrow keys and player two with W, A, S and D. P pauses. The terminal switches to an
80 x 25 text screen while the game runs.

## What it shows

- A real QBasic program converted by hand, with the original comments, procedure names and structure kept
- Text-screen drawing with `LOCATE`, `COLOR`, `PRINT` and `CLS`
- Background music and sound with `PLAY`
- Keyboard polling with `INKEY$`
