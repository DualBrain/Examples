# Raylib Backend

Plugs the engine into Raylib, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about Raylib.

**Level:** 301

One class, `BackendRaylib`, is both the platform and the renderer, and it brings its native library with it through the `Raylib-cs` NuGet package. Raylib has no events to subscribe to, so the platform looks at the keyboard, mouse and window once a frame and tells the engine what changed.

## Run it

```
dotnet run
```

A window opens with a small demo: move the mouse, hold the left button to paint, hold the right button to erase, turn the wheel, and watch the keys you hold listed at the bottom. F11 toggles full screen and Esc quits. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. The Raylib native library comes with the NuGet package, so no separate install is expected.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IWindowControl`, `IWindowPlacement` and `IWindowIcon`, returned from both backend factories
- Creating the window with `InitWindow` and finding what changed since the last frame (keys, buttons, wheel, size, focus, dropped files) in `HandleSystemEvent`, since Raylib reports no events
- Showing a frame through a Raylib texture (`UpdateTexture`, `DrawTexturePro`) with point filtering, so the pixels stay square
- Using Raylib-cs from Visual Basic: its overloads that take strings and arrays, an alias for its `Color` (the engine has one too), and a small helper for its `CBool` type, which Visual Basic will not use in a condition on its own
- No `ILockKeys`: Raylib cannot say whether Caps Lock or Num Lock is on
- An `IFrameDriver` (`RaylibMainThread`) so the game can run where the window must be on the main thread (macOS, which has not been tried)
- Sound from Raylib's own audio module, as a sound engine (`RaylibAudio`, an `IAudioEngine`) for the library's `Sound` extension: the game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would with any engine, and picks Raylib with one line, `Sound.InitialiseAudio(RaylibAudio.Backend)`. Raylib decodes (WAV, OGG, MP3, FLAC and tracker files) and mixes
- Raylib plays a `Sound` one at a time and has no looping for it, so a sound that plays again gets another voice (`LoadSoundAlias`), and a thread of the engine feeds the music streams and starts the looping sounds again. A long sound is played from a temporary file, which Raylib keeps reading as it plays
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
