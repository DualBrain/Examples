# Quick Sort, the short way

Quicksort in a handful of lines using LINQ, in the style of the two-line version in Haskell.

**Level:** 201

The list is split into the items smaller than or equal to the first one and the larger ones, each part is sorted the same
way, and the pieces are joined back together. It is clear rather than fast.

## Run it

```
dotnet run
```

## What it shows

- Recursion with a generic function constrained to `IComparable`
- LINQ query expressions and `Skip`, `Concat` and `ToList`
- Writing an algorithm the way it reads on paper
