# Sort Test

Two simple sorts, an exchange sort and a bubble sort, run on the same 1000 random numbers and timed.

**Level:** 101

Both are slow by design (they compare every pair or repeat passes), and the sample shows the timing of each. It is a
translation of a short RCBasic comparison program.

## Run it

```
dotnet run
```

## What it shows

- Filling an array with `Rnd` and sorting it in place with nested loops
- Timing code with `Stopwatch`
- That a better algorithm, not a faster computer, is what matters at larger sizes: try changing `count`
