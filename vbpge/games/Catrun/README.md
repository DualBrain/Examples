# Catrun

A small cat animation: a 32 by 13 pixel running cat, stored as a table of numbers, crosses the screen one frame at a time.

**Level:** 101

## Run it

```
dotnet run
```

A cat runs along a magenta ground line across an 800 by 480 window and wraps around when it leaves the right edge. There are no controls.

## What it shows

- Sprite frames stored as rows of bits in 32-bit numbers
- Testing each bit and drawing a pixel for the ones that are set
- Stepping an animation on a timer using the elapsed time passed to `OnUserUpdate`
