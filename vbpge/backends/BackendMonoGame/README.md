# MonoGame Backend

Plugs the engine into MonoGame, a free implementation of Microsoft's XNA Framework, so a game that already knows `Game`, `SpriteBatch` and `Keyboard` can host the engine's screen.

**Level:** 301

One class, `BackendMonoGame`, is both the platform and the renderer. MonoGame runs its own game loop, and the engine is asked for one frame each time MonoGame updates the game; MonoGame's draw that follows shows it as a texture with a `SpriteBatch`. MonoGame comes from the `MonoGame.Framework.DesktopGL` NuGet package (MonoGame on SDL and OpenGL), which carries its native libraries.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. The native libraries come with the NuGet package, so no separate install is expected. Drop a file on the window and the engine reports it.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IFrameDriver`, `IWindowControl`, `IWindowPlacement` and `ILockKeys`
- MonoGame owning the loop, and `IFrameDriver` making that work: `RunFrames` calls `Game.Run`, the game's `Update` asks the engine for a frame and its `Draw` shows it (MonoGame only looks at its window's events inside its own loop)
- Reading the keyboard and mouse from XNA's `Keyboard.GetState` and `Mouse.GetState` and telling the engine what changed since the last frame
- Showing a frame as a `Texture2D` drawn by a `SpriteBatch` with point sampling inside the letterbox the engine asks for
- Following a resized window by changing the back buffer's size when `ClientSizeChanged` says so
- Full screen, window placement and the frame, dropped files (`Window.FileDrop`) and the lock key state (`KeyboardState.CapsLock` and `NumLock`)
- Sound from MonoGame's own audio, as a sound engine (`MonoGameAudio`, an `IAudioEngine`) for the library's `Sound` extension: the game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would with any engine, and picks MonoGame with one line, `Sound.InitialiseAudio(MonoGameAudio.Backend)`. XNA's `SoundEffect` loads a WAV file and `SoundEffectInstance` is one playing of it (OpenAL mixes them), so playing a sound again is another instance
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
