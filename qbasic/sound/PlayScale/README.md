# Play a Scale

Plays a C major scale with PLAY, using its tempo, octave and note-length commands.

**Level:** 101

## What it shows

- `PLAY` takes a string of music commands: `C D E F G A B` are the notes.
- `T120` sets the tempo in quarter notes a minute, `O3` the octave and `L8` the note length (8 means an eighth note).
- `O4 C` moves up an octave for the last note.

## Try it

- Change the tempo to `T200` or the length to `L4`.
- Play it backward: `B A G F E D C`.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run PLAYSCAL.BAS
```
