'$DIALECT PDQ
' P.D.Q. keeps going after an error: ERR says what happened.
DEFINT A-Z
TYPE RegType
  AX AS INTEGER
  BX AS INTEGER
  CX AS INTEGER
  DX AS INTEGER
  BP AS INTEGER
  SI AS INTEGER
  DI AS INTEGER
  Flags AS INTEGER
END TYPE
DIM R AS RegType

R.AX = &H3000
CALL Interrupt(&H21, R, R)
PRINT "DOS version"; R.AX AND 255

R.AX = &H2A00
CALL Interrupt(&H21, R, R)
PRINT "The year is"; R.CX

OPEN "NOSUCH.TXT" FOR INPUT AS #1
PRINT "Opening a missing file: ERR ="; ERR

OPEN "NOTES.TXT" FOR OUTPUT AS #1
PRINT #1, "Written by P.D.Q."
CLOSE #1
PRINT "After a good OPEN and CLOSE: ERR ="; ERR

ERROR 101
PRINT "A number of your own:  ERR ="; ERR
PRINT "ASC of an empty string ="; ASC("")
PRINT #255, "This line goes to DOS standard error."
KILL "NOTES.TXT"
