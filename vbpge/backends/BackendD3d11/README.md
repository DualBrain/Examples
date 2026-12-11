# Direct3D 11 Backend

Plugs a Direct3D 11 renderer into the library's own Windows window, drawing each frame as a texture on one triangle.

**Level:** 301

**Runs on:** Windows

The renderer, `D3d11Renderer.vb`, is a complete, plain copy of the kind the library has built in, kept in the sample as a worked example of writing a renderer. Because it compiles into the sample's own namespace, the sample's `D3d11Renderer` is the one it uses.

## Run it

```
dotnet run
```

A window shows a spinning wheel of lines and a dot that follows the mouse, drawn through Direct3D 11. F11 toggles full screen and Esc quits. Windows only: it calls `d3d11.dll` and `d3dcompiler_47.dll` directly through the COM interfaces. On any other system the library's default backend runs instead.

## What it shows

- Writing an `IRenderer` that takes its native window from `WindowsPlatform`
- Creating a device and swap chain, trying the hardware driver first and falling back to the software (WARP) rasterizer
- Compiling the shaders at start up with `d3dcompiler_47.dll`, which ships with Windows
- Uploading the engine's RGBA frame to a texture and drawing it with one triangle inside the view the engine asks for
- Calling the COM interfaces directly, with no wrapper library
