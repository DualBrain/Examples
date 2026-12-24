PALETTE 0,0,0,.3
PALETTE 1,1,1,1
PALETTE 2,1,.6,0
PALETTE 3,.2,.8,.4
CLS

FOR i=1 TO 6
  CALL Diamond(i*80+10,100,34,2+(i MOD 2))
NEXT

FOR r=10 TO 40 STEP 10
  CIRCLE (290,45),r,1
NEXT
PAINT (290,45),3,1

LINE (20,145)-(600,165),2,bf
LOCATE 2,3
COLOR 1
PRINT "Amiga BASIC shapes"
LOCATE 22,3
PRINT "Press any key"

Waiting:
  IF INKEY$="" THEN Waiting
END

SUB Diamond(x,y,s,c) STATIC
  COLOR c
  AREA (x,y-s)
  AREA (x+s,y)
  AREA (x,y+s)
  AREA (x-s,y)
  AREAFILL
END SUB
