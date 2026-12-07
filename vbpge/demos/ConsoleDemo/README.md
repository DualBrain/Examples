# Console Demo

A bouncing ball that you control from the engine's own in-window console.

**Level:** 101

## Run it

```
dotnet run
```

Press F1 to open the console, type a command and press Enter, and press F1 again to close it. The commands are `help`, `color r g b`, `speed n` and `clear`; Up and Down step through earlier commands. The ball waits while the console is open. Escape quits.

## What it shows

- `ConsoleShow` and `IsConsoleShowing`, with the time passed to `OnUserUpdate` being 0 while the console is open
- Handling commands by overriding `OnConsoleCommand`
- `ConsoleOut.WriteLine` and `ConsoleCaptureStdOut`, so that `Console.WriteLine` also writes to the console
- `ConsoleClear`
