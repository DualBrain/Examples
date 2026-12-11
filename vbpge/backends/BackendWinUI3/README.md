# WinUI 3 Backend

Plugs the engine into an ordinary WinUI 3 window from the Windows App SDK, so a game runs through Windows' own UI framework instead of the library's window code.

**Level:** 301

The engine's screen is a small control, `PixelScreen`, that scales each frame up by whole pixels (nearest neighbor) into a `WriteableBitmap` exactly as big as the picture will be on the display, inside the letterbox the engine asks for. No XAML is used: the window and its controls are created in code. WinUI 3 comes from the `Microsoft.WindowsAppSDK` NuGet package, and the program is unpackaged and self contained, so the Windows App SDK's runtime is copied next to it and nothing has to be installed first. This one is Windows only (Windows 10 version 1809 or later); for WinUI's API on Linux as well, see the Uno Platform backend.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. F11 toggles full screen and Esc quits.

## Native AOT

```
dotnet publish -r win-x64
```

makes a native program (no .NET runtime to start, and a copy of the Windows App SDK runtime beside it). It needs the C++ build tools of Visual Studio, and `vswhere.exe` on the path, which a plain command prompt may lack: use a Developer Command Prompt.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IFrameDriver`, `IWindowControl`, `IWindowPlacement` and `ILockKeys`
- WinUI owning the main thread and its event loop: `RunFrames` calls `Application.Start`, the application makes the window when WinUI calls `OnLaunched` (so `CreateWindowPane` only notes what was asked for), and each time the display is ready (`CompositionTarget.Rendering`) the engine is asked for one frame
- WinUI 3 from Visual Basic without XAML or a package. A WinUI 3 project is normally an MSIX package built from XAML pages, and Visual Basic has no template for it (the XAML compiler makes C# or C++), but the framework does not care: a class that inherits `Application` is the app, and a window with one control is a few lines of code. The project sets `WindowsPackageType` to `None` and `WindowsAppSDKSelfContained` to `true`
- A C# file the Windows App SDK adds to self contained projects, which a Visual Basic project cannot compile: it is turned off in the project file, and `WindowsAppRuntime.vb` does what it did (tell the runtime where the program is, and load its DLL so Windows finds the WinUI classes without them being registered)
- Why the frame is not shown by stretching an `Image`: WinUI smooths what it stretches, which blurs pixel art, and has no setting for nearest neighbor. Scaling the frame to the size it will be shown at leaves nothing for the `Image` to smooth
- A `UserControl` made in code so that something can have the keyboard focus, the pointer events taken from the control that fills the window, and `SizeInt32` and `PointInt32` filled in with `With` since they have no constructor that takes the numbers
- Window placement with `AppWindow`: `ResizeClient` sizes the part inside the frame, `Move` places it, and the presenter gives full screen and a window without its frame
- Keys named as Windows names them (`VirtualKey`), the mouse reported in pixels (WinUI's units are scaled by the display), and the lock keys asked from Windows with `GetKeyState`
- Sound from the Windows App SDK's own `MediaPlayer`, as a sound engine (`WinUiAudio`, an `IAudioEngine`) for the library's `Sound` extension: the game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would with any engine, and picks WinUI with one line, `Sound.InitialiseAudio(WinUiAudio.Backend)`. Windows decodes (WAV, MP3, OGG, FLAC) and mixes. Unlike WPF's player it plays from memory (`MediaSource.CreateFromStream`), so no temporary files are needed, and each playing is a player of its own
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
- Not covered: the window icon (`AppWindow.SetIcon` takes a file), and dropping files on the window is written (`DragOver` and `Drop`) but has not been tried
- Native AOT with WinUI 3 from Visual Basic. AOT cannot look at a class while the program runs, so when WinUI calls into a class of ours that inherits a WinUI class (`OnLaunched` on the application, layout on the screen control) it has to be told ahead of time which WinRT interfaces the class answers to. For C# a source generator writes that; Visual Basic has no source generators, and without it the program builds and then stops before its first window. `WinRtExposed.vb` is that generated code written by hand, which is small: two attributes on the class and a class listing its interfaces (an IID and the address of a function table from the projection). The file says how to work out the list for another base class. Verified with a native build on Windows: the picture, the mouse, the keys, F11, Esc and the sound
