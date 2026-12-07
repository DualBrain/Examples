# Amiga Ball

A red and white checkered ball in the style of the famous Amiga demo, drawn pixel by pixel on a grey background with the colors cycling to make it look like it spins.

**Level:** 201

## Run it

```
dotnet run
```

A large checkered sphere sits in the middle of the window. Instead of moving the ball, the program changes palette entries each frame, which creates the spinning effect. Press Escape to quit.

## What it shows

- Mapping a flat circle onto a sphere with square roots and arctangents
- Drawing every pixel of the ball with `Draw`, using colors from a palette array
- Animating by changing palette entries rather than redrawing different shapes
- Clearing and redrawing the full frame every update
