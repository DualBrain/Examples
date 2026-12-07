# Sprite Transforms

A car sprite, rotated and positioned with a 2D affine transform and drawn with transparency.

**Level:** 201

Inspired by javidx9's [2D Sprite Affine Transformations](https://youtu.be/zxwLN2blwbQ), which is written in C++. This is the same program in Visual Basic. The program loads its car picture from the `assets` folder next to it.

## Run it

```
dotnet run
```

A top-down car appears on a dark cyan background. Hold Z to rotate it one way and X to rotate it the other way.

## What it shows

- Loading a sprite from a PNG file
- Building a `Gfx2D.Transform2D` from a translation, a rotation and another translation, and drawing the sprite through it
- Moving the sprite's pivot point to the origin before rotating
- Alpha blending with `SetPixelMode(Pixel.Mode.Alpha)` and returning to normal mode afterward
