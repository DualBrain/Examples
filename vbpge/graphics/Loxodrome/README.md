# Loxodrome

A spiral line wrapped around a sphere, seen in 3D, drawn in green.

**Level:** 101

The source keeps the original BASIC listing in its comments. It was written for the Commodore Plus/4 and optimized by Csabo and a friend; the program is a conversion of it.

## Run it

```
dotnet run
```

The curve is drawn once and stays on screen. Press Escape to quit.

## What it shows

- Converting a short BASIC program line by line, keeping the formulas
- Computing a point on a sphere from sine and cosine and using its depth to decide what to draw
- `DrawLine` for the front of the curve and `Draw` for the back, so the hidden side looks dotted
- A window scaled up by 2 so the small drawing is easy to see
