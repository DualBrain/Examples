# Window Icon

Changes the program's window icon while it runs, using one call, `SetWindowIcon`, with a sprite drawn in code, a clock redrawn every second, or an image file.

**Level:** 101

The icon appears in the title bar and task bar on Windows and Linux and as the tab icon in a web page; how and whether it is shown is up to the backend. The icon of the executable in the file explorer is a different thing, set when the program is built with the `ApplicationIcon` property in the project file.

## Run it

```
dotnet run
```

Press 1 for the engine's own icon, 2 for a face drawn in code, or 3 for a clock that is drawn again every second. Press 4 to use an image file, which only works when one is named on the command line (`dotnet run -- icon.png`). A preview of the current icon is drawn in the window on a checker pattern so that its transparency shows. Look at the title bar, the task bar or the browser tab to see the real icon.

There is also a Web folder that runs the same program in a browser: run `dotnet run` in it.

## What it shows

- `SetWindowIcon(sprite)` to change the icon at any time, and `SetWindowIcon(Nothing)` to go back to the engine's own
- Drawing a sprite in code by setting it as the draw target with `SetDrawTarget` and using `FillCircle`, `DrawCircle` and `DrawLine`
- Transparent pixels in an icon, using an alpha of 0
- Loading a sprite from an image file given as a command line argument
- Rendering the engine's own icon with `EngineIcon.Render`
