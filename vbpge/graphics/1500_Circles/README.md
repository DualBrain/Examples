# 1500 Circles

A spirograph-like pattern built from 1,500 circles, added one per frame in a repeating cycle of colors.

**Level:** 201

Uses the SpecBAS-style helpers that come with the library.

## Run it

```
dotnet run
```

An 800 by 600 window draws one circle every sixtieth of a second along a looping curve until all 1,500 are in place. Press Escape to quit.

## What it shows

- Parametric math with `MathF.Sin` and `MathF.Cos` to place each circle and vary its radius
- `DrawCircle` with a color chosen from a `Select Case`
- Building the picture incrementally, one shape per frame, without clearing the screen
- Throttling updates to about 60 per second with `elapsedTime`
- Quitting with `GetKey`
