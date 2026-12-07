# Synth2

Adds a choice of waveforms (sine, square, triangle, two kinds of saw and noise) and an ADSR envelope, so a note swells and fades like an instrument.

**Level:** 201

Inspired by javidx9's [Sound Synthesizer, part 2: oscillators and envelopes](https://youtu.be/OSCzKOqtgcA), which is written in C++. This is the same program in
Visual Basic. Windows only: it plays through the Windows WaveOut API and reads the keyboard with `GetAsyncKeyState`.

![Synth2](Synth2.png)

## Run it

```
dotnet run
```

The keys Z S X C F V G B N J M K and the next three along (comma, period and slash) play the notes of an octave. Press
Escape to quit.

## What it shows

- Oscillator functions for several waveforms
- An attack, decay, sustain and release envelope
- Combining an oscillator with an envelope to make a note
