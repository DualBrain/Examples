Imports VbPixelGameEngine

' Shows what is typed and where the mouse is.

Friend Class TypingWindow
  Inherits ChildWindow

  Private ReadOnly m_text As New System.Text.StringBuilder
  Private m_t As Single

  Protected Overrides ReadOnly Property Kind As String = "Typing"

  Protected Overrides Function Update(elapsedTime As Single) As Boolean
    m_t += elapsedTime
    For Each k In GetKeyPressCache()
      If k = Key.BACK Then
        If m_text.Length > 0 Then m_text.Length -= 1
      ElseIf k <> Key.ESCAPE Then
        Dim s = GetKeySymbol(k, GetKey(Key.SHIFT).Held)
        If s IsNot Nothing AndAlso s.Length = 1 Then m_text.Append(s)
      End If
    Next
    If m_text.Length > 30 Then m_text.Remove(0, m_text.Length - 30)
    Clear(New Pixel(30, 20, 20))
    DrawString(6, 22, m_text.ToString() & If(CInt(m_t * 2) Mod 2 = 0, "_", " "), Presets.Yellow, 2)
    DrawString(2, ScreenHeight - 10, $"mouse {GetMouseX()},{GetMouseY()}  type, backspace", New Pixel(120, 120, 140))
    Return True
  End Function

End Class
