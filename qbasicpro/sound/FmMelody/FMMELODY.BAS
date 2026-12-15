REM FM melody: the Sound Blaster's FM chip, played note by note with the SBDK's low level driver (SL...).
REM The kit is built into QBasic Pro, so there is nothing to include or link.
DIM ins%(1 TO 128, 1 TO 8)                ' the instrument table: 16 bytes for each of 128 instruments

CALL CTIOADDX(&H220)                        ' the card's base port
IF SBCHKCRD% <= 4 THEN                    ' 4 = a DSP answered; more = the FM chip answered too
  PRINT "No Sound Blaster with an FM chip was found."
  END
END IF

CALL SLINIT                               ' reset the chip and the driver
DEF SEG = VARSEG(ins%(1, 1))
o = VARPTR(ins%(1, 1))
FOR i = 0 TO 15                           ' instrument 0: two operators, a soft organ-like tone
  READ v
  POKE o + i, v
NEXT
DEF SEG
CALL SLINST(ins%(1, 1))                   ' hand the table to the driver
CALL SLPROGRM(0, 0)                       ' channel 0 plays instrument 0

PRINT "Playing a tune on the FM chip..."
DO
  READ note, beats                        ' a MIDI note number (60 = middle C) and its length
  IF note < 0 THEN EXIT DO
  CALL SLNOTEON(0, note, 100)
  t! = TIMER: DO WHILE TIMER - t! < beats * .25: LOOP
  CALL SLNOTEOFF(0, note, 0)
  t! = TIMER: DO WHILE TIMER - t! < .03: LOOP   ' a breath between notes
LOOP

t! = TIMER: DO WHILE TIMER - t! < .5: LOOP      ' let the last note ring out
CALL SLRESET
PRINT "Done."

REM modulator and carrier settings, then the feedback byte
DATA &H21,&H11,&H4C,&H00,&HF1,&HF2,&H63,&H72,0,0,4,0,0,0,0,0

REM C C G G A A G (twinkle, twinkle), F F E E D D C
DATA 60,1, 60,1, 67,1, 67,1, 69,1, 69,1, 67,2
DATA 65,1, 65,1, 64,1, 64,1, 62,1, 62,1, 60,2
DATA -1,0
