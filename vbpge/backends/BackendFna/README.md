# FNA Backend

Plugs the engine into FNA, a free reimplementation of Microsoft's XNA Framework, so a game that already knows `Game`, `SpriteBatch` and `Keyboard` can host the engine's screen.

**Level:** 301

One class, `BackendFna`, is both the platform and the renderer. FNA's own game loop is not used: the backend makes a `Game` and steps it one frame at a time with `RunOneFrame` from the engine's loop, and draws the engine's screen as a texture with a `SpriteBatch`. FNA comes from the `FNA.NET` NuGet package, a build of FNA that carries its native libraries (SDL3, FNA3D, FAudio).

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. The native libraries come with the NuGet package, so no separate install is expected. Note that `FNA.NET` is a community build of FNA, not the project's own release, which is distributed as source.

## What it shows

- One class implementing `IPlatform`, `IRenderer` and `IWindowControl`, returned from both backend factories
- Stepping a `Game` by hand: a step with nothing drawn only lets FNA look at its events, and a step that draws is what shows the frame (`BeginDraw` returns False for the others)
- Reading the keyboard and mouse from XNA's `Keyboard.GetState` and `Mouse.GetState` and telling the engine what changed since the last frame
- Showing a frame as a `Texture2D` drawn by a `SpriteBatch` with point sampling inside the letterbox the engine asks for
- Following a resized window by changing the back buffer's size when `ClientSizeChanged` says so
- Leaving out what FNA's public interface does not offer: window placement, a window icon, dropped files and the lock key state
- An `IFrameDriver` (`FnaMainThread`) so the game can run where SDL needs the main thread (macOS, which has not been tried)
- Sound from FNA's own audio, as a sound engine (`FnaAudio`, an `IAudioEngine`) for the library's `Sound` extension: the game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would with any engine, and picks FNA with one line, `Sound.InitialiseAudio(FnaAudio.Backend)`. XNA's `SoundEffect` loads a WAV file and `SoundEffectInstance` is one playing of it (FAudio mixes them), so playing a sound again is another instance. XNA's `Song` is the route to MP3 and OGG, which this sample leaves out
- A window that FNA's own loop would show and this backend's hand stepping does not: `SDL_ShowWindow` is called once after the first step
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
