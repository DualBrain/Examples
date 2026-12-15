SCREEN 12
COLOR 15
LINE (0, 240)-(639, 240), 8
FOR x% = 0 TO 639
  y% = 240 - SIN(x% / 40) * 150
  PSET (x%, y%), 14
NEXT
LOCATE 2, 2: PRINT "y = SIN(x)"
