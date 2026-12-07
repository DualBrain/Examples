Option Explicit On
Option Strict On
Option Infer On

' Requires a reference to QB.Compatibility and QB.Compatibility.Sdl
' Can be found at https://github.com/DualBrain/QB.Compatibility

Imports System.Math
Imports QB
Imports QB.Core
Imports QB.Development
Imports QB.Devices
Imports QB.Graphics
Imports QB.Multimedia

Module GorillaGame

  '                         Q B a s i c   G o r i l l a s
  '
  '                   Copyright (C) Microsoft Corporation 1990
  '
  ' Your mission is to hit your opponent with the exploding banana
  ' by varying the angle and power of your throw, taking into account
  ' wind speed, gravity, and the city skyline.
  '
  ' Speed of this game is determined by the constant SPEEDCONST.  If the
  ' program is too slow or too fast adjust the "CONST SPEEDCONST = 500" line
  ' below.  The larger the number the faster the game will go.
  '
  ' To run this game, press Shift+F5.
  '
  ' To exit QBasic, press Alt, F, X.
  '
  ' To get help on a BASIC keyword, move the cursor to the keyword and press
  ' F1 or click the right mouse button.
  '

  'Set default data type to integer for faster game play
  'DEFINT A-Z
  '(Here every whole number is an Integer and every other number is declared.)

  'Sub Declarations
  'Declare Sub DoSun (Mouth)
  'Declare Sub SetScreen ()
  'Declare Sub EndGame ()
  'Declare Sub Center (Row, Text$)
  'Declare Sub Intro ()
  'Declare Sub SparklePause ()
  'Declare Sub GetInputs (Player1$, Player2$, NumGames)
  'Declare Sub PlayGame (Player1$, Player2$, NumGames)
  'Declare Sub DoExplosion (x#, y#)
  'Declare Sub MakeCityScape (BCoor() As XYPoint)
  'Declare Sub PlaceGorillas (BCoor() As XYPoint)
  'Declare Sub UpdateScores (Record(), PlayerNum, Results)
  'Declare Sub DrawGorilla (x, y, arms)
  'Declare Sub GorillaIntro (Player1$, Player2$)
  'Declare Sub Rest (t#)
  'Declare Sub VictoryDance (Player)
  'Declare Sub ClearGorillas ()
  'Declare Sub DrawBan (xc#, yc#, r, bc)
  'Declare Function Scl (n!)
  'Declare Function GetNum# (Row, Col)
  'Declare Function DoShot (PlayerNum, x, y)
  'Declare Function ExplodeGorilla (x#, y#)
  'Declare Function Getn# (Row, Col)
  'Declare Function PlotShot (StartX, StartY, Angle#, Velocity, PlayerNum)
  'Declare Function CalcDelay! ()

  'Make all arrays Dynamic
  '$DYNAMIC

  'User-Defined TYPEs
  Structure XYPoint
    Public XCoor As Integer
    Public YCoor As Integer
  End Structure

  'Constants
  Const SPEEDCONST As Integer = 500
  'Const TRUE = -1   (VB has Boolean, so True and False are used instead)
  'Const FALSE = Not TRUE
  Const HITSELF As Integer = 1
  Const BACKATTR As Integer = 0
  Const OBJECTCOLOR As Integer = 1
  Const WINDOWCOLOR As Integer = 14
  Const SUNATTR As Integer = 3
  Const SUNHAPPY As Boolean = False
  Const SUNSHOCK As Boolean = True
  Const RIGHTUP As Integer = 1
  Const LEFTUP As Integer = 2
  Const ARMSDOWN As Integer = 3

  'Global Variables
  Private ReadOnly GorillaX(2) As Integer  'Location of the two gorillas (1 TO 2)
  Private ReadOnly GorillaY(2) As Integer
  Private LastBuilding As Integer

  Private pi As Double
  Private LBan(8) As Integer, RBan(8) As Integer, UBan(8) As Integer, DBan(8) As Integer 'Graphical picture of banana
  Private GorD(120) As Integer         'Graphical picture of Gorilla arms down
  Private GorL(120) As Integer         'Gorilla left arm raised
  Private GorR(120) As Integer         'Gorilla right arm raised

  Private gravity As Double
  Private Wind As Integer

  'Screen Mode Variables
  Private ScrHeight As Integer
  Private ScrWidth As Integer
  Private Mode As Integer
  Private MaxCol As Integer

  'Screen Color Variables
  Private ExplosionColor As Integer
  Private SunColor As Integer
  Private BackColor As Integer
  Private SunHit As Boolean

  Private SunHt As Integer
  Private GHeight As Integer
  Private MachSpeed As Single

  ' DEF FnRan (x) = INT(RND(1) * x) + 1
  Private Function FnRan(x As Integer) As Integer
    Return CInt(Int(Rnd(1) * x) + 1)
  End Function

  Public Sub Main()

    'Keep the window open at the end of the program until a key is pressed
    Graphics.WaitForKeyAtExit = True
    Graphics.WindowTitle = "QBasic Gorillas"

    'The banana pictures are stored as DATA, read by InitVars
    DefineData()

    '(The original sets NumLock on through DEF SEG = 0 and POKE 1047 here,
    ' and restores it at the end.  There is no keyboard flag byte to poke in a
    ' cross-platform program, so that is left out.)

    InitVars()
    Intro()

    Dim Name1 As String = ""
    Dim Name2 As String = ""
    Dim NumGames As Integer
    GetInputs(Name1, Name2, NumGames)
    GorillaIntro(Name1, Name2)
    PlayGame(Name1, Name2, NumGames)

  End Sub

  'CGABanana: and EGABanana:
  '  The pictures of the banana in its four rotations, as GET stores them.
  Private Sub DefineData()

    DATA_LABEL("CGABanana")
    'BananaLeft
    DATA(327686, -252645316, 60)
    'BananaDown
    DATA(196618, -1057030081, 49344)
    'BananaUp
    DATA(196618, -1056980800, 63)
    'BananaRight
    DATA(327686, 1010580720, 240)

    DATA_LABEL("EGABanana")
    'BananaLeft
    DATA(458758, 202116096, 471604224, 943208448, 943208448, 943208448, 471604224, 202116096, 0)
    'BananaDown
    DATA(262153, -2134835200, -2134802239, -2130771968, -2130738945, 8323072, 8323199, 4063232, 4063294)
    'BananaUp
    DATA(262153, 4063232, 4063294, 8323072, 8323199, -2130771968, -2130738945, -2134835200, -2134802239)
    'BananaRight
    DATA(458758, -1061109760, -522133504, 1886416896, 1886416896, 1886416896, -522133504, -1061109760, 0)

  End Sub

  'InitVars:
  '  Picks the best graphics mode available and reads the banana pictures
  Private Sub InitVars()

    pi = 4 * Atan(1.0#)

    'This is a clever way to pick the best graphics mode available
    '(ON ERROR GOTO ScreenModeError / PaletteError in the original)
    Mode = 9
    Try
      SCREEN(Mode)
    Catch ex As Exception 'ScreenModeError:
      Try
        Mode = 1
        SCREEN(Mode)
      Catch ex2 As Exception
        CLS()
        LOCATE(10, 5)
        PRINT("Sorry, you must have CGA, EGA color, or VGA graphics to play GORILLA.BAS")
        Environment.Exit(1)
      End Try
    End Try
    If Mode = 9 Then
      Try
        PALETTE(4, 0)   'Check for 64K EGA
      Catch ex As Exception 'PaletteError:
        Mode = 1        '64K EGA cards will run in CGA mode.
        SCREEN(Mode)
      End Try
    End If

    MachSpeed = CalcDelay()

    If Mode = 9 Then

      ScrWidth = 640
      ScrHeight = 350
      GHeight = 25
      RESTORE("EGABanana")
      ReDim LBan(8), RBan(8), UBan(8), DBan(8)

      For i As Integer = 0 To 8
        READ(LBan(i))
      Next i

      For i As Integer = 0 To 8
        READ(DBan(i))
      Next i

      For i As Integer = 0 To 8
        READ(UBan(i))
      Next i

      For i As Integer = 0 To 8
        READ(RBan(i))
      Next i

      SunHt = 39

    Else

      ScrWidth = 320
      ScrHeight = 200
      GHeight = 12
      RESTORE("CGABanana")
      ReDim LBan(2), RBan(2), UBan(2), DBan(2)
      ReDim GorL(20), GorD(20), GorR(20)

      For i As Integer = 0 To 2
        READ(LBan(i))
      Next i
      For i As Integer = 0 To 2
        READ(DBan(i))
      Next i
      For i As Integer = 0 To 2
        READ(UBan(i))
      Next i
      For i As Integer = 0 To 2
        READ(RBan(i))
      Next i

      MachSpeed = MachSpeed * 1.3!
      SunHt = 20

    End If

  End Sub

  '$STATIC
  'CalcDelay:
  '  Checks speed of the machine.
  Private Function CalcDelay() As Single

    Dim s As Single = CSng(Timer)
    Dim i As Single

    Do
      i += 1
    EMPTYLOOP() : Loop Until (Timer - s) >= 0.5

    Return i

  End Function

  ' Center:
  '   Centers and prints a text string on a given row
  ' Parameters:
  '   Row - screen row number
  '   Text$ - text to be printed
  '
  Private Sub Center(Row As Integer, Text As String)

    Dim Col As Integer = MaxCol \ 2
    LOCATE(Row, CInt(Col - ((Len(Text) / 2) + 0.5)))
    PRINT(Text, True)

  End Sub

  ' DoExplosion:
  '   Produces explosion when a shot is fired
  ' Parameters:
  '   X#, Y# - location of explosion
  '
  Private Sub DoExplosion(x As Double, y As Double)

    PLAY("MBO0L32EFGEFDC")
    Dim Radius As Integer = CInt(ScrHeight / 50)
    Dim Inc As Double
    If Mode = 9 Then Inc = 0.5 Else Inc = 0.41
    For c As Double = 0 To Radius Step Inc
      CIRCLE(x, y, c, ExplosionColor)
    Next c
    For c As Double = Radius To 0 Step -1 * Inc
      CIRCLE(x, y, c, BACKATTR)
      For i As Integer = 1 To 100 : EMPTYLOOP()
      Next i
      Rest(0.005)
    Next c

  End Sub

  ' DoShot:
  '   Controls banana shots by accepting player input and plotting
  '   shot angle
  ' Parameters:
  '   PlayerNum - Player
  '   x, y - Player's gorilla position
  '
  Private Function DoShot(ByRef PlayerNum As Integer, x As Integer, y As Integer) As Boolean

    'Input shot
    Dim LocateCol As Integer
    If PlayerNum = 1 Then
      LocateCol = 1
    Else
      If Mode = 9 Then
        LocateCol = 66
      Else
        LocateCol = 26
      End If
    End If

    LOCATE(2, LocateCol)
    PRINT("Angle:", True)
    Dim Angle As Double = GetNum(2, LocateCol + 7)

    LOCATE(3, LocateCol)
    PRINT("Velocity:", True)
    Dim Velocity As Integer = CInt(GetNum(3, LocateCol + 10))

    If PlayerNum = 2 Then
      Angle = 180 - Angle
    End If

    'Erase input
    For i As Integer = 1 To 4
      LOCATE(i, 1)
      PRINT(Space$(30 \ (80 \ MaxCol)), True)
      LOCATE(i, 50 \ (80 \ MaxCol))
      PRINT(Space$(30 \ (80 \ MaxCol)), True)
    Next

    SunHit = False
    Dim PlayerHit As Integer = PlotShot(x, y, Angle, Velocity, PlayerNum)
    If PlayerHit = 0 Then
      Return False
    Else
      'PlayerNum is passed by reference: a gorilla that hits itself makes the other player the winner
      If PlayerHit = PlayerNum Then PlayerNum = 3 - PlayerNum
      VictoryDance(PlayerNum)
      Return True
    End If

  End Function

  ' DoSun:
  '   Draws the sun at the top of the screen.
  ' Parameters:
  '   Mouth - If TRUE draws "O" mouth else draws a smile mouth.
  '
  Private Sub DoSun(Mouth As Boolean)

    'set position of sun
    Dim x As Integer = ScrWidth \ 2
    Dim y As Integer = Scl(25)

    'clear old sun
    LINE(x - Scl(22), y - Scl(18), x + Scl(22), y + Scl(18), BACKATTR, LineOption.BF)

    'draw new sun:
    'body
    CIRCLE(x, y, Scl(12), SUNATTR)
    PAINT(x, y, SUNATTR)

    'rays
    LINE(x - Scl(20), y, x + Scl(20), y, SUNATTR)
    LINE(x, y - Scl(15), x, y + Scl(15), SUNATTR)

    LINE(x - Scl(15), y - Scl(10), x + Scl(15), y + Scl(10), SUNATTR)
    LINE(x - Scl(15), y + Scl(10), x + Scl(15), y - Scl(10), SUNATTR)

    LINE(x - Scl(8), y - Scl(13), x + Scl(8), y + Scl(13), SUNATTR)
    LINE(x - Scl(8), y + Scl(13), x + Scl(8), y - Scl(13), SUNATTR)

    LINE(x - Scl(18), y - Scl(5), x + Scl(18), y + Scl(5), SUNATTR)
    LINE(x - Scl(18), y + Scl(5), x + Scl(18), y - Scl(5), SUNATTR)

    'mouth
    If Mouth Then 'draw "o" mouth
      CIRCLE(x, y + Scl(5), Scl(2.9!), 0)
      PAINT(x, y + Scl(5), 0, 0)
    Else          'draw smile
      CIRCLE(x, y, Scl(8), 0, 210 * pi / 180, 330 * pi / 180)
    End If

    'eyes
    CIRCLE(x - 3, y - 2, 1, 0)
    CIRCLE(x + 3, y - 2, 1, 0)
    PSET(x - 3, y - 2, 0)
    PSET(x + 3, y - 2, 0)

  End Sub

  'DrawBan:
  '  Draws the banana
  'Parameters:
  '  xc# - Horizontal Coordinate
  '  yc# - Vertical Coordinate
  '  r - rotation position (0-3). (  \_/  ) /-\
  '  bc - if TRUE then DrawBan draws the banana ELSE it erases the banana
  Private Sub DrawBan(xc As Double, yc As Double, r As Integer, bc As Boolean)

    Dim action As PutOption = If(bc, PutOption.PUT_PSET, PutOption.PUT_XOR)
    Select Case r
      Case 0
        PUT(xc, yc, LBan, action)
      Case 1
        PUT(xc, yc, UBan, action)
      Case 2
        PUT(xc, yc, DBan, action)
      Case 3
        PUT(xc, yc, RBan, action)
    End Select

  End Sub

  'DrawGorilla:
  '  Draws the Gorilla in either CGA or EGA mode
  '  and saves the graphics data in an array.
  'Parameters:
  '  x - x coordinate of gorilla
  '  y - y coordinate of the gorilla
  '  arms - either Left up, Right up, or both down
  Private Sub DrawGorilla(x As Integer, y As Integer, arms As Integer)

    Dim i As Single  ' Local index must be single precision

    'draw head
    LINE(x - Scl(4), y, x + Scl(2.9!), y + Scl(6), OBJECTCOLOR, LineOption.BF)
    LINE(x - Scl(5), y + Scl(2), x + Scl(4), y + Scl(4), OBJECTCOLOR, LineOption.BF)

    'draw eyes/brow
    LINE(x - Scl(3), y + Scl(2), x + Scl(2), y + Scl(2), 0)

    'draw nose if ega
    If Mode = 9 Then
      For i = -2 To -1
        PSET(x + i, y + 4, 0)
        PSET(x + i + 3, y + 4, 0)
      Next i
    End If

    'neck
    LINE(x - Scl(3), y + Scl(7), x + Scl(2), y + Scl(7), OBJECTCOLOR)

    'body
    LINE(x - Scl(8), y + Scl(8), x + Scl(6.9!), y + Scl(14), OBJECTCOLOR, LineOption.BF)
    LINE(x - Scl(6), y + Scl(15), x + Scl(4.9!), y + Scl(20), OBJECTCOLOR, LineOption.BF)

    'legs
    For i = 0 To 4
      CIRCLE(x + Scl(i), y + Scl(25), Scl(10), OBJECTCOLOR, 3 * pi / 4, 9 * pi / 8)
      CIRCLE(x + Scl(-6) + Scl(i - 0.1!), y + Scl(25), Scl(10), OBJECTCOLOR, 15 * pi / 8, pi / 4)
    Next

    'chest
    CIRCLE(x - Scl(4.9!), y + Scl(10), Scl(4.9!), 0, 3 * pi / 2, 0)
    CIRCLE(x + Scl(4.9!), y + Scl(10), Scl(4.9!), 0, pi, 3 * pi / 2)

    For i = -5 To -1
      Select Case arms
        Case 1
          'Right arm up
          CIRCLE(x + Scl(i - 0.1!), y + Scl(14), Scl(9), OBJECTCOLOR, 3 * pi / 4, 5 * pi / 4)
          CIRCLE(x + Scl(4.9!) + Scl(i), y + Scl(4), Scl(9), OBJECTCOLOR, 7 * pi / 4, pi / 4)
          [GET](x - Scl(15), y - Scl(1), x + Scl(14), y + Scl(28), GorR)
        Case 2
          'Left arm up
          CIRCLE(x + Scl(i - 0.1!), y + Scl(4), Scl(9), OBJECTCOLOR, 3 * pi / 4, 5 * pi / 4)
          CIRCLE(x + Scl(4.9!) + Scl(i), y + Scl(14), Scl(9), OBJECTCOLOR, 7 * pi / 4, pi / 4)
          [GET](x - Scl(15), y - Scl(1), x + Scl(14), y + Scl(28), GorL)
        Case 3
          'Both arms down
          CIRCLE(x + Scl(i - 0.1!), y + Scl(14), Scl(9), OBJECTCOLOR, 3 * pi / 4, 5 * pi / 4)
          CIRCLE(x + Scl(4.9!) + Scl(i), y + Scl(14), Scl(9), OBJECTCOLOR, 7 * pi / 4, pi / 4)
          [GET](x - Scl(15), y - Scl(1), x + Scl(14), y + Scl(28), GorD)
      End Select
    Next i

  End Sub

  'ExplodeGorilla:
  '  Causes gorilla explosion when a direct hit occurs
  'Parameters:
  '  X#, Y# - shot location
  Private Function ExplodeGorilla(x As Double, y As Double) As Integer

    Dim YAdj As Integer = Scl(12)
    Dim XAdj As Integer = Scl(5)
    Dim SclX As Double = ScrWidth / 320
    Dim SclY As Double = ScrHeight / 200
    Dim PlayerHit As Integer
    If x < ScrWidth / 2 Then PlayerHit = 1 Else PlayerHit = 2
    PLAY("MBO0L16EFGEFDC")

    For i As Integer = 1 To CInt(8 * SclX)
      CIRCLE(GorillaX(PlayerHit) + (3.5 * SclX) + XAdj, GorillaY(PlayerHit) + (7 * SclY) + YAdj, i, ExplosionColor, Nothing, Nothing, -1.57)
      LINE(GorillaX(PlayerHit) + (7 * SclX), GorillaY(PlayerHit) + (9 * SclY) - i, GorillaX(PlayerHit), GorillaY(PlayerHit) + (9 * SclY) - i, ExplosionColor)
    Next i

    For i As Integer = 1 To CInt(16 * SclX)
      If i < 8 * SclX Then CIRCLE(GorillaX(PlayerHit) + (3.5 * SclX) + XAdj, GorillaY(PlayerHit) + (7 * SclY) + YAdj, (8 * SclX) + 1 - i, BACKATTR, Nothing, Nothing, -1.57)
      CIRCLE(GorillaX(PlayerHit) + (3.5 * SclX) + XAdj, GorillaY(PlayerHit) + YAdj, i, (i Mod 2) + 1, Nothing, Nothing, -1.57)
    Next i

    For i As Integer = CInt(24 * SclX) To 1 Step -1
      CIRCLE(GorillaX(PlayerHit) + (3.5 * SclX) + XAdj, GorillaY(PlayerHit) + YAdj, i, BACKATTR, Nothing, Nothing, -1.57)
      For Count As Integer = 1 To 200 : EMPTYLOOP()
      Next
    Next i

    Return PlayerHit

  End Function

  'GetInputs:
  '  Gets user inputs at beginning of game
  'Parameters:
  '  Player1$, Player2$ - player names
  '  NumGames - number of games to play
  Private Sub GetInputs(ByRef Player1 As String, ByRef Player2 As String, ByRef NumGames As Integer)

    COLOR(7, 0)
    CLS()

    LOCATE(8, 15)
    LINE_INPUT("Name of Player 1 (Default = 'Player 1'): ", Player1)
    If Player1 = "" Then
      Player1 = "Player 1"
    Else
      Player1 = Left$(Player1, 10)
    End If

    LOCATE(10, 15)
    LINE_INPUT("Name of Player 2 (Default = 'Player 2'): ", Player2)
    If Player2 = "" Then
      Player2 = "Player 2"
    Else
      Player2 = Left$(Player2, 10)
    End If

    Dim game As String = ""
    Do
      LOCATE(12, 56) : PRINT(Space$(25), True)
      LOCATE(12, 13)
      INPUT("Play to how many total points (Default = 3)", game)
      NumGames = CInt(Val(Left$(game, 2)))
    Loop Until (NumGames > 0 And Len(game) < 3) Or Len(game) = 0
    If NumGames = 0 Then NumGames = 3

    Dim grav As String = ""
    Do
      LOCATE(14, 53) : PRINT(Space$(28), True)
      LOCATE(14, 17)
      INPUT("Gravity in Meters/Sec (Earth = 9.8)", grav)
      gravity = Val(grav)
    Loop Until gravity > 0 Or Len(grav) = 0
    If gravity = 0 Then gravity = 9.8

  End Sub

  'GetNum:
  '  Gets valid numeric input from user
  'Parameters:
  '  Row, Col - location to echo input
  Private Function GetNum(Row As Integer, Col As Integer) As Double

    Dim Result As String = ""
    Dim Done As Boolean = False
    While INKEY$() <> "" : End While 'Clear keyboard buffer

    Do While Not Done

      LOCATE(Row, Col)
      PRINT(Result & QBChr(95) & "    ", True)

      Dim Kbd As String = INKEY$()
      Select Case Kbd
        Case "0" To "9"
          Result += Kbd
        Case "."
          If InStr(Result, ".") = 0 Then
            Result += Kbd
          End If
        Case QBChr(13)
          If Val(Result) > 360 Then
            Result = ""
          Else
            Done = True
          End If
        Case QBChr(8)
          If Len(Result) > 0 Then
            Result = Left$(Result, Len(Result) - 1)
          End If
        Case Else
          If Len(Kbd) > 0 Then
            BEEP()
          End If
      End Select
    Loop

    LOCATE(Row, Col)
    PRINT(Result & " ", True)

    Return Val(Result)

  End Function

  'GorillaIntro:
  '  Displays gorillas on screen for the first time
  '  allows the graphical data to be put into an array
  'Parameters:
  '  Player1$, Player2$ - The names of the players
  '
  Private Sub GorillaIntro(Player1 As String, Player2 As String)

    LOCATE(16, 34) : PRINT("--------------")
    LOCATE(18, 34) : PRINT("V = View Intro")
    LOCATE(19, 34) : PRINT("P = Play Game")
    LOCATE(21, 35) : PRINT("Your Choice?")

    Dim Char_ As String = ""
    Do While Char_ = ""
      Char_ = INKEY$()
    Loop

    Dim x As Integer, y As Integer
    If Mode = 1 Then
      x = 125
      y = 100
    Else
      x = 278
      y = 175
    End If

    SCREEN(Mode)
    SetScreen()

    If Mode = 1 Then Center(5, "Please wait while gorillas are drawn.")

    VIEW_PRINT(9, 24)

    If Mode = 9 Then PALETTE(OBJECTCOLOR, BackColor)

    DrawGorilla(x, y, ARMSDOWN)
    CLS(2)
    DrawGorilla(x, y, LEFTUP)
    CLS(2)
    DrawGorilla(x, y, RIGHTUP)
    CLS(2)

    VIEW_PRINT(1, 25)
    If Mode = 9 Then PALETTE(OBJECTCOLOR, 46)

    If UCase$(Char_) = "V" Then
      Center(2, "Q B A S I C   G O R I L L A S")
      Center(5, "             STARRING:               ")
      Dim P As String = Player1 & " AND " & Player2
      Center(7, P)

      PUT(x - 13, y, GorD, PutOption.PUT_PSET)
      PUT(x + 47, y, GorD, PutOption.PUT_PSET)
      Rest(1)

      PUT(x - 13, y, GorL, PutOption.PUT_PSET)
      PUT(x + 47, y, GorR, PutOption.PUT_PSET)
      PLAY("t120o1l16b9n0baan0bn0bn0baaan0b9n0baan0b")
      Rest(0.3)

      PUT(x - 13, y, GorR, PutOption.PUT_PSET)
      PUT(x + 47, y, GorL, PutOption.PUT_PSET)
      PLAY("o2l16e-9n0e-d-d-n0e-n0e-n0e-d-d-d-n0e-9n0e-d-d-n0e-")
      Rest(0.3)

      PUT(x - 13, y, GorL, PutOption.PUT_PSET)
      PUT(x + 47, y, GorR, PutOption.PUT_PSET)
      PLAY("o2l16g-9n0g-een0g-n0g-n0g-eeen0g-9n0g-een0g-")
      Rest(0.3)

      PUT(x - 13, y, GorR, PutOption.PUT_PSET)
      PUT(x + 47, y, GorL, PutOption.PUT_PSET)
      PLAY("o2l16b9n0baan0g-n0g-n0g-eeen0o1b9n0baan0b")
      Rest(0.3)

      For i As Integer = 1 To 4
        PUT(x - 13, y, GorL, PutOption.PUT_PSET)
        PUT(x + 47, y, GorR, PutOption.PUT_PSET)
        PLAY("T160O0L32EFGEFDC")
        Rest(0.1)
        PUT(x - 13, y, GorR, PutOption.PUT_PSET)
        PUT(x + 47, y, GorL, PutOption.PUT_PSET)
        PLAY("T160O0L32EFGEFDC")
        Rest(0.1)
      Next
    End If

  End Sub

  'Intro:
  '  Displays game introduction
  Private Sub Intro()

    SCREEN(0)
    WIDTH(80, 25)
    MaxCol = 80
    COLOR(15, 0)
    CLS()

    Center(4, "Q B a s i c    G O R I L L A S")
    COLOR(7)
    Center(6, "Copyright (C) Microsoft Corporation 1990")
    Center(8, "Your mission is to hit your opponent with the exploding")
    Center(9, "banana by varying the angle and power of your throw, taking")
    Center(10, "into account wind speed, gravity, and the city skyline.")
    Center(11, "The wind speed is shown by a directional arrow at the bottom")
    Center(12, "of the playing field, its length relative to its strength.")
    Center(24, "Press any key to continue")

    PLAY("MBT160O1L8CDEDCDL4ECC")
    SparklePause()
    If Mode = 1 Then MaxCol = 40

  End Sub

  'MakeCityScape:
  '  Creates random skyline for game
  'Parameters:
  '  BCoor() - a user-defined type array which stores the coordinates of
  '  the upper left corner of each building.
  Private Sub MakeCityScape(BCoor() As XYPoint)

    Dim x As Integer = 2

    'Set the sloping trend of the city scape.  NewHt is new building height
    Dim NewHt As Integer
    Dim Slope As Integer = FnRan(6)
    Select Case Slope
      Case 1 : NewHt = 15   'Upward slope
      Case 2 : NewHt = 130  'Downward slope
      Case 3 To 5 : NewHt = 15   '"V" slope - most common
      Case 6 : NewHt = 130  'Inverted "V" slope
    End Select

    Dim BottomLine, HtInc, DefBWidth, RandomHeight, WWidth, WHeight, WDifV, WDifh As Integer
    If Mode = 9 Then
      BottomLine = 335    'Bottom of building
      HtInc = 10          'Increase value for new height
      DefBWidth = 37      'Default building height
      RandomHeight = 120  'Random height difference
      WWidth = 3          'Window width
      WHeight = 6         'Window height
      WDifV = 15          'Counter for window spacing - vertical
      WDifh = 10          'Counter for window spacing - horizontal
    Else
      BottomLine = 190
      HtInc = 6
      NewHt = (NewHt * 20) \ 35  'Adjust for CGA
      DefBWidth = 18
      RandomHeight = 54
      WWidth = 1
      WHeight = 2
      WDifV = 5
      WDifh = 4
    End If

    Dim CurBuilding As Integer = 1
    Dim MaxHeight As Integer = 0
    Dim BACKGROUND As Integer = 0
    Do

      Select Case Slope
        Case 1
          NewHt += HtInc
        Case 2
          NewHt -= HtInc
        Case 3 To 5
          If x > ScrWidth \ 2 Then
            NewHt -= 2 * HtInc
          Else
            NewHt += 2 * HtInc
          End If
        Case 4
          'Never reached: CASE 3 TO 5 already matches 4 (the same in the original)
          If x > ScrWidth \ 2 Then
            NewHt += 2 * HtInc
          Else
            NewHt -= 2 * HtInc
          End If
      End Select

      'Set width of building and check to see if it would go off the screen
      Dim BWidth As Integer = FnRan(DefBWidth) + DefBWidth
      If x + BWidth > ScrWidth Then BWidth = ScrWidth - x - 2

      'Set height of building and check to see if it goes below screen
      Dim BHeight As Integer = FnRan(RandomHeight) + NewHt
      If BHeight < HtInc Then BHeight = HtInc

      'Check to see if Building is too high
      If BottomLine - BHeight <= MaxHeight + GHeight Then BHeight = MaxHeight + GHeight - 5

      'Set the coordinates of the building into the array
      BCoor(CurBuilding).XCoor = x
      BCoor(CurBuilding).YCoor = BottomLine - BHeight

      Dim BuildingColor As Integer
      If Mode = 9 Then BuildingColor = FnRan(3) + 4 Else BuildingColor = 2

      'Draw the building, outline first, then filled
      LINE(x - 1, BottomLine + 1, x + BWidth + 1, BottomLine - BHeight - 1, BACKGROUND, LineOption.B)
      LINE(x, BottomLine, x + BWidth, BottomLine - BHeight, BuildingColor, LineOption.BF)

      'Draw the windows
      Dim c As Integer = x + 3
      Do
        For i As Integer = BHeight - 3 To 7 Step -WDifV
          Dim WinColr As Integer
          If Mode <> 9 Then
            WinColr = (FnRan(2) - 2) * -3
          ElseIf FnRan(4) = 1 Then
            WinColr = 8
          Else
            WinColr = WINDOWCOLOR
          End If
          LINE(c, BottomLine - i, c + WWidth, BottomLine - i + WHeight, WinColr, LineOption.BF)
        Next
        c += WDifh
      Loop Until c >= x + BWidth - 3

      x = x + BWidth + 2

      CurBuilding += 1

    Loop Until x > ScrWidth - HtInc

    LastBuilding = CurBuilding - 1

    'Set Wind speed
    Wind = FnRan(10) - 5
    If FnRan(3) = 1 Then
      If Wind > 0 Then
        Wind += FnRan(10)
      Else
        Wind -= FnRan(10)
      End If
    End If

    'Draw Wind speed arrow
    If Wind <> 0 Then
      Dim WindLine As Integer = Wind * 3 * (ScrWidth \ 320)
      LINE(ScrWidth \ 2, ScrHeight - 5, (ScrWidth \ 2) + WindLine, ScrHeight - 5, ExplosionColor)
      Dim ArrowDir As Integer
      If Wind > 0 Then ArrowDir = -2 Else ArrowDir = 2
      LINE((ScrWidth \ 2) + WindLine, ScrHeight - 5, (ScrWidth \ 2) + WindLine + ArrowDir, ScrHeight - 5 - 2, ExplosionColor)
      LINE((ScrWidth \ 2) + WindLine, ScrHeight - 5, (ScrWidth \ 2) + WindLine + ArrowDir, ScrHeight - 5 + 2, ExplosionColor)
    End If

  End Sub

  'PlaceGorillas:
  '  PUTs the Gorillas on top of the buildings.  Must have drawn
  '  Gorillas first.
  'Parameters:
  '  BCoor() - user-defined TYPE array which stores upper left coordinates
  '  of each building.
  Private Sub PlaceGorillas(BCoor() As XYPoint)

    Dim XAdj, YAdj As Integer
    If Mode = 9 Then
      XAdj = 14
      YAdj = 30
    Else
      XAdj = 7
      YAdj = 16
    End If

    'Place gorillas on second or third building from edge
    For i As Integer = 1 To 2
      Dim BNum As Integer
      If i = 1 Then BNum = FnRan(2) + 1 Else BNum = LastBuilding - FnRan(2)

      Dim BWidth As Integer = BCoor(BNum + 1).XCoor - BCoor(BNum).XCoor
      GorillaX(i) = CInt(BCoor(BNum).XCoor + (BWidth / 2) - XAdj)
      GorillaY(i) = BCoor(BNum).YCoor - YAdj
      PUT(GorillaX(i), GorillaY(i), GorD, PutOption.PUT_PSET)
    Next i

  End Sub

  'PlayGame:
  '  Main game play routine
  'Parameters:
  '  Player1$, Player2$ - player names
  '  NumGames - number of games to play
  Private Sub PlayGame(Player1 As String, Player2 As String, NumGames As Integer)

    Dim BCoor(30) As XYPoint
    Dim TotalWins(2) As Integer
    Dim J As Integer = 1

    For i As Integer = 1 To NumGames

      CLS()
      RANDOMIZE(CInt(Timer))
      MakeCityScape(BCoor)
      PlaceGorillas(BCoor)
      DoSun(SUNHAPPY)
      Dim Hit As Boolean = False
      Do While Not Hit
        J = 1 - J
        LOCATE(1, 1)
        PRINT(Player1)
        LOCATE(1, MaxCol - 1 - Len(Player2))
        PRINT(Player2)
        Center(23, LTrim$(Str$(TotalWins(1))) & ">Score<" & LTrim$(Str$(TotalWins(2))))
        Dim Tosser As Integer = J + 1

        'Plot the shot.  Hit is true if Gorilla gets hit.
        Hit = DoShot(Tosser, GorillaX(Tosser), GorillaY(Tosser))

        'Reset the sun, if it got hit
        If SunHit Then DoSun(SUNHAPPY)

        If Hit Then UpdateScores(TotalWins, Tosser, -1)
      Loop
      SLEEP(1)
    Next i

    SCREEN(0)
    WIDTH(80, 25)
    COLOR(7, 0)
    MaxCol = 80
    CLS()

    Center(8, "GAME OVER!")
    Center(10, "Score:")
    LOCATE(11, 30) : PRINT(Player1 & TAB(50) & Str$(TotalWins(1)) & " ")
    LOCATE(12, 30) : PRINT(Player2 & TAB(50) & Str$(TotalWins(2)) & " ")
    Center(24, "Press any key to continue")
    SparklePause()
    COLOR(7, 0)
    CLS()

  End Sub

  'PlotShot:
  '  Plots banana shot across the screen
  'Parameters:
  '  StartX, StartY - starting shot location
  '  Angle - shot angle
  '  Velocity - shot velocity
  '  PlayerNum - the banana thrower
  Private Function PlotShot(StartX As Integer, StartY As Integer, Angle As Double, Velocity As Integer, PlayerNum As Integer) As Integer

    Angle = (Angle / 180) * pi  'Convert degree angle to radians
    Dim Radius As Integer = Mode Mod 7

    Dim InitXVel As Double = Cos(Angle) * Velocity
    Dim InitYVel As Double = Sin(Angle) * Velocity

    Dim x, y As Double
    Dim oldx As Double = StartX
    Dim oldy As Double = StartY
    Dim oldrot As Integer
    Dim rot As Integer
    Dim pointval As Integer

    'draw gorilla toss
    If PlayerNum = 1 Then
      PUT(StartX, StartY, GorL, PutOption.PUT_PSET)
    Else
      PUT(StartX, StartY, GorR, PutOption.PUT_PSET)
    End If

    'throw sound
    PLAY("MBo0L32A-L64CL16BL64A+")
    Rest(0.1)

    'redraw gorilla
    PUT(StartX, StartY, GorD, PutOption.PUT_PSET)

    Dim adjust As Integer = Scl(4)  'For scaling CGA

    Dim xedge As Integer = Scl(9) * (2 - PlayerNum)  'Find leading edge of banana for check

    Dim Impact As Boolean = False
    Dim ShotInSun As Boolean = False
    Dim OnScreen As Boolean = True
    Dim PlayerHit As Integer = 0
    Dim NeedErase As Boolean = False

    Dim StartXPos As Integer = StartX
    Dim StartYPos As Integer = StartY - adjust - 3

    Dim direction As Integer
    If PlayerNum = 2 Then
      StartXPos += Scl(25)
      direction = Scl(4)
    Else
      direction = Scl(-4)
    End If

    If Velocity < 2 Then  'Shot too slow - hit self
      x = StartX
      y = StartY
      pointval = OBJECTCOLOR
    End If

    Dim t As Double
    Do While Not Impact And OnScreen

      Rest(0.02)

      'Erase old banana, if necessary
      If NeedErase Then
        NeedErase = False
        DrawBan(oldx, oldy, oldrot, False)
      End If

      x = StartXPos + (InitXVel * t) + (0.5 * (Wind / 5) * (t ^ 2))
      y = StartYPos + (((-1 * (InitYVel * t)) + (0.5 * gravity * (t ^ 2))) * (ScrHeight / 350))

      If x >= ScrWidth - Scl(10) Or x <= 3 Or y >= ScrHeight - 3 Then
        OnScreen = False
      End If

      If OnScreen And y > 0 Then

        'check it
        Dim LookY As Integer = 0
        Dim LookX As Integer = Scl(8 * (2 - PlayerNum))
        Do
          pointval = POINT(x + LookX, y + LookY)
          If pointval = 0 Then
            Impact = False
            If ShotInSun Then
              If Abs((ScrWidth \ 2) - x) > Scl(20) Or y > SunHt Then ShotInSun = False
            End If
          ElseIf pointval = SUNATTR And y < SunHt Then
            'We hit the sun!
            If Not SunHit Then DoSun(SUNSHOCK)
            SunHit = True
            ShotInSun = True
          Else
            Impact = True
          End If
          LookX += direction
          LookY += Scl(6)
        Loop Until Impact Or LookX = Scl(4)

        If Not ShotInSun And Not Impact Then
          'plot it
          rot = CInt(t * 10) Mod 4
          DrawBan(x, y, rot, True)
          NeedErase = True
        End If

        oldx = x
        oldy = y
        oldrot = rot

      End If

      t += 0.1

    Loop

    If pointval <> OBJECTCOLOR And Impact Then
      DoExplosion(x + adjust, y + adjust)
    ElseIf pointval = OBJECTCOLOR Then
      PlayerHit = ExplodeGorilla(x, y)
    End If

    Return PlayerHit

  End Function

  'Rest:
  '  pauses the program
  Private Sub Rest(t As Double)

    Dim s As Double = Timer
    Dim t2 As Double = MachSpeed * t / SPEEDCONST
    Do
    EMPTYLOOP() : Loop Until (Timer - s) > t2

  End Sub

  'Scl:
  '  Pass the number in to scaling for cga.  If the number is a decimal, then we
  '  want to scale down for cga or scale up for ega.  This allows a full range
  '  of numbers to be generated for scaling.
  '  (i.e. for 3 to get scaled to 1, pass in 2.9)
  Private Function Scl(n As Single) As Integer

    If n <> Int(n) Then
      If Mode = 1 Then n -= 1
    End If
    If Mode = 1 Then
      Return CInt((n / 2) + 0.1!)
    Else
      Return CInt(n)
    End If

  End Function

  'SetScreen:
  '  Sets the appropriate color statements
  Private Sub SetScreen()

    If Mode = 9 Then
      ExplosionColor = 2
      BackColor = 1
      PALETTE(0, 1)
      PALETTE(1, 46)
      PALETTE(2, 44)
      PALETTE(3, 54)
      PALETTE(5, 7)
      PALETTE(6, 4)
      PALETTE(7, 3)
      PALETTE(9, 63)  'Display Color
    Else
      ExplosionColor = 2
      BackColor = 0
      COLOR(BackColor, 2)
    End If

  End Sub

  'SparklePause:
  '  Creates flashing border for intro and game over screens
  Private Sub SparklePause()

    COLOR(4, 0)
    Dim A As String = "*    *    *    *    *    *    *    *    *    *    *    *    *    *    *    *    *    "
    While INKEY$() <> "" : End While 'Clear keyboard buffer

    While INKEY$() = ""
      For A_Int As Integer = 1 To 5
        LOCATE(1, 1)  'print horizontal sparkles
        PRINT(Mid$(A, A_Int, 80), True)
        LOCATE(22, 1)
        PRINT(Mid$(A, 6 - A_Int, 80), True)

        For b As Integer = 2 To 21  'Print Vertical sparkles
          Dim c As Integer = (A_Int + b) Mod 5
          If c = 1 Then
            LOCATE(b, 80)
            PRINT("*", True)
            LOCATE(23 - b, 1)
            PRINT("*", True)
          Else
            LOCATE(b, 80)
            PRINT(" ", True)
            LOCATE(23 - b, 1)
            PRINT(" ", True)
          End If
        Next b
      Next A_Int
    End While

  End Sub

  'UpdateScores:
  '  Updates players' scores
  'Parameters:
  '  Record - players' scores
  '  PlayerNum - player
  '  Results - results of player's shot
  Private Sub UpdateScores(Record() As Integer, PlayerNum As Integer, Results As Integer)

    If Results = HITSELF Then
      Record(Abs(PlayerNum - 3)) += 1
    Else
      Record(PlayerNum) += 1
    End If

  End Sub

  'VictoryDance:
  '  gorilla dances after he has eliminated his opponent
  'Parameters:
  '  Player - which gorilla is dancing
  Private Sub VictoryDance(Player As Integer)

    For i As Integer = 1 To 4
      PUT(GorillaX(Player), GorillaY(Player), GorL, PutOption.PUT_PSET)
      PLAY("MFO0L32EFGEFDC")
      Rest(0.2)
      PUT(GorillaX(Player), GorillaY(Player), GorR, PutOption.PUT_PSET)
      PLAY("MFO0L32EFGEFDC")
      Rest(0.2)
    Next

  End Sub

End Module
