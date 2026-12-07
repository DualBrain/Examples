# Continuous Tone

Plays a steady 440 Hz tone through the Windows WaveOut API by keeping several buffers in flight, and lists the sound devices.

**Level:** 201

Windows only: it plays through the Windows WaveOut API (`winmm.dll`).

## Run it

```
dotnet run
```

It lists the sound devices, opens the first one and plays the tone until you press a key.

## What it shows

- Listing devices with `waveOutGetNumDevs` and `waveOutGetDevCaps`
- Queuing several buffers so the sound does not break up
- Refilling a buffer as soon as the sound card has finished with it
