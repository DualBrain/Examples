# Hardware 3D Demo

Three textured cubes turn at different distances, drawn with a perspective projection, a depth buffer and face culling.

**Level:** 301

The 3D meshes are queued like decals and drawn at the end of the frame, on the GPU where the renderer can and in software everywhere else. The matrices are written out by hand as 16 numbers, column by column, as OpenGL takes them.

## Run it

```
dotnet run
```

Space pauses the spin, C cycles culling (none, clockwise, counterclockwise), D turns the depth test on or off, W turns the wire frame on or off and Escape quits. With culling on you can no longer see the inside of the cubes, and with the depth test off the cubes are drawn in the order they were queued.

## What it shows

- `SetProjection3D` with a perspective matrix, plus `DepthTest3D` and `CullMode3D`
- `DrawMesh3D` with a model view matrix, a texture decal, a fan of `GPUVertex` values and a tint on each face
- `DrawLine3D` for a floor grid and `DrawBox3D` for a box around the middle cube
- `SetDecalMode(DecalMode.Wireframe)` for the wire frame view
- Small matrix helpers (translate, rotate, multiply) written in the sample, and a checkerboard texture drawn in code
