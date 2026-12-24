# Welcome to the Model 4

A title screen for the TRS-80 Model 4: a banner in reverse video, four tones from the speaker and a greeting by name.

**Level:** 101

## What it shows
- `PRINT @(row,column)`, which only the Model 4 takes as a row and a column (lines 40-60 and 100).
- `CHR$(16)` and `CHR$(17)` turning reverse video on and off (lines 50 and 150).
- `SOUND tone,duration` playing through the speaker (line 110).
- `WHILE ... WEND` and `LINE INPUT` (lines 80-140).

## What you might learn
- `STRING$(30,131)` builds a bar from one graphics character.
- `READ` and `DATA` keep the notes apart from the code that plays them.

## Try it
- Change the tones in line 160 (0 to 7) to write your own jingle.
- Draw a box around the greeting.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run WELCOME.BAS --dialect TRSDOS6
```
