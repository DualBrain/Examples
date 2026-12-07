Imports System.Drawing
Imports VbPixelGameEngine

Friend Module Program

  Sub Main()
    Dim game As New Breakout
    If game.Construct(320, 210, 4, 4) Then
      game.Start()
    End If
  End Sub

End Module

Friend Class Breakout
  Inherits PixelGameEngine

  Private ReadOnly RED As New Pixel(200, 72, 72)
  Private ReadOnly ORANGE As New Pixel(198, 108, 58)
  Private ReadOnly DARKYELLOWISH As New Pixel(180, 122, 48)
  Private ReadOnly YELLOWISH As New Pixel(162, 162, 42)
  Private ReadOnly GREENISH As New Pixel(72, 160, 72)
  Private ReadOnly BLUEISH As New Pixel(66, 72, 200)

  Private ReadOnly GREY As New Pixel(105, 105, 105)
  Private ReadOnly BLACK As New Pixel(0, 0, 0)
  Private ReadOnly PINK As New Pixel(168, 76, 96)
  Private ReadOnly BROWN As New Pixel(133, 107, 17)
  Private ReadOnly OTHERBROWN As New Pixel(157, 90, 48)
  Private ReadOnly GREEN As New Pixel(28, 120, 29)
  Private ReadOnly LIGHTGREEN As New Pixel(56, 141, 47)
  Private ReadOnly DARKGREEN As New Pixel(46, 137, 95)
  Private ReadOnly BLUE As New Pixel(91, 92, 214)

  Private ReadOnly WallColor As New Pixel(142, 142, 142)
  Private ReadOnly WallLeftBottomColor As New Pixel(66, 158, 130)
  Private ReadOnly BallColor As New Pixel(200, 72, 72)
  Private ReadOnly PaddleColor As New Pixel(200, 72, 72)

  Private ReadOnly m_blocksContainer As New List(Of Block)()
  Private ReadOnly m_blocks As New List(Of Block)()
  Private ReadOnly m_allSprites As New List(Of Block)()
  Private ReadOnly m_walls As New List(Of Block)()

  Private ReadOnly m_paddle As New Paddle(PaddleColor, 24, 4)
  Private ReadOnly m_ball As New Ball(BallColor, 4, 4, New Point(1, 1))

  ' The ball's velocity, in pixels a second. The paddle has four sections and the section the ball
  ' touches alone decides the new direction (never straight up, never sideways). The table is one
  ' row a speed step (0 to 3): dx and dy in sixteenths, for the sections outer left, inner left,
  ' inner right and outer right. The outer sections are about 30 degrees from the horizontal, the
  ' inner about 60, and each step makes the rebound steeper.
  Private Shared ReadOnly DirX As Integer() = {-13, -8, 8, 13, -12, -7, 7, 12, -11, -6, 6, 11, -10, -5, 5, 10}
  Private Shared ReadOnly DirY As Integer() = {8, 13, 13, 8, 9, 14, 14, 9, 10, 14, 14, 10, 11, 15, 15, 11}
  Private Const BaseSpeed As Single = 85.0F ' pixels a second at speed step 0
  Private Const PaddleSpeed As Single = 190.0F ' pixels a second
  Private Const PaddleWidth As Integer = 24

  Private m_ballVx As Single
  Private m_ballVy As Single
  Private m_speedStep As Integer
  Private m_paddleHits As Integer
  Private m_serving As Boolean = True

  ' Sound, imitating the Atari 2600's TIA chip: a square wave or noise whose pitch is a divider of a 31.4 kHz clock.
  Private Const SampleRate As Integer = 44100
  Private Const TiaClock As Double = 31400.0
  Private m_audioOk As Boolean
  Private m_soundPaddle As Integer
  Private m_soundWall As Integer
  Private m_soundLost As Integer
  Private ReadOnly m_soundBrick(5) As Integer
  Private m_lastMouseX As Integer = -1
  Private m_gameOver As Boolean
  Private m_wallTop As Integer
  Private m_brickHeight As Integer = 6

  Private m_score As Integer = 0
  Private m_lives As Integer = 5
  Private m_fieldBottom As Integer

  Private m_fieldLeft As Integer
  Private m_fieldTop As Integer
  Private m_fieldRight As Integer

  Friend Sub New()
    AppName = "Breakout"
  End Sub

  Private m_paddleTop As Integer

  Protected Overrides Function OnUserCreate() As Boolean

    Dim w = 320
    Dim h = 210

    Dim wt = 18
    Dim ww = 16
    Dim wh = 15

    ' Initialize paddle
    m_paddle.Rect.X = (w - PaddleWidth) \ 2
    m_paddleTop = h - (m_paddle.Rect.Height * 2) - (wh) + 1
    m_paddle.Rect.Y = m_paddleTop

    ' Initialize ball

    Dim wallLeft = New Block(WallColor, 0, wt, ww, h - wh - wt)
    Dim wallRight = New Block(WallColor, w - ww, wt, ww, h - wh - wt - 2)
    Dim wallHoriz = New Block(WallColor, 0, wt, w - 1, wh)
    Dim wallLeftBottom = New Block(WallLeftBottomColor, 0, m_paddleTop, 16, 7)
    Dim wallRightBottom = New Block(RED, w - ww, m_paddleTop, 16, 6)

    m_fieldLeft = CInt(Fix(wallLeft.Rect.X + wallLeft.Rect.Width))
    m_fieldTop = CInt(Fix(wallHoriz.Rect.Y + wallHoriz.Rect.Height))
    m_fieldRight = CInt(Fix(wallRight.Rect.X))

    m_walls.Add(wallLeft)
    m_walls.Add(wallRight)
    m_walls.Add(wallHoriz)
    m_walls.Add(wallLeftBottom)
    m_walls.Add(wallRightBottom)

    m_wallTop = 26 + (CInt(Fix(wallHoriz.Rect.Y)) + wh)
    m_fieldBottom = h
    BuildWall(wallLeft.Rect.X + ww)

    m_audioOk = Sound.InitialiseAudio(SampleRate, 1, 6, 1024)
    If m_audioOk Then
      m_soundPaddle = Sound.LoadAudioSample(TiaTone(19, 0.09))
      m_soundWall = Sound.LoadAudioSample(TiaTone(26, 0.06))
      m_soundLost = Sound.LoadAudioSample(TiaNoise(12, 0.5))
      For row = 0 To 5 ' the higher the row, the higher the pitch
        m_soundBrick(row) = Sound.LoadAudioSample(TiaTone(22 - row * 3, 0.07))
      Next
    End If
    PlaceBallOnPaddle()

    Return True

  End Function

  Private m_wallLeft As Single

  Protected Overrides Function OnUserDestroy() As Boolean
    If m_audioOk Then Sound.DestroyAudio()
    Return True
  End Function

  Private Sub Play(id As Integer)
    If m_audioOk Then Sound.PlaySample(id)
  End Sub

  ' A TIA pure tone (AUDC 4): the output toggles every (divider + 1) ticks of the 31.4 kHz clock. The volume steps
  ' down at the end, like a game that lowers AUDV a few times a frame.
  Private Shared Function TiaTone(divider As Integer, seconds As Double) As Byte()
    Return MakeWave(seconds, Function(t)
                               Dim ticks = CLng(Math.Floor(t * TiaClock))
                               Dim high = (ticks \ (divider + 1)) Mod 2 = 0
                               Return If(high, 0.3, -0.3) * (1.0 - 0.6 * (t / seconds))
                             End Function)
  End Function

  ' TIA noise (AUDC 8): a 9 bit shift register with feedback from bits 0 and 4, stepped every (divider + 1) ticks.
  Private Shared Function TiaNoise(divider As Integer, seconds As Double) As Byte()
    Dim reg = &H1FF
    Dim lastStep = -1L
    Dim level = 0.3
    Return MakeWave(seconds, Function(t)
                               Dim stepNo = CLng(Math.Floor(t * TiaClock)) \ (divider + 1)
                               While lastStep < stepNo
                                 lastStep += 1
                                 Dim fb = (reg Xor (reg >> 4)) And 1
                                 reg = (reg >> 1) Or (fb << 8)
                                 level = If((reg And 1) = 1, 0.3, -0.3)
                               End While
                               Return level * (1.0 - t / seconds)
                             End Function)
  End Function

  Private Shared Function MakeWave(seconds As Double, f As Func(Of Double, Double)) As Byte()
    Dim frames = CInt(seconds * SampleRate)
    Using ms As New IO.MemoryStream, w As New IO.BinaryWriter(ms)
      w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"))
      w.Write(36 + frames * 2)
      w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "))
      w.Write(16)
      w.Write(CShort(1))
      w.Write(CShort(1))
      w.Write(SampleRate)
      w.Write(SampleRate * 2)
      w.Write(CShort(2))
      w.Write(CShort(16))
      w.Write(System.Text.Encoding.ASCII.GetBytes("data"))
      w.Write(frames * 2)
      For i = 0 To frames - 1
        w.Write(CShort(Fix(Math.Clamp(f(i / CDbl(SampleRate)), -1.0, 1.0) * 32767.0)))
      Next
      Return ms.ToArray()
    End Using
  End Function

  Private Sub BuildWall(left As Single)
    m_wallLeft = left
    m_blocksContainer.Clear()
    For r = 0 To 5
      Dim p As Pixel
      Select Case r
        Case 0 : p = RED
        Case 1 : p = ORANGE
        Case 2 : p = DARKYELLOWISH
        Case 3 : p = YELLOWISH
        Case 4 : p = GREENISH
        Case Else : p = BLUEISH
      End Select
      For c = 0 To 17
        m_blocksContainer.Add(New Block(p, CInt(left) + c * 16, m_wallTop + r * m_brickHeight, 16, m_brickHeight))
      Next
    Next
  End Sub

  ' Points for a brick: the two bottom rows are worth 1, the next two 3 and the top two 5.
  Private Function BrickValue(b As Block) As Integer
    Dim row = CInt(Fix((b.Rect.Y - m_wallTop) / m_brickHeight))
    Return 5 - (row \ 2) * 0 - If(row >= 4, 4, If(row >= 2, 2, 0))
  End Function

  Private Sub PlaceBallOnPaddle()
    m_paddle.Rect.Width = PaddleWidth
    m_ball.Rect.X = m_paddle.Rect.X + (m_paddle.Rect.Width - m_ball.Rect.Width) / 2.0F
    m_ball.Rect.Y = m_paddle.Rect.Y - m_ball.Rect.Height - 2
    m_ballVx = 0
    m_ballVy = 0
    m_serving = True
  End Sub

  Private Sub SetDirection(section As Integer)
    Dim i = m_speedStep * 4 + section
    Dim dx = DirX(i)
    Dim dy = DirY(i)
    Dim len = MathF.Sqrt(dx * dx + dy * dy)
    Dim speed = BaseSpeed * (1.0F + 0.18F * m_speedStep)
    m_ballVx = dx / len * speed
    m_ballVy = -dy / len * speed
  End Sub

  Private Sub UpdateSpeedStep()
    ' after the 8th, 16th and 48th hit of the paddle; a brick in the top two rows is worth step 2 at least
    Dim s = If(m_paddleHits >= 48, 3, If(m_paddleHits >= 16, 2, If(m_paddleHits >= 8, 1, 0)))
    If s > m_speedStep Then m_speedStep = s
  End Sub

  Private Function Overlaps(a As Block, b As Block) As Boolean
    Return a.Rect.X < b.Rect.X + b.Rect.Width AndAlso a.Rect.X + a.Rect.Width > b.Rect.X AndAlso
           a.Rect.Y < b.Rect.Y + b.Rect.Height AndAlso a.Rect.Y + a.Rect.Height > b.Rect.Y
  End Function

  ' Moves the ball one small step; returns after bouncing off walls, bricks or the paddle.
  Private Sub StepBall(dx As Single, dy As Single)

    ' horizontal
    m_ball.Rect.X += dx
    If m_ball.Rect.X <= m_fieldLeft Then
      m_ball.Rect.X = m_fieldLeft : m_ballVx = MathF.Abs(m_ballVx) : Play(m_soundWall)
    ElseIf m_ball.Rect.X + m_ball.Rect.Width >= m_fieldRight Then
      m_ball.Rect.X = m_fieldRight - m_ball.Rect.Width : m_ballVx = -MathF.Abs(m_ballVx) : Play(m_soundWall)
    Else
      For Each brick In m_blocksContainer
        If Overlaps(m_ball, brick) Then
          m_ball.Rect.X -= dx : m_ballVx = -m_ballVx
          HitBrick(brick)
          Exit For
        End If
      Next
    End If

    ' vertical
    m_ball.Rect.Y += dy
    If m_ball.Rect.Y <= m_fieldTop Then
      m_ball.Rect.Y = m_fieldTop : m_ballVy = MathF.Abs(m_ballVy) : Play(m_soundWall)
      If m_paddle.Rect.Width = PaddleWidth Then ' touching the top halves the paddle until the next serve
        m_paddle.Rect.Width = PaddleWidth \ 2
        m_paddle.Rect.X += PaddleWidth \ 4
      End If
    Else
      For Each brick In m_blocksContainer
        If Overlaps(m_ball, brick) Then
          m_ball.Rect.Y -= dy : m_ballVy = -m_ballVy
          HitBrick(brick)
          Exit For
        End If
      Next
    End If

    ' paddle (only when coming down)
    If m_ballVy > 0 AndAlso Overlaps(m_ball, m_paddle) Then
      Dim center = m_ball.Rect.X + m_ball.Rect.Width / 2.0F - m_paddle.Rect.X
      Dim section = Math.Clamp(CInt(Fix(center / (m_paddle.Rect.Width / 4.0F))), 0, 3)
      m_ball.Rect.Y = m_paddle.Rect.Y - m_ball.Rect.Height
      m_paddleHits += 1
      Play(m_soundPaddle)
      UpdateSpeedStep()
      SetDirection(section)
    End If

  End Sub

  Private Sub HitBrick(brick As Block)
    Dim value = BrickValue(brick)
    Play(m_soundBrick(Math.Clamp(CInt(Fix((brick.Rect.Y - m_wallTop) / m_brickHeight)), 0, 5)))
    If value >= 5 AndAlso m_speedStep < 2 Then m_speedStep = 2
    m_score = (m_score + value) Mod 1000
    m_blocksContainer.Remove(brick)
    If m_blocksContainer.Count = 0 Then BuildWall(m_wallLeft)
  End Sub

  Private Sub DrawNumber(ch As Char, x As Integer, y As Integer, p As Pixel)
    Dim dots() As String = Nothing
    Select Case ch
      Case ChrW(48) ' 0
        dots = {"111111111111111111111111",
                "111111111111111111111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111111111111111111111",
                "111111111111111111111111"}
      Case ChrW(49) ' 1
        dots = {"000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000",
                "000000001111111100000000"}
      Case ChrW(50) ' 2
        dots = {"111111111111111111111111",
                "111111111111111111111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "111111111111111111111111",
                "111111111111111111111111",
                "111111110000000000000000",
                "111111110000000000000000",
                "111111111111111111111111",
                "111111111111111111111111"}
      Case ChrW(51) ' 3
        dots = {"111111111111111111111111",
                "111111111111111111111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000011111111111111111111",
                "000011111111111111111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "111111111111111111111111",
                "111111111111111111111111"}
      Case ChrW(52) ' 4
        dots = {"111111110000000011111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111111111111111111111",
                "111111111111111111111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111"}
      Case ChrW(53) ' 5
        dots = {"111111111111111111111111",
                "111111111111111111111111",
                "111111110000000000000000",
                "111111110000000000000000",
                "111111111111111111111111",
                "111111111111111111111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "111111111111111111111111",
                "111111111111111111111111"}
      Case ChrW(54) ' 6
        dots = {"111111110000000000000000",
                "111111110000000000000000",
                "111111110000000000000000",
                "111111110000000000000000",
                "111111111111111111111111",
                "111111111111111111111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111111111111111111111",
                "111111111111111111111111"}
      Case ChrW(55) ' 7
        dots = {"111111111111111111111111",
                "111111111111111111111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "000000000000000011111111"}
      Case ChrW(56) ' 8
        dots = {"111111111111111111111111",
                "111111111111111111111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111111111111111111111",
                "111111111111111111111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111111111111111111111",
                "111111111111111111111111"}
      Case ChrW(57) ' 9
        dots = {"111111111111111111111111",
                "111111111111111111111111",
                "111111110000000011111111",
                "111111110000000011111111",
                "111111111111111111111111",
                "111111111111111111111111",
                "000000000000000011111111",
                "000000000000000011111111",
                "111111111111111111111111",
                "111111111111111111111111"}
      Case Else
    End Select
    If dots IsNot Nothing Then
      For r = 0 To 9
        For c = 0 To 23
          If dots(r)(c) = "1"c Then
            Draw(x + c, y + r, p)
          End If
        Next
      Next
    End If
  End Sub

  Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean

    If GetKey(Key.ESCAPE).Pressed Then Return False

    ' the paddle: left and right arrows
    Dim move = 0.0F
    If GetKey(Key.LEFT).Held Then move -= PaddleSpeed * elapsedTime
    If GetKey(Key.RIGHT).Held Then move += PaddleSpeed * elapsedTime
    ' the mouse: the paddle follows it as soon as it moves, and the keys take over again when it is still
    Dim mouseX = GetMouseX()
    If mouseX <> m_lastMouseX Then
      m_lastMouseX = mouseX
      m_paddle.Rect.X = mouseX - m_paddle.Rect.Width / 2.0F
    End If
    m_paddle.Rect.X = Math.Clamp(m_paddle.Rect.X + move, m_fieldLeft, m_fieldRight - m_paddle.Rect.Width)

    If m_serving Then
      ' the ball rides on the paddle until Space or the left mouse button serves it
      m_ball.Rect.X = m_paddle.Rect.X + (m_paddle.Rect.Width - m_ball.Rect.Width) / 2.0F
      If GetKey(Key.SPACE).Pressed OrElse GetMouse(0).Pressed Then
        If m_gameOver Then
          m_gameOver = False : m_score = 0 : m_lives = 5
          BuildWall(m_wallLeft)
        End If
        m_serving = False
        m_speedStep = 0
        m_paddleHits = 0
        SetDirection(If(m_paddle.Rect.X + m_paddle.Rect.Width / 2.0F < ScreenWidth / 2, 2, 1))
      End If
    Else
      ' move in steps of at most a pixel so that the ball cannot jump over a brick
      Dim dx = m_ballVx * elapsedTime
      Dim dy = m_ballVy * elapsedTime
      Dim steps = Math.Max(1, CInt(Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy)))))
      For i = 1 To steps
        StepBall(dx / steps, dy / steps)
      Next
      If m_ball.Rect.Y > m_fieldBottom Then ' missed
        m_lives -= 1
        Play(m_soundLost)
        If m_lives <= 0 Then
          m_lives = 0 : m_gameOver = True
        End If
        PlaceBallOnPaddle()
      End If
    End If

    Clear()

    Dim offset = 8
    offset += 32 : offset += 32
    ' score
    DrawNumber($"{m_score:000}"(0), offset, 5, WallColor) : offset += 32
    DrawNumber($"{m_score:000}"(1), offset, 5, WallColor) : offset += 32
    DrawNumber($"{m_score:000}"(2), offset, 5, WallColor) : offset += 32
    offset += 32
    ' lives
    DrawNumber($"{m_lives}"(0), offset, 5, WallColor) : offset += 32
    offset += 32
    DrawNumber("1"c, offset, 5, WallColor) : offset += 32

    For Each wall In m_walls
      wall.Draw(Me)
    Next

    For Each block In m_blocksContainer
      block.Draw(Me)
    Next

    m_ball.Draw(Me)
    m_paddle.Draw(Me)

    Return True

  End Function

End Class
