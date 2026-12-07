# Shader Demo

Pixel shaders with the Shade extension: a picture is run through an effect on the graphics card and the result is drawn next to the original.

**Level:** 301

Shaders are written in GLSL, so this demo needs the OpenGL 3.3 backend and asks for it. If the system does not have that backend, the program prints a message and exits.

## Run it

```
dotnet run
```

Two pictures appear: the original, which is made in code from color ramps and circles, and the result of the current effect. Press Space to go to the next effect (normal, Grey scale, box blur, threshold, scanlines and Sobel edges). Up and Down change the effect's setting: the blur reach, the threshold or the scanline density.

## What it shows

- Selecting the OpenGL 3.3 backend with `Backend.Find("gl33")` before `Construct`
- Making effects with `Shade.MakeEffect` from the built-in `Fx` shaders and checking them with `IsOK` and `GetStatus`
- Setting shader uniforms with `SetUniform` while the program runs
- A render pass: `SetSourceDecal`, `SetTargetDecal`, `Start`, `DrawQuad` and `End`
- Drawing the source and the result as ordinary decals with `DrawDecal` and `DrawStringDecal`
