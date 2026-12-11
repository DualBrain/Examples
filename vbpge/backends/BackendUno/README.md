# Uno Platform Backend

Plugs the engine into an ordinary Uno Platform window, so a game runs on Windows or Linux through WinUI's API instead of the library's own window code.

**Level:** 301

The engine's screen is a small control, `PixelScreen`, that copies each frame into a SkiaSharp bitmap and draws it with nearest neighbor sampling inside the letterbox the engine asks for. No XAML is used: the window and its controls are created in code. Uno Platform comes from the `Uno.WinUI` NuGet package, with a runtime package for each operating system (`Uno.WinUI.Runtime.Skia.Win32` and `Uno.WinUI.Runtime.Skia.X11`) and `Uno.WinUI.Graphics2DSK` for the SkiaSharp control.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. It has been run on Windows; the Linux (X11) host is in the code but has not been tried.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IFrameDriver`, `IWindowControl`, `IWindowPlacement` and `ILockKeys`
- Uno owning the main thread and its event loop: `RunFrames` starts Uno's host, the application makes the window when Uno calls `OnLaunched` (so `CreateWindowPane` only notes what was asked for), and each time the display is ready (`CompositionTarget.Rendering`) the engine is asked for one frame
- Why the frame is not shown in an `Image`: WinUI smooths what it stretches, which blurs pixel art. `SKCanvasElement` is drawn by a SkiaSharp canvas instead, where the sampling is a choice
- Using Uno from Visual Basic: no XAML, a `UserControl` made in code so that something can have the keyboard focus, the pointer events taken from the control that fills the window, and `SizeInt32` and `PointInt32` filled in with `With` since they have no constructor that takes the numbers
- Window placement: `AppWindow.ResizeClient` does nothing in Uno's Win32 window yet, so the client area is sized by resizing the window by the width of its frame
- Keys named as Windows names them (`VirtualKey`), the mouse reported in pixels (WinUI's units are scaled by the display), and the lock keys asked from the system
- Not covered: the window icon (WinUI's `AppWindow.SetIcon` takes a file), and dropping files on the window is written (`DragOver` and `Drop`) but has not been tried
- No sound demo: Uno Platform is a UI toolkit, and nothing in it is made for the short sounds of a game. The library's own `Sound` extension works with this backend as with any other, through its software mixer
