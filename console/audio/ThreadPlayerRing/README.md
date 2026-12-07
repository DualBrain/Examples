# Thread Player Ring

The background SOUND player again, with a ring of buffers that the sound card hands back through a callback.

**Level:** 301

Windows only: it plays through the Windows WaveOut API (`winmm.dll`).

## Run it

```
dotnet run
```

Type `SOUND 1000, 440` (milliseconds, then hertz) and press Enter to play a tone. Tones typed while others play are mixed. Type `EXIT` to quit.

## What it shows

- A set of buffers reused in turn, with an event that wakes the playback thread when one is free
- A WaveOut callback written as a Visual Basic delegate
- The same command parsing as Thread Player, so the two can be compared
