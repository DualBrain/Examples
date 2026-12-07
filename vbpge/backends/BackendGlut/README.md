# GLUT Backend

Plugs the engine into GLUT, which owns the window, the input and the main loop, with the frame drawn by fixed-function OpenGL.

**Level:** 301

GLUT is the platform olcPixelGameEngine uses on macOS. Because GLUT runs the main loop and calls back into the program, the platform implements `IFrameDriver` and the whole game runs on the main thread.

## Run it

```
dotnet run
```

A window shows a spinning wheel of lines and a dot that follows the mouse. Esc quits. It needs GLUT installed: freeglut on Linux, `GLUT.framework` on macOS (the source marks macOS as untested), or `freeglut.dll` beside the program on Windows. Without GLUT the library's default backend runs instead.

## What it shows

- An `IFrameDriver` platform: `RunFrames` calls `glutMainLoop`, and an idle callback calls `runner.Frame()` once per frame
- Window creation, resize, keyboard, special key, mouse, motion and focus input all coming from GLUT callbacks, with `HandleSystemEvent` left empty
- Calling GLUT through `DllImport`, with the library found at run time (`NativeLibraries.vb`)
- Drawing the frame with a fixed-function OpenGL renderer inside the GLUT window
