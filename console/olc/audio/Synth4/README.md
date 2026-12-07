# Synth4

Adds drum instruments and a sequencer that loops a beat while you play, and reaches the sound card through the Windows WaveOut API.

**Level:** 301

Inspired by javidx9's [Sound Synthesizer, part 4: the WaveOut API and sequencing](https://youtu.be/roRH3PdTajs), which is written in C++. This is the same program in
Visual Basic. Windows only: it plays through the Windows WaveOut API and reads the keyboard with `GetAsyncKeyState`.

![Synth4](Synth4.png)

## Run it

```
dotnet run
```

The keys Z S X C F V G B N J M K and the next three along (comma, period and slash) play the notes of an octave. Press
Escape to quit.

## What it shows

- Calling the WaveOut functions in `winmm.dll` from Visual Basic, with their callback
- A sequencer that plays kick, snare and hi-hat patterns at a tempo
- A longer program built from the earlier parts
