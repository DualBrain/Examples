# OpenGL 1.x Backend

Draws each frame with the fixed-function OpenGL 1.x pipeline, the way olcPixelGameEngine does, on the library's own X11 window.

**Level:** 301

The renderer, `Gl1Renderer.vb`, is written once, and `GlContext.vb` holds the small part that differs per window system (GLX here). On Windows the library's own backend is already fixed-function OpenGL, so there is nothing to plug in.

## Run it

```
dotnet run
```

A window shows a spinning wheel of lines and a dot that follows the mouse. Esc quits. On Linux it needs X11 with libGL. On Windows the library's default backend runs instead, and the sample says so if there is no backend to fall back to.

## What it shows

- An `IRenderer` that gets its window from `X11Platform` and creates a GLX context through a small `IGlContext` interface
- Uploading the frame with `glTexImage2D` and `glTexSubImage2D`
- Drawing the frame as a textured quad with `glBegin(GL_QUADS)` inside the view the engine asks for
- Keeping the window-system specific code apart from the renderer
