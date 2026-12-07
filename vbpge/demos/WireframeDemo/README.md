# Wireframe Demo

Hierarchical wireframe models with the Wireframe extension: a gear on a base, a two-segment arm hanging off the gear's rim and a small hand at the arm's tip, where every child turns with its parent.

**Level:** 201

## Run it

```
dotnet run
```

Black line drawings turn on a white background: the gear spins, the arm swings and the hand spins at the end of it. Space toggles the node and origin markers.

## What it shows

- Building meshes with `MeshRectangle`, `MeshGear` and `MeshCircle` and giving them to a `Model` with `SetMesh`
- Parenting models with `Attach`, so positions and angles are relative to the parent
- Animating with `SetRotation` and `SetPosition`
- Updating the whole tree from the root with `UpdateInWorld` and a `Matrix2D`
- Drawing a model with `DrawModel`, including its marker flags
