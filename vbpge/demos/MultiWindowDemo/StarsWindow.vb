Imports VbPixelGameEngine

' Up and down change the speed, the mouse steers.

Friend Class StarsWindow
  Inherits ChildWindow

  Private ReadOnly m_x(199), m_y(199), m_z(199) As Single
  Private m_speed As Single = 60

  Protected Overrides ReadOnly Property Kind As String = "Stars"

  Protected Overrides Function Setup() As Boolean
    For i = 0 To m_x.Length - 1 : Respawn(i, True) : Next
    Return True
  End Function

  Private Sub Respawn(i As Integer, anyDepth As Boolean)
    m_x(i) = CSng(Dice.NextDouble() * 2 - 1)
    m_y(i) = CSng(Dice.NextDouble() * 2 - 1)
    m_z(i) = If(anyDepth, CSng(Dice.NextDouble()), 1.0F)
  End Sub

  Protected Overrides Function Update(elapsedTime As Single) As Boolean
    If GetKey(Key.UP).Held Then m_speed += 80 * elapsedTime
    If GetKey(Key.DOWN).Held Then m_speed = Math.Max(0, m_speed - 80 * elapsedTime)
    Dim steer = (GetMouseX() / CSng(ScreenWidth) - 0.5F) * 0.6F
    Clear(Presets.Black)
    For i = 0 To m_x.Length - 1
      m_z(i) -= m_speed / 100.0F * elapsedTime
      If m_z(i) <= 0.02F Then Respawn(i, False)
      Dim sx = CInt((m_x(i) / m_z(i) + steer * 4) * ScreenWidth / 4 + ScreenWidth / 2)
      Dim sy = CInt(m_y(i) / m_z(i) * ScreenHeight / 4 + ScreenHeight / 2)
      Dim b = CByte(Math.Clamp(255 * (1 - m_z(i)), 40, 255))
      Draw(sx, sy, New Pixel(b, b, b))
    Next
    DrawString(2, ScreenHeight - 10, $"up/down speed {m_speed:0}  mouse steers", New Pixel(120, 120, 140))
    Return True
  End Function

End Class
