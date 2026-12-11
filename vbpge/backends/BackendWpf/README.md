# WPF Backend

Plugs the engine into an ordinary WPF window, so a game runs inside the Windows presentation framework instead of the library's own window code.

**Level:** 301

The engine's screen is a small control, `PixelScreen`, that copies each frame into a `WriteableBitmap` and draws it with nearest neighbor sampling inside the letterbox the engine asks for. No XAML is used: the window and its one control are made in code. WPF is part of .NET on Windows, so there is no package to add; the project only says `UseWPF`.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. Drop a file on the window and the engine reports it. It runs on Windows only.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IFrameDriver`, `IWindowControl`, `IWindowPlacement`, `IWindowIcon` and `ILockKeys`
- WPF owning the main thread and its dispatcher: `RunFrames` runs the application, and each time the display is ready (`CompositionTarget.Rendering`) the engine is asked for one frame
- Sizing the window so that the control the engine draws in has exactly the pixels that were asked for, whatever the frame and the display's scaling take
- Swapping red and blue on the way to the bitmap, because WPF has no R, G, B, A pixel format
- Full screen (a window with no frame, maximized), window placement, the window icon, dropped files and the lock key state
- Sound from WPF's own `MediaPlayer`, as a sound engine (`WpfAudio`, an `IAudioEngine`) for the library's `Sound` extension: the game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would with any engine, and picks WPF with one line, `Sound.InitialiseAudio(WpfAudio.Backend)`. Windows' media pipeline decodes and mixes. `MediaPlayer` plays a file, not memory, so each sound is written to a temporary file, and each playing is a `MediaPlayer` of its own (a loop starts again from `MediaEnded`)
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
