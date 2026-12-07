# Synth3

Turns the oscillators into instruments (a bell and a harmonica) and plays several notes at once.

**Level:** 201

Inspired by javidx9's [Sound Synthesizer, part 3: instruments and polyphony](https://youtu.be/kDuvruJTjOs), which is written in C++. This is the same program in
Visual Basic. Windows only: it plays through the Windows WaveOut API and reads the keyboard with `GetAsyncKeyState`.

![Synth3](Synth3.png)

## Run it

```
dotnet run
```

The keys Z S X C F V G B N J M K and the next three along (comma, period and slash) play the notes of an octave. Press
Escape to quit.

## What it shows

- A class per instrument, each with its own sound and envelope
- Keeping a list of the notes that are playing and mixing them
- Removing finished notes from the list
