# Colorful Waves

A 3D chart of a rippling surface drawn as colored contour lines, in the style of QBasic's SCREEN 12.

**Level:** 201

The program is a conversion of "A colorful level curve chart" by Luis Alberto Migliorero, a QBasic listing kept in the source comments, which links to the Facebook group post where it appeared.

## Run it

```
dotnet run
```

The chart is drawn once when the program starts and stays on screen. There are no controls.

## What it shows

- Evaluating a function `z(x, y)` over a grid and projecting it to 2D with a simple skew
- Erasing below each point with a black `DrawLine` so nearer lines hide the farther ones
- Choosing a color from the height with a `Select Case` over the 16 standard `Presets`
- Connecting neighbors with `DrawLine`
