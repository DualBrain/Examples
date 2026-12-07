# Embedding Lua

Runs a Lua script from a Visual Basic program: reads values the script sets, calls a Lua function and lets the script
call back into Visual Basic.

**Level:** 201

Inspired by javidx9's [Embedding Lua in C++ #1](https://youtu.be/4l5HdmPoynw). It uses the
[NLua](https://www.nuget.org/packages/NLua) package instead of the raw Lua C library, so the approach differs from the
video, but the results are the same.

## Run it

```
dotnet run
```

The script is `VideoExample.lua`, which is copied next to the program when it is built. Edit the script and run again to
see what changes.

## What it shows

- Loading and running a Lua script with `Lua.DoFile`
- Reading Lua globals and tables into a Visual Basic structure
- Calling a Lua function from Visual Basic and getting its result
- Registering a Visual Basic method so the script can call it
