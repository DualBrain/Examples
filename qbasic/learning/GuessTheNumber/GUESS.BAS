RANDOMIZE TIMER
secret% = INT(RND * 100) + 1
PRINT "I am thinking of a number from 1 to 100."
DO
  INPUT "Your guess"; g%
  tries% = tries% + 1
  IF g% < secret% THEN PRINT "Too low." ELSE IF g% > secret% THEN PRINT "Too high."
LOOP UNTIL g% = secret%
PRINT "Got it in"; tries%; "guesses!"
