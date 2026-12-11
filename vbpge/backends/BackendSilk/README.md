# Silk.NET Backend

Plugs the engine into Silk.NET, which creates the window, delivers the input and gives access to OpenGL, so the library itself knows nothing about Silk.NET.

**Level:** 301

One class, `BackendSilk`, is both the platform and the renderer. The window comes from `Silk.NET.Windowing`, the keyboard and mouse from `Silk.NET.Input`, and each frame is uploaded to an OpenGL texture through `Silk.NET.OpenGL` and drawn with a small shader. All three are NuGet packages, with GLFW underneath.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. GLFW comes with the NuGet packages, so no separate install is expected; it needs a graphics driver with OpenGL 3.3.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IWindowControl` and `IWindowPlacement`, returned from both backend factories
- A Silk.NET window made with `Window.Create`, its events handled from `DoEvents`, and keyboard and mouse events from an input context made from the window (`CreateInput`)
- Showing a frame as an OpenGL 3.3 texture on a rectangle made from the vertex number alone, with nearest neighbor filtering inside the letterbox the engine asks for
- Using Silk.NET from Visual Basic: it passes pixel data as `ref` arguments, which Visual Basic can use, and `TexParameter` cannot be called at all (Visual Basic cannot choose between it and its pointer overloads), so `TexParameterI` does that job
- No `ILockKeys` or `IWindowIcon`: Silk.NET cannot say whether Caps Lock or Num Lock is on, and its window icon call takes a span that Visual Basic cannot pass
- An `IFrameDriver` (`SilkMainThread`) so the game can run where the window must be on the main thread (macOS, which has not been tried)
- No sound demo: Silk.NET's audio (`Silk.NET.OpenAL`) is written with pointers (`Device*`, `Context*`), which Visual Basic cannot call (it refuses them with BC30657, "a return type that is not supported"). The library's own `Sound` extension works with this backend as with any other, through its software mixer
