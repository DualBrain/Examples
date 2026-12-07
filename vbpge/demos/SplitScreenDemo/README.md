# Split Screen Demo

Manual rendering: the program draws the frame itself, in pieces, to show two views of the same turning cube side by side, one from the front and one from the top.

**Level:** 301

It needs a renderer that can be driven by hand: Direct3D 11, OpenGL 3.3 or OpenGL 1.x. On any other renderer the engine draws the frame as usual, so you would see the cube from the front only, without the split.

## Run it

```
dotnet run
```

A colored cube spins in the left half of the window (labeled "Front") and the same cube is seen from above in the right half (labeled "Top"). Space pauses the spin and Escape quits.

## What it shows

- Turning on `ManualRendering` and flushing each layer yourself with `DrawLayer` and `FlushLayerGPUTasks`
- Drawing into a rectangle of the window with `SetRenderViewport`, each with its own projection
- 3D meshes drawn with `DrawMesh3D`, `GPUVertex`, `SetProjection3D` and `CullMode3D`, using hand-written 4 by 4 matrices
- Labels drawn as decals over each view with `DrawStringDecal` and `FlushLayerDecals`
