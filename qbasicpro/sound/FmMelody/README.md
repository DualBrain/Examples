# FM Melody

Plays a short tune on the Sound Blaster's FM chip, one note at a time, with the low level driver of the Sound Blaster Developer Kit (SBDK), which QBasic Pro has built in.

**Level:** 201

## What it shows

- Finding the card: `CALL CTIOADDX(&H220)` sets its base port and `SBCHKCRD%` says what answered there (a value above 4 means the FM chip is present).
- The instrument table: 16 bytes for each of 128 instruments, filled with `POKE` into an integer array and handed to the driver with `SLINST`.
- `SLPROGRM` picks the instrument a channel plays, `SLNOTEON` and `SLNOTEOFF` start and stop a note (a MIDI note number, so 60 is middle C), and `SLRESET` silences the chip at the end.
- Timing a note with a `TIMER` loop, with the melody kept in `DATA` lines.
- Nothing to include or link: in QBasic Pro the kit is part of the language, and a program that never calls it carries none of it.

## Try it

- Change the tune: the first number of each pair is the note and the second its length in quarter seconds.
- Play two notes at once, one on channel 0 and one on channel 1 (give channel 1 the same instrument with `SLPROGRM(1, 0)`).
- Change the sixteen instrument bytes and listen to what each one does to the sound.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run FMMELODY.BAS
```
