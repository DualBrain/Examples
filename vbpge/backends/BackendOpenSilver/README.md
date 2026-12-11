# OpenSilver Backend

Plugs the engine into OpenSilver, which runs Silverlight and WPF style applications in a web browser on .NET's WebAssembly runtime, so the engine's screen becomes a piece of an OpenSilver page.

**Level:** 401

The library has a browser backend of its own that draws on a plain `<canvas>`; this one is for programs that are OpenSilver applications, with the engine's screen next to ordinary controls. The OpenSilver application is this project (no XAML: the page is made in code); the project in the `Browser` folder is the page that starts it, which is OpenSilver's own template for a browser host (written in C# there) turned into Visual Basic, so the whole sample is Visual Basic.

## Run it

```
dotnet run --project Browser
```

This starts a small web server (at http://localhost:5187) and opens the page in a browser. The page shows a loading bar while the runtime downloads, then a small demo: move the mouse, hold a key, turn the wheel. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. Click the page once so that it has the keyboard, which a page only starts sound after. It needs a web browser with WebAssembly support; there is no desktop version.

## What it shows

- An OpenSilver application written in Visual Basic, with the engine as one `Page` (`PixelScreen`) that takes the keyboard and mouse
- A platform that cannot block, as a browser requires: `Start` returns at once and each time the browser is ready to draw (`CompositionTarget.Rendering`) the engine is asked for one frame (`IFrameCallbackDriver`)
- Why the frame is not shown in an `Image` with a `WriteableBitmap`: that makes a new picture file sixty times a second, and the browser never finishes loading one before the next arrives. The frame goes to an HTML canvas behind OpenSilver's transparent page instead (`wwwroot/os-pixels.js`)
- Calling JavaScript with an array of bytes from Visual Basic by hand (`JSFunctionBinding`), the way the library's own browser backend does, since Visual Basic has no source generators for `[JSImport]`
- The browser host in Visual Basic: a router component written out by hand (a Razor file is what C# projects get, and Visual Basic has none), a page that starts the application, and a `Main` that starts the host and returns, since Visual Basic has no async `Main`
- Keyboard and mouse events from OpenSilver's controls, with the keys named as WPF names them
- Leaving out what a web page cannot do: window placement, a window icon and the lock key state
- Sound from Web Audio, as a sound engine (`OpenSilverAudio`, an `IAudioEngine`) for the library's `Sound` extension: OpenSilver has no audio of its own for a game, so the engine calls the page (`os-audio.js`) the same hand-bound way as the picture, and the browser decodes and mixes. The game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would with any engine, and picks it with `Sound.InitialiseAudio(OpenSilverAudio.Backend)`. The browser decodes in the background, so a sound played in the first moments may not be ready, and one it cannot decode is only reported in the page's console
- Giving the page the keyboard: a page takes the focus only once it is on the screen (`Focus` returns False before that), so it asks when it has loaded, and again at every click
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
