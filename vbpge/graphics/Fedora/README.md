# Fedora

A fedora hat that draws itself slowly, one point per frame, in yellow and grey.

**Level:** 201

It is a conversion of an old BASIC listing for drawing a hat from a sine-based height function, the same shape as the Commodore PET Hat sample.

## Run it

```
dotnet run
```

The hat builds up on the screen from the back row to the front and then stops. There are no controls.

## What it shows

- Drawing one pixel at a time and keeping loop state in fields between frames
- A hidden-line trick with a per-column array of the lowest `y` seen so far
- Mirroring each point left and right to draw both halves of the hat
- Using `Presets.Yellow` and `Presets.Grey` for the two sides
