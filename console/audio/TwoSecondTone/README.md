# Two Second Tone

Plays a 440 Hz tone for two seconds through the Windows WaveOut API.

**Level:** 201

The smallest complete use of WaveOut: describe the sound format, fill one buffer with a sine wave, hand it to the sound card and wait until it is done. Windows only: it plays through the Windows WaveOut API (`winmm.dll`).

## Run it

```
dotnet run
```

It prints each step and the result of each WaveOut call, then plays the tone for two seconds.

## What it shows

- Declaring `winmm.dll` functions with `DllImport` and the structures they take (`WAVEFORMATEX`, `WAVEHDR`)
- Filling a byte buffer with a sine wave and pinning it so the sound card can read it
- The order of the WaveOut calls: open, prepare, write, wait, unprepare and close
