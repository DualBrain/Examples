SCREEN 13
FOR i% = 0 TO 255
  LINE (i% + 32, 40)-(i% + 32, 160), i%
NEXT
LOCATE 22, 8: PRINT "The 256 colors of SCREEN 13"
