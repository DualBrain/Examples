# Compare Folders

Compares two folders, including everything inside them, and lists what only one of them has and which files differ in size.

**Level:** 101

It is handy for checking a copy or a backup. It ignores `desktop.ini`, `Thumbs.db` and `.DS_Store`, and it exits with 0
when the folders match, 1 when they differ and 2 when it was not given two folders that exist.

## Run it

```
dotnet run -- <first folder> <second folder>
```

## What it shows

- Walking a folder tree with `Directory.EnumerateFiles` and `EnumerationOptions`
- Using a `Dictionary` keyed by relative path (ignoring case) to compare two sets
- Returning an exit code from `Main` so a script can act on the result
