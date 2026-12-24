# Color Bars

Paints a bar in each of the Commodore 64's colors, then plays a scale on the SID chip while the border changes.

**Level:** 101

## What it shows
- `POKE 53280` and `POKE 53281` setting the border and background colors (lines 10 and 150).
- Writing straight into screen memory at 1024 and color memory at 55296 (line 50).
- `CHR$` control codes: clear, home, reverse on and off, cursor down, color (lines 10, 80, 200 and 210).
- Setting up the SID's volume, envelope, frequency and gate (lines 90-180).

## What you might learn
- BASIC on the C64 has no graphics or sound words; `POKE` reaches the chips directly.
- Character 160 is a reverse space, a solid cell.

## Try it
- Change the wave in line 140 from 17 (triangle) to 33 (sawtooth), and 16 in line 170 to 32.
- Draw the bars upright.

## Run it

This is Commodore BASIC, which QBasic Pro does not run. Type it into a C64, or use the [VICE](https://vice-emu.sourceforge.io/) tools. `petcat` reads lowercase source, so save a lowercased copy of the listing as `colorbar.txt`, make a program file from it and start that with `x64sc`:

```
petcat -w2 -o colorbar.prg -- colorbar.txt
```

```
x64sc colorbar.prg
```
