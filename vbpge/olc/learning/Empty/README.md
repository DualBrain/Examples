# Empty

The smallest vbPixelGameEngine program: a window with a blank pixel screen and the two methods every program overrides, ready to be filled in.

**Level:** 101

A starting template for the Visual Basic port of javidx9's olcPixelGameEngine. In javidx9's C++ videos this is the empty program he begins each project from; this is the same skeleton in Visual Basic.

## Run it

```
dotnet run
```

A 160 by 80 pixel screen, scaled up 10 times, opens and stays black. There are no controls.

## What it shows

- A class that inherits `PixelGameEngine` and sets `AppName` in its constructor
- Overriding `OnUserCreate` (called once) and `OnUserUpdate` (called every frame) and returning `True` from each
- Creating the window with `Construct(width, height, pixelWidth, pixelHeight)` and running it with `Start`
