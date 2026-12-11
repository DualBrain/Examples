# Avalonia Backend

Plugs the engine into an ordinary Avalonia window, so a game runs on Windows, Linux or macOS through the Avalonia UI toolkit instead of the library's own window code.

**Level:** 301

The engine's screen is a small control, `PixelScreen`, that copies each frame into a `WriteableBitmap` and draws it with nearest neighbor sampling inside the letterbox the engine asks for. No XAML is used: the window and its one control are created in code.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. It uses the Avalonia packages from NuGet (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`), so it needs a desktop that Avalonia supports (Windows, Linux or macOS).

## What it shows

- One class that implements `IPlatform`, `IRenderer`, `IFrameDriver`, `IWindowControl`, `IWindowPlacement`, `IWindowIcon` and `ILockKeys`
- Avalonia owning the main thread: `RunFrames` runs Avalonia's loop and calls `runner.Frame()` once for each displayed frame
- Creating the window and a custom control in code, and copying each frame into a `WriteableBitmap` in `DisplayFrame`
- Converting between Avalonia's device independent units and the engine's pixels using the display scaling
- Translating Avalonia keys to engine keys, and reading the lock keys from the system in `LockKeys.vb`
- No sound demo: Avalonia is a UI toolkit and has no audio API. The library's own `Sound` extension works with this backend as with any other, through its software mixer
