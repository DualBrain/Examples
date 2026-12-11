# Browser Backend

Runs the engine in a web page on .NET's WebAssembly runtime, with the window being a `<canvas>` and the frame drawn by the library's built-in browser backend.

**Level:** 301

The browser backend itself is part of the library; this project is the page around it (`wwwroot` holds `index.html`, `main.js` and a copy of the library's `pge.js`) plus a small game that knows nothing about browsers. The project uses the `Microsoft.NET.Sdk.WebAssembly` SDK, not Blazor and not Emscripten.

## Run it

```
dotnet run
```

This project has a `wwwroot` folder and only runs in a browser: `dotnet run` starts a small web server and opens the page, because browsers will not load the runtime's files from `file://`. The page shows a splash screen while the runtime downloads, then a spinning wheel, a dot that follows the mouse, red, green and blue squares, and the sizes of the screen, the window and the display. Keys 1 to 8 (or a click) play the notes of a scale, and M starts and stops a looping tune. Esc stops the game. It needs a web browser with WebAssembly support; there is no desktop fallback.

## What it shows

- A game that is the same code as on the desktop, with only the project type and the page being specific to the web
- A platform that cannot block: `Start` returns at once and the browser calls the game back for every frame (`IFrameCallbackDriver`)
- The page's `wwwroot` files: the canvas, the splash screen, and `pge.js`, which queues keyboard, mouse and focus events so the game collects them once per frame
- Reading the screen, window and display sizes and the mouse position inside the page
- Sound in a page: the library plays it through Web Audio, and nothing in the game is specific to the browser. Its software mixer makes the sound, the page plays what it makes, and the library's frame loop calls `Sound.Pump` once per frame to keep it fed. A page only starts sound after a click or a key press
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
