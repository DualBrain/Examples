# Decal Demo

Decals and layers: a picture drawn as a shape that can be turned, scaled, warped, tinted and blended, over a background layer that sways.

**Level:** 201

## Run it

```
dotnet run
```

Space switches the blend mode of the glow (additive, multiplicative, normal), L shows or hides the background layer, and the mouse moves the lower right corner of the warped picture. Escape quits.

## What it shows

- Making a `Decal` from a `Sprite` that is drawn in code, with smoothing turned on
- `DrawRotatedDecal` with a scale and a tint, and `DrawWarpedDecal` onto four corners
- `GradientFillRectDecal` with `SetDecalMode` (`Additive`, `Multiplicative`, `Normal`)
- `DrawStringDecal`, `DrawRotatedStringDecal` and `DrawLineDecal` for text and lines at any size or angle
- `CreateLayer`, `EnableLayer` and `SetLayerOffset`: a layer drawn once and then scrolled without redrawing, behind a see-through canvas
