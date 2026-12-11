# OpenTK Backend

Plugs the engine into OpenTK, a .NET wrapper for GLFW and OpenGL, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about OpenTK.

**Level:** 301

One class, `BackendOpenTK`, is both the platform and the renderer. The window is an OpenTK `NativeWindow`; each frame is uploaded to an OpenGL texture and drawn with a small shader. OpenTK comes from the `OpenTK` NuGet package, which carries GLFW.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. GLFW comes with the NuGet package, so no separate install is expected; it needs a graphics driver with OpenGL 3.3.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IFrameDriver`, `IWindowControl`, `IWindowPlacement` and `IWindowIcon`
- OpenTK insisting on the program's main thread, which is what `IFrameDriver` is for: the engine runs the window, its events and the game there, and `RunFrames` is the loop
- Window events (`KeyDown`, `MouseMove`, `Resize`, `FileDrop` and the rest) passed to the engine from `ProcessEvents`
- Showing a frame as an OpenGL 3.3 texture on a rectangle made from the vertex number alone, with nearest neighbor filtering inside the letterbox the engine asks for
- Using OpenTK from Visual Basic: a few names that exist in more than one namespace (`PixelType`, `ContextAPI`) need to be spelled out in full
- No `ILockKeys`: OpenTK cannot say whether Caps Lock or Num Lock is on
- Sound through OpenAL, as a sound engine (`OpenTkAudio`, an `IAudioEngine`) for the library's `Sound` extension: the game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would with any engine, and picks OpenTK with one line, `Sound.InitialiseAudio(OpenTkAudio.Backend)`. A buffer holds the sound and a source is one playing of it, which OpenAL mixes with the others; it plays PCM, so the sounds are 16-bit WAV files
- OpenAL itself is not part of OpenTK or of Windows, and OpenTK looks for `openal32.dll`. The project takes the native library from the `Silk.NET.OpenAL.Soft.Native` package (OpenAL Soft, the free OpenAL) and copies it next to the program under that name (a `libopenal.so.1` on Linux, which has not been tried)
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
