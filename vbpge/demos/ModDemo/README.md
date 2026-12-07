# Mod Demo

A module player in the spirit of MOD4WIN, the Windows tracker player of the 1990s, with a WinAmp style playlist editor.

**Level:** 301

It plays Amiga ProTracker modules (`.mod`) with the ModPlayer extension. No module is included. Modules are widely shared (modarchive.org has thousands), but each belongs to its composer. It only uses the engine (the mouse, the keyboard and dropped files), so it is the same program on every backend. Needs a sound device.

## Run it

```
dotnet run
```

Without arguments it looks for `.mod` files next to the program and in the current folder; `dotnet run -- folder-or-file` names them instead. You can also drop modules or a folder of them on the window. The mouse works the buttons (play, pause, stop and skip), a click selects a row in the list, a double click plays it and the wheel scrolls. Keys:

- Space pauses or plays, Left and Right play the previous or next module
- Up and Down move in the list, Enter plays the selected module, Delete removes it from the list
- I turns interpolation on or off, S cycles the stereo separation (mono, a blend, hard pan)
- N switches the pitch between a PAL and an NTSC Amiga
- 1 to 4 turn a channel off and on

There is also a Web folder that runs the same program in a browser: run dotnet run in it. On the web page the ADD button or the A key chooses files.

## What it shows

- `ModDecoder` and `ModPlayer` playing a tracker module through `Sound.AddDecoder`, `Sound.LoadMusic` and `Sound.PlaySample`
- `Sound.InitialiseAudio`, pausing and stopping, and going on to the next module when the song ends
- A mouse driven interface drawn with plain engine calls: buttons, a scrolling list with a scroll bar, double click
- Receiving dropped files and folders
- One program that runs on the desktop and, through the Web project, in a browser
