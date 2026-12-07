# Synth1

Plays a single sine wave at the pitch of the key you press, with no envelope and no polyphony.

**Level:** 101

Inspired by javidx9's [Sound Synthesizer, part 1: waveforms](https://youtu.be/tgamhuQnOkM), which is written in C++. This is the same program in
Visual Basic. Windows only: it plays through the Windows WaveOut API and reads the keyboard with `GetAsyncKeyState`.

![Synth1](Synth1.png)

## Run it

```
dotnet run
```

The keys Z S X C F V G B N J M K and the next three along (comma, period and slash) play the notes of an octave. Press
Escape to quit.

## What it shows

- Generating a sound wave as a function of time, from the pitch of a key
- Turning key numbers into frequencies with the twelfth root of 2
- Feeding generated samples to the sound card with the `olcNoiseMaker` helper class
