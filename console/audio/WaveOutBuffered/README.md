# Wave Out Buffered

A one-octave keyboard played through WaveOut, with the sound generated a buffer at a time.

**Level:** 301

Windows only: it plays through the Windows WaveOut API (`winmm.dll`).

## Run it

```
dotnet run
```

Hold the keys Z S X C F V G B N J M K, and the next three along (comma, period and slash), to play the notes of an octave. Press Escape to stop.

## What it shows

- Generating a sine wave of changing pitch in small buffers so a key press is heard at once
- Keeping buffers queued with a WaveOut callback
- Reading the keyboard with `GetAsyncKeyState`
