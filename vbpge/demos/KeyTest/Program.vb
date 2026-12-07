Imports VbPixelGameEngine

Friend Module Program

  Sub Main()
    Dim game As New KeyTest
    If game.Construct(400, 250, 3, 3) Then
      game.Start()
    End If
  End Sub

End Module

' Shows every key the engine reports: a keyboard that lights up while keys are held, the lock states and a
' list of the most recent key events.
Friend Class KeyTest
  Inherits PixelGameEngine

  Private Structure KeyCap
    Public Label As String
    Public Key As Key
    Public X As Integer
    Public Y As Integer
    Public W As Integer
    Public Sub New(label As String, key As Key, x As Integer, y As Integer, Optional w As Integer = 22)
      Me.Label = label : Me.Key = key : Me.X = x : Me.Y = y : Me.W = w
    End Sub
  End Structure

  Private ReadOnly m_caps As New List(Of KeyCap)
  Private ReadOnly m_events As New List(Of String)
  Private ReadOnly m_pressCount As New Dictionary(Of Key, Integer)

  Private Const MaxEvents As Integer = 6

  Friend Sub New()
    AppName = "KeyTest"
  End Sub

  Private Sub AddRow(labels As String, keys As Key(), x As Integer, y As Integer, Optional w As Integer = 22, Optional pitch As Integer = 24)
    Dim names = labels.Split(" "c)
    For i = 0 To names.Length - 1
      m_caps.Add(New KeyCap(names(i), keys(i), x + i * pitch, y, w))
    Next
  End Sub

  Protected Overrides Function OnUserCreate() As Boolean

    m_caps.Add(New KeyCap("Esc", Key.ESCAPE, 8, 8, 28))
    AddRow("F1 F2 F3 F4", {Key.F1, Key.F2, Key.F3, Key.F4}, 46, 8)
    AddRow("F5 F6 F7 F8", {Key.F5, Key.F6, Key.F7, Key.F8}, 148, 8)
    AddRow("F9 F10 F11 F12", {Key.F9, Key.F10, Key.F11, Key.F12}, 252, 8, 26, 28)

    AddRow("1 2 3 4 5 6 7 8 9 0", {Key.K1, Key.K2, Key.K3, Key.K4, Key.K5, Key.K6, Key.K7, Key.K8, Key.K9, Key.K0}, 8, 36)
    m_caps.Add(New KeyCap("<-", Key.BACK, 248, 36, 30))
    m_caps.Add(New KeyCap("Tab", Key.TAB, 8, 60, 30))
    AddRow("Q W E R T Y U I O P", {Key.Q, Key.W, Key.E, Key.R, Key.T, Key.Y, Key.U, Key.I, Key.O, Key.P}, 40, 60)
    m_caps.Add(New KeyCap("Cap", Key.CAPS_LOCK, 8, 84, 36))
    AddRow("A S D F G H J K L", {Key.A, Key.S, Key.D, Key.F, Key.G, Key.H, Key.J, Key.K, Key.L}, 46, 84)
    m_caps.Add(New KeyCap("Ent", Key.ENTER, 262, 84, 36))
    m_caps.Add(New KeyCap("Shf", Key.SHIFT, 8, 108, 46))
    AddRow("Z X C V B N M", {Key.Z, Key.X, Key.C, Key.V, Key.B, Key.N, Key.M}, 56, 108)
    m_caps.Add(New KeyCap("Ctl", Key.CTRL, 8, 132, 30))
    m_caps.Add(New KeyCap("Alt", Key.ALT, 40, 132, 30))
    m_caps.Add(New KeyCap("Space", Key.SPACE, 72, 132, 150))

    ' arrows and the block above them
    AddRow("In Hm Pu", {Key.INS, Key.HOME, Key.PGUP}, 312, 36)
    AddRow("De En Pd", {Key.DEL, Key.END, Key.PGDN}, 312, 60)
    m_caps.Add(New KeyCap("Up", Key.UP, 336, 108))
    AddRow("Le Dn Ri", {Key.LEFT, Key.DOWN, Key.RIGHT}, 312, 132)

    Return True

  End Function

  Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean

    ' every key that went down or up this frame goes into the list
    For k = Key.A To Key.ALT
      If k = Key.ENUM_END Then Continue For
      If GetKey(k).Pressed Then
        m_pressCount(k) = If(m_pressCount.ContainsKey(k), m_pressCount(k) + 1, 1)
        AddEvent($"{k} pressed (x{m_pressCount(k)})")
      End If
      If GetKey(k).Released Then AddEvent($"{k} released")
    Next

    If GetKey(Key.Q).Pressed AndAlso GetKey(Key.CTRL).Held Then Return False

    Clear(New Pixel(24, 24, 32))

    For Each cap In m_caps
      Dim state = GetKey(cap.Key)
      Dim fill = If(state.Held, New Pixel(80, 200, 120), If(m_pressCount.ContainsKey(cap.Key), New Pixel(60, 60, 90), New Pixel(44, 44, 58)))
      FillRect(cap.X, cap.Y, cap.W, 20, fill)
      DrawRect(cap.X, cap.Y, cap.W, 20, New Pixel(120, 120, 140))
      Dim textColor = If(state.Held, Presets.Black, Presets.White)
      DrawString(cap.X + (cap.W - cap.Label.Length * 8) \ 2, cap.Y + 6, cap.Label, textColor)
    Next

    ' the lock states are separate from the keys: the light stays on after the key is released
    DrawLock(8, 164, "Caps Lock", CapsLock())
    DrawLock(150, 164, "Num Lock", NumLock())

    DrawString(8, 186, "Recent events:", New Pixel(200, 200, 120))
    DrawEvents()

    DrawString(296, 186, "Ctrl+Q quits", New Pixel(110, 110, 130))

    Return True

  End Function

  Private Sub AddEvent(text As String)
    m_events.Insert(0, text)
    If m_events.Count > MaxEvents Then m_events.RemoveAt(m_events.Count - 1)
  End Sub

  Private Sub DrawEvents()
    ' two columns of three recent events, newest first
    For i = 0 To m_events.Count - 1
      Dim col = i \ 3
      Dim row = i Mod 3
      DrawString(8 + col * 144, 198 + row * 10, m_events(i), If(i = 0, Presets.White, New Pixel(150, 150, 170)))
    Next
  End Sub

  Private Sub DrawLock(x As Integer, y As Integer, name As String, on_ As Boolean)
    FillCircle(x + 5, y + 5, 4, If(on_, New Pixel(80, 220, 100), New Pixel(70, 40, 40)))
    DrawString(x + 14, y + 1, $"{name} {If(on_, "ON", "off")}", If(on_, Presets.White, New Pixel(150, 150, 170)))
  End Sub

End Class
