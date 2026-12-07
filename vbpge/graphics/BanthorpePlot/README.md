# Banthorpe Plot

A three-dimensional-looking surface plot with rippling terrain, redrawn as a parameter changes.

**Level:** 201

## Run it

```
dotnet run
```

The window shows a round, hidden-line style plot made of dots, and the shape of the ripples changes slowly each frame. Press Escape to quit.

## What it shows

- Drawing a function surface slice by slice with `Draw`
- A running maximum per slice to hide points behind earlier ones
- Square roots and sine to compute heights
- Slowly changing a divisor each frame to animate the surface
- Limiting updates to about 60 per second
