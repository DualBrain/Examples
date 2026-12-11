Imports VbPixelGameEngine

' The same engine, drawn and driven by MonoGame instead of the library's own Windows or Linux code.
' See BackendMonoGame.vb for everything that is MonoGame specific; this file only chooses the backend.
'   Move the mouse, press keys, turn the wheel, hold the left button to draw. F11 toggles full screen.
'   Sound: keys 1 to 8 (or a click) play notes, M starts and stops music.

Friend Module Program

  Sub Main()
    Dim game As New MonoGameDemo
    If game.Construct(320, 200, 3, 3) Then
      game.Backend = BackendMonoGame.Backend ' <- the only line that is about MonoGame
      game.Start()
    End If
  End Sub

End Module

Friend Class MonoGameDemo
  Inherits PixelGameEngine

  Private m_angle As Single
  Private m_wheel As Integer
  Private m_canvas As Sprite
  Private m_notes(7) As Integer
  Private m_music As Integer
  Private m_musicPlaying As Boolean
  Private m_sound As String = "no sound"

  Public Sub New()
    AppName = "MonoGame backend"
  End Sub

  Protected Overrides Function OnUserCreate() As Boolean
    m_canvas = New Sprite(ScreenWidth, ScreenHeight)

    ' Sound: the backend's own audio plays it (see MonoGameAudio.vb), through the library's Sound extension
    If Sound.InitialiseAudio(MonoGameAudio.Backend) Then
      m_sound = MonoGameAudio.Backend.Name
      For i = 0 To 7
        m_notes(i) = Sound.LoadAudioSample(DemoSounds.Note(DemoSounds.Frequencies(i)))
      Next
      m_music = Sound.LoadMusic(DemoSounds.Music())
    End If

    Return True
  End Function

  Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean

    m_angle += elapsedTime
    m_wheel += GetMouseWheel() \ 120

    ' Paint with the left button, erase with the right
    If GetMouse(0).Held Then m_canvas.SetPixel(GetMouseX(), GetMouseY(), Presets.Yellow)
    If GetMouse(1).Held Then FillCircleOnCanvas(GetMouseX(), GetMouseY(), 6)

    Clear(Presets.VeryDarkBlue)
    SetPixelMode(Pixel.Mode.Mask)
    DrawSprite(0, 0, m_canvas)
    SetPixelMode(Pixel.Mode.Normal)

    ' A turning wheel in the middle
    Dim cx = ScreenWidth \ 2, cy = ScreenHeight \ 2
    For i = 0 To 5
      Dim a = m_angle + i * MathF.PI / 3
      DrawLine(cx, cy, cx + CInt(40 * MathF.Cos(a)), cy + CInt(40 * MathF.Sin(a)), Presets.Cyan)
    Next
    DrawCircle(cx, cy, 40, Presets.Cyan)

    ' The mouse
    DrawLine(GetMouseX() - 6, GetMouseY(), GetMouseX() + 6, GetMouseY(), Presets.White)
    DrawLine(GetMouseX(), GetMouseY() - 6, GetMouseX(), GetMouseY() + 6, Presets.White)

    DrawString(4, 4, $"Mouse {GetMouseX()},{GetMouseY()}  Wheel {m_wheel}", Presets.White)
    DrawString(4, 14, $"Left {If(GetMouse(0).Held, "down", "up")}  Right {If(GetMouse(1).Held, "down", "up")}  Caps {If(CapsLock(), "on", "off")}", Presets.White)

    Dim held As New List(Of String)
    For Each k In [Enum].GetValues(Of Key)()
      If k <> Key.NONE AndAlso k <> Key.ENUM_END AndAlso GetKey(k).Held Then held.Add(k.ToString())
    Next
    DrawString(4, ScreenHeight - 22, "Keys: " & String.Join(" ", held), Presets.Yellow)
    DrawString(4, ScreenHeight - 12, "Esc quits   F11 full screen", Presets.Grey)

    PlaySounds()

    Return Not GetKey(Key.ESCAPE).Pressed

  End Function

  ' 1 to 8 play the notes of a scale, a click plays the note for where it is, and M starts or stops the music
  Private Sub PlaySounds()

    For i = 0 To 7
      If GetKey(CType(CInt(Key.K1) + i, Key)).Pressed Then Sound.PlaySample(m_notes(i))
    Next
    If GetMouse(0).Pressed Then Sound.PlaySample(m_notes(Math.Clamp(GetMouseX() * 8 \ ScreenWidth, 0, 7)))
    If GetKey(Key.M).Pressed Then
      m_musicPlaying = Not m_musicPlaying
      If m_musicPlaying Then Sound.PlaySample(m_music, True) Else Sound.StopSample(m_music)
    End If

    DrawString(4, 26, $"Sound: {m_sound}", Presets.Cyan)
    DrawString(4, 36, "1-8 or click: notes  M: music", Presets.Grey)

  End Sub

  Protected Overrides Function OnUserDestroy() As Boolean
    Sound.DestroyAudio()
    Return True
  End Function

  Private Sub FillCircleOnCanvas(x As Integer, y As Integer, r As Integer)
    For dy = -r To r
      For dx = -r To r
        If dx * dx + dy * dy <= r * r Then m_canvas.SetPixel(x + dx, y + dy, Pixel.Blank)
      Next
    Next
  End Sub

End Class
