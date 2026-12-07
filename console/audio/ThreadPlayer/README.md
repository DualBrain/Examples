# Thread Player

A BASIC-style SOUND command that plays tones in the background on a second thread.

**Level:** 301

Windows only: it plays through the Windows WaveOut API (`winmm.dll`).

## Run it

```
dotnet run
```

Type `SOUND 1000, 440` (milliseconds, then hertz) and press Enter to play a tone. You can type the next one while it plays. Type `EXIT` to quit.

## What it shows

- A queue that carries requests from the main thread to a playback thread
- Mixing every tone that is playing into each buffer
- Parsing a small command language from `Console.ReadLine`
