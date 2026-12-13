Imports VbPixelGameEngine

' Click adds a ball, space clears.

Friend Class BallsWindow
  Inherits ChildWindow

  Private Class Ball
    Public X, Y, VX, VY As Single
    Public R As Integer
    Public C As Pixel
  End Class

  Private ReadOnly m_balls As New List(Of Ball)

  Protected Overrides ReadOnly Property Kind As String = "Balls"

  Protected Overrides Function Setup() As Boolean
    For i = 1 To 5 : AddBall(Dice.Next(20, ScreenWidth - 20), Dice.Next(20, ScreenHeight - 20)) : Next
    Return True
  End Function

  Private Sub AddBall(x As Single, y As Single)
    m_balls.Add(New Ball With {.X = x, .Y = y, .VX = Dice.Next(-90, 90), .VY = Dice.Next(-90, 90), .R = Dice.Next(4, 10), .C = New Pixel(CByte(Dice.Next(80, 255)), CByte(Dice.Next(80, 255)), CByte(Dice.Next(80, 255)))})
  End Sub

  Protected Overrides Function Update(elapsedTime As Single) As Boolean
    If GetMouse(0).Pressed Then AddBall(GetMouseX(), GetMouseY())
    If GetKey(Key.SPACE).Pressed Then m_balls.Clear()
    Clear(New Pixel(10, 20, 30))
    For Each b In m_balls
      b.VY += 120 * elapsedTime
      b.X += b.VX * elapsedTime : b.Y += b.VY * elapsedTime
      If b.X < b.R Then b.X = b.R : b.VX = Math.Abs(b.VX)
      If b.X > ScreenWidth - b.R Then b.X = ScreenWidth - b.R : b.VX = -Math.Abs(b.VX)
      If b.Y > ScreenHeight - b.R Then b.Y = ScreenHeight - b.R : b.VY = -Math.Abs(b.VY) * 0.95F
      FillCircle(CInt(b.X), CInt(b.Y), b.R, b.C)
    Next
    DrawString(2, ScreenHeight - 10, "click adds a ball, space clears", New Pixel(120, 120, 140))
    Return True
  End Function

End Class
