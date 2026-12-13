Imports VbPixelGameEngine

' Drag to draw, keys 1 to 8 pick a color, C clears. The canvas is this window's own sprite.

Friend Class PaintWindow
  Inherits ChildWindow

  Private m_canvas As Sprite
  Private m_color As Pixel = Presets.White
  Private m_lastX, m_lastY As Integer
  Private m_t As Single

  Protected Overrides ReadOnly Property Kind As String = "Paint"

  Protected Overrides Function Setup() As Boolean
    m_canvas = New Sprite(ScreenWidth, ScreenHeight)
    SetDrawTarget(m_canvas) : Clear(New Pixel(30, 30, 30)) : SetDrawTarget(Nothing)
    Return True
  End Function

  Protected Overrides Function Update(elapsedTime As Single) As Boolean
    m_t += elapsedTime
    Dim palette = {Presets.White, Presets.Red, Presets.Orange, Presets.Yellow, Presets.Green, Presets.Cyan, Presets.Blue, Presets.Magenta}
    For i = 0 To 7
      If GetKey(CType(Key.K1 + i, Key)).Pressed Then m_color = palette(i)
    Next
    SetDrawTarget(m_canvas)
    If GetKey(Key.C).Pressed Then Clear(New Pixel(30, 30, 30))
    If GetMouse(0).Held Then
      Dim x = GetMouseX() : Dim y = GetMouseY()
      If GetMouse(0).Pressed Then m_lastX = x : m_lastY = y
      DrawLine(m_lastX, m_lastY, x, y, m_color)
      m_lastX = x : m_lastY = y
    End If
    SetDrawTarget(Nothing)
    DrawSprite(0, 0, m_canvas)
    ' The brush follows the mouse and pulses, so the window animates even when nothing is drawn
    DrawCircle(GetMouseX(), GetMouseY(), 3 + CInt(Math.Sin(m_t * 6) * 2), m_color)
    For i = 0 To 7 : FillRect(2 + i * 12, ScreenHeight - 12, 10, 8, palette(i)) : Next
    Return True
  End Function

End Class
