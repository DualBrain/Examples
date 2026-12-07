# SDL2 Backend

Plugs the engine into SDL2, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about SDL2.

**Level:** 301

One class, `BackendSdl2`, is both the platform and the renderer, and it brings its native library with it through the `ppy.SDL2-CS` NuGet package.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. The SDL2 native library comes with the NuGet package, so no separate install is expected.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IWindowControl`, `IWindowPlacement`, `IWindowIcon` and `ILockKeys`, returned from both backend factories
- Creating the window with `SDL_CreateWindow` and draining events with `SDL_PollEvent` in `HandleSystemEvent`
- Showing a frame through an SDL renderer and a streaming texture (`SDL_UpdateTexture`, `SDL_RenderCopy`)
- Full screen toggling, window placement, the window icon and the lock key state
- An `IFrameDriver` (`Sdl2MainThread`) so the game can run where SDL needs the main thread
