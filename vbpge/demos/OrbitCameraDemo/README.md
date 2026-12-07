# Orbit Camera Demo

A grid of textured cubes seen through an orbit camera or a first person camera, with the cube and the floor point under the mouse found by sending a ray through the screen.

**Level:** 301

Each face of a cube takes its picture from one cross shaped texture, made in the program, so you can tell which face is which. The sample uses the Hardware3D helpers (a port of olcUTIL_Hardware3D).

## Run it

```
dotnet run
```

In the orbit view, drag with the left button to turn around the middle, drag with the right button to slide the view, and use the wheel to zoom. Tab switches to the first person camera, where W, A, S and D walk and Q and E (or Left and Right) turn. C cycles culling (none, counterclockwise, clockwise) and Escape quits. The cube under the mouse is lit up, and a yellow marker shows the point of the floor under the mouse.

## What it shows

- `Camera3DOrbit` (`Spin`, `Pan`, `Zoom`) and `Camera3DSimpleFPS` (`Forwards`, `StrafeLeft`, `TurnLeft` and so on), and switching between them
- Picking: `ScreenRay`, `RayVsMesh` and `RayVsPlane`
- `Mat4` view and projection matrices passed to `SetProjection3D` and `DrawMesh3D`, with a mesh from `CreateSanityCube`
- Depth testing and face culling (`CullMode3D`)
- `DrawLine3D` for a floor grid and `DrawBox3D` for the floor marker
