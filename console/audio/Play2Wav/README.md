# Play to WAV

Turns GW-BASIC PLAY strings into a WAV file, with three voices, volume, tempo and a choice of waveform.

**Level:** 301

It runs on any system, because it writes a file instead of using a sound device.

## Run it

```
dotnet run
```

It renders a tune and writes it to `play_output.wav` in the current folder. Open the file in any audio player. Edit the strings in `Main` to hear your own.

## What it shows

- A parser for the PLAY music language: notes, octaves, lengths, dots, rests, tempo and volume
- Generating square and sine waves and mixing three voices into one stream of samples
- Writing a WAV file by hand: the header and the 16-bit samples
