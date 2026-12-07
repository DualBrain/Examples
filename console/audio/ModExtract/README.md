# Mod Extract

Pulls the instrument samples out of Amiga tracker (`.mod`) music files and saves each one as a WAV file.

**Level:** 201

It runs on any system.

## Run it

```
dotnet run -- path\to\folder-of-mod-files
```

Give it a folder that holds `.mod` files. For each file it makes `samples/<module name>/` next to the program and writes one WAV file per instrument.

## What it shows

- Reading a binary file format into structures with `StructLayout`
- Turning a structure into bytes with `Marshal`
- Building a WAV header and writing the file
