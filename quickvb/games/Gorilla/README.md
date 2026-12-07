# Gorilla

Microsoft's QBasic Gorillas, a two-player game in which two gorillas on a city skyline throw exploding bananas at each other.

**Level:** 201

The program is ported to Visual Basic with the original comments, procedure names and structure kept. It uses
[QB.Compatibility](https://github.com/DualBrain/QB.Compatibility), the library that provides the QBasic statements as
Visual Basic methods, and opens an SDL2 window.

## Run it

```
dotnet run
```

Press a key at the title screen, type the two player names (Enter for the defaults), the number of points to play to
and the gravity, then choose `V` to watch the intro or `P` to play.

On your turn type an angle (0 to 360) and a velocity, each followed by Enter. Mind the wind arrow at the bottom of the
playfield, the skyline and the sun, which gets shocked when a banana passes through it. The window stays open at the
end until a key is pressed.

## What it shows

- Graphics statements called directly as in QBasic: `SCREEN` 9 (with a fall back to `SCREEN 1`), `LINE` with the `B`
  and `BF` options, `CIRCLE` with arcs and aspect, `PAINT`, `PSET`, `POINT` and `PALETTE`
- Sprites with `GET` and `PUT` (`PSET` and `XOR`), including the banana and gorilla pictures kept in `DATA`
  statements read with `RESTORE` and `READ`
- Sound and music with `PLAY` strings and `BEEP`
- Text on a graphics screen with `LOCATE`, `PRINT`, `VIEW PRINT`, `INPUT` and `LINE INPUT`, and keyboard polling with
  `INKEY$`
- The QBasic `ON ERROR` mode probing replaced by `Try`/`Catch`, and `TRUE`/`FALSE` flags replaced by `Boolean`
