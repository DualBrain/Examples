# File System Watcher

Watches a folder and prints a line each time a text file in it is created, changed, renamed or deleted.

**Level:** 101

This is the `FileSystemWatcher` example from the .NET documentation, in Visual Basic.

## Run it

```
dotnet run -- <folder>
```

Give it a folder to watch. Then create, edit, rename and delete `.txt` files in that folder from another window. Press
`q` to quit.

## What it shows

- Creating a `FileSystemWatcher` and choosing what to watch with `Filter` and `NotifyFilter`
- Handling its events with `AddHandler`
- That the events arrive on another thread while the program waits for a key
