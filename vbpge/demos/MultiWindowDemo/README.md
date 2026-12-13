# Multi Window Demo

A launcher window that opens other windows. Each one is an ordinary vbPixelGameEngine program of its own, with its own animation and its own keyboard and mouse input. It is an exploration of what the library does today when several engines live in one process, so each window shows how many keys and clicks it received and the launcher lists what the windows report.

**Level:** 301

## Run it

```
dotnet run
```

Click a button in the launcher, or press 1 to 4, to open a window: bouncing balls, a starfield, a paint canvas, a typing window. Escape closes the window you are in. Closing the launcher (Escape or the close button) closes all the other windows with it: each is asked to end and waited for, so each runs its own `OnUserDestroy` before the program exits.

## How it is laid out

Each window is a file of its own, and a window knows nothing about the others:

| File | What it is |
| --- | --- |
| `Program.vb` | `Main`: starts the launcher like any other vbPixelGameEngine program |
| `Launcher.vb` | The main window: buttons that start the other windows, and the list of what they reported |
| `ChildWindow.vb` | Shared by the four windows below: an id, counters for the keys and clicks it received, the header, Escape to close |
| `BallsWindow.vb`, `StarsWindow.vb`, `PaintWindow.vb`, `TypingWindow.vb` | One window each, with its own state, animation and input |
| `WindowStarter.vb` | Starts a window on a thread of its own: construct, then start |
| `Hub.vb` | The only thing shared: how many windows are open and a short log, safe to use from any thread |

## Status

This needs a vbPixelGameEngine that supports several engines in one process. The published 1.0.0 package does not: the launcher runs, but a second window fails to start on Windows, because that version registers its window class once per engine, sends every window message to the most recently created engine, and shares one global "running" flag.

The library in the vbPixelGameEngine repository has those fixed, and this demo uses `SupportsMultipleEngines()` from it, so the project builds against the library source (a `ProjectReference` to `../vbPixelGameEngine`, next to this repository) until the next package is out; then switch it back to a `PackageReference`. The launcher greys out its buttons when the backend says it cannot open more windows.

What is known so far (the Windows backends and the X11 ones, OpenGL 3.3 and XRender, were each tried with three engines at once; the demo itself only on Windows, Direct3D 11):

- Four windows ran at once, each with its own animation and its own keyboard and mouse input.
- Closing one of the extra windows leaves the others running. Closing the launcher closes the others with it (see `Hub.CloseAll`); without that, the program would end with them cut off mid-frame, because the extra windows run on background threads.
- There is no frame limiter yet, so every open window uses a lot of processor time (vsync was not tried).
- Not tried yet: putting a window inside an existing application window.
