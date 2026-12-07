# Headless Backend

A backend with no window and no display at all: it feeds a tiny game scripted key presses and prints the frame it drew as text.

**Level:** 201

It is the smallest thing that satisfies `IPlatform` and `IRenderer`, and a template for writing your own. It also shows how to test a game without a window.

## Run it

```
dotnet run
```

The console shows how many frames the engine ran, the last frame drawn as rows of `#` and `.`, and where the square ended up compared with the expected position. A console is all it needs: no window system, graphics or extra library, so it runs on a server or in a test.

## What it shows

- A minimal `IPlatform` whose `HandleSystemEvent` runs a script once per frame and reports input through `IEngineHost.UpdateKey` and `Terminate`
- A minimal `IRenderer` whose `DisplayFrame` keeps a copy of the engine's frame
- Passing the two parts to `New Backend(name, platformFactory, rendererFactory)`
- Reading the final frame's pixels back to check what the game drew
