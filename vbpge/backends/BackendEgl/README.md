# EGL Backend

Draws the engine's frame with OpenGL ES 2 through EGL, the graphics API of the Raspberry Pi, Android and embedded Linux.

**Level:** 301

An `EglContext` takes the native window from the library's `X11Platform` (Linux) or `WindowsPlatform` (Windows), so the same renderer, `Gles2Renderer`, serves both.

## Run it

```
dotnet run
```

A window shows a spinning wheel of lines and a dot that follows the mouse, with the name of the running backend. Esc quits. On Linux it needs EGL (Mesa has it) and an X11 window; on Windows it needs ANGLE's `libEGL.dll` and `libGLESv2.dll` beside the program. If EGL is not found, the library's default backend runs instead.

## What it shows

- An `IRenderer` that creates an EGL display, surface and OpenGL ES 2 context for a window it was given by a platform
- A vertex and fragment shader compiled at start up, drawing the frame as a texture on one quad
- Finding the EGL and GLES libraries at run time (`NativeLibraries.vb`) and falling back when they are missing
- Reusing a built-in platform with a custom renderer through `New Backend(name, platformFactory, rendererFactory)`
