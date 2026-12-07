# Path Finding A*

Draw walls with the mouse and watch the A* algorithm find the shortest path between a start and an end node on a 16 by 16 grid.

**Level:** 201

Inspired by javidx9's [Path Planning - A* (A-Star)](https://youtu.be/icZj67PTFhc), which is written in C++. This is the same program in Visual Basic.

## Run it

```
dotnet run
```

A grid of nodes is drawn with the connections between them, including the diagonals. Click a node to toggle it as an obstacle. Shift-click places the green start node and Ctrl-click places the red end node. The path is solved again after every click and drawn as a yellow line, and visited nodes are shaded.

## What it shows

- A graph of `Node` objects, each with a list of neighbors, built on a regular grid
- The A* search: a local goal, a global goal using a distance heuristic, and a list of nodes still to test
- Following the `Parent` links back from the end node to the start to build the path
- Converting the mouse position to a node with integer division
- Drawing the nodes and connections with the older console-style fill and line calls of the engine
