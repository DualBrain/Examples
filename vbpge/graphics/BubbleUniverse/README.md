# Bubble Universe

A swirling cloud of dots drawn by iterating a pair of sine and cosine equations 40,000 times per frame, the "Bubble Universe" effect.

**Level:** 201

## Run it

```
dotnet run
```

A slowly morphing, bubble-like pattern of colored dots fills the window. There are no controls.

## What it shows

- Plotting tens of thousands of single pixels per frame with `Draw`
- A feedback loop where each point's `u` and `v` values feed the next, with a slowly growing time offset
- Building a `Pixel` from the loop indices to color the dots
- Limiting the update rate to about 60 frames per second with an accumulated `elapsedTime`
- Using `Static` locals to keep state between calls to `OnUserUpdate`
