# Wave Out File

Plays a WAV file through the Windows WaveOut API, reading the format from the file header.

**Level:** 301

Windows only: it plays through the Windows WaveOut API (`winmm.dll`).

## Run it

```
dotnet run -- path\to\file.wav
```

Give it the path of a 16-bit PCM WAV file. It reads the format from the header, plays the whole file and waits for the sound card to finish.

## What it shows

- Reading the fields of a WAV header with `BitConverter`
- Opening WaveOut with a callback function
- Waiting for the playback-finished flag before closing the device
