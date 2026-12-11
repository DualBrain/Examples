# GDI Backend

Plugs a plain Windows GDI renderer into the library's own Windows window, with no OpenGL and no graphics library of any kind.

**Level:** 301

**Runs on:** Windows

The renderer, `GdiRenderer.vb`, is a complete, plain copy of the kind the library has built in, kept in the sample as a worked example of writing a renderer. It is probably the shortest one to read.

## Run it

```
dotnet run
```

A window shows a spinning wheel of lines and a dot that follows the mouse. F11 toggles full screen and Esc quits. Windows only: it calls the Win32 GDI function `StretchDIBits`. On any other system the library's default backend runs instead (on Linux, X11 with XRender).

## What it shows

- The smallest practical `IRenderer`: `CreateDevice`, `DisplayFrame`, `ClearBuffer` and `DestroyDevice`
- Getting the window's device context from `WindowsPlatform`
- Copying the engine's RGBA frame to the window with `StretchDIBits`, scaled into the view the engine asks for
- Choosing a backend by combining a built-in platform with your own renderer
