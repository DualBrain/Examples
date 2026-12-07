# OpenGL 3.3 Backend

Draws each frame with an OpenGL 3.3 core profile renderer (shaders and a vertex array) on the library's own Windows or X11 window.

**Level:** 301

The renderer, `Gl33Renderer.vb`, is a complete, plain copy of the kind the library has built in, without the decals, and is written once. `GlContext.vb` holds the small part that differs per window system: WGL for `WindowsPlatform` and GLX for `X11Platform`.

## Run it

```
dotnet run
```

A window shows a spinning wheel of lines and a dot that follows the mouse. Esc quits. It needs a GPU and driver with OpenGL 3.3 on Windows, or X11 with libGL on Linux. On another system the library's default backend runs instead.

## What it shows

- An `IRenderer` with a core profile context, vertex and fragment shaders and a vertex array
- Loading OpenGL 3.3 functions at run time through the context's `GetProcAddress`
- A small `IGlContext` interface with one implementation per window system (WGL and GLX), so a new system is one more class
- Uploading the frame to a texture and drawing it inside the view the engine asks for
