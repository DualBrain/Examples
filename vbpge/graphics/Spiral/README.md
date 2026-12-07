# Spiral

Two thousand green dots form a looping, braided curve that slowly shifts, like a classic oscilloscope figure.

**Level:** 101

## Run it

```
dotnet run
```

The curve evolves by itself. There are no controls.

## What it shows

- Calculating each dot's position from sums of sine and cosine terms
- A slowly growing offset that animates the pattern
- `FillCircle` for each dot on a dark green background
- Limiting the update rate to 120 frames per second with an accumulated `elapsedTime`
