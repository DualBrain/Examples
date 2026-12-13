Imports VbPixelGameEngine

''' <summary>Common to every window: an id, counters for what it received, and a header that shows them.</summary>
Friend MustInherit Class ChildWindow
  Inherits PixelGameEngine

  Protected ReadOnly Id As Integer = Hub.NextId()
  Protected ReadOnly Dice As New Random(Environment.TickCount + Id * 7919)
  Protected KeyPresses As Integer
  Protected MouseClicks As Integer
  Protected Frames As Long
  Protected LastKey As String = "-"

  Protected MustOverride ReadOnly Property Kind As String

  Protected Overrides Function OnUserCreate() As Boolean
    AppName = $"{Kind} #{Id}"
    Hub.Opened()
    Hub.Report($"#{Id} {Kind} opened")
    Return Setup()
  End Function

  Protected Overridable Function Setup() As Boolean
    Return True
  End Function

  Protected Overrides Function OnUserDestroy() As Boolean
    Hub.Closed()
    Hub.Report($"#{Id} {Kind} closed")
    Return True
  End Function

  ''' <summary>Counts what this window received, then lets the window do its own thing. Escape closes the window, and so does the launcher closing.</summary>
  Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean
    Frames += 1
    If GetMouse(0).Pressed OrElse GetMouse(1).Pressed Then MouseClicks += 1
    For Each k In GetKeyPressCache()
      KeyPresses += 1
      LastKey = k.ToString()
    Next
    If Hub.Closing OrElse GetKey(Key.ESCAPE).Pressed Then Return False
    Dim keepGoing = Update(elapsedTime)
    DrawHeader()
    Return keepGoing
  End Function

  Protected MustOverride Function Update(elapsedTime As Single) As Boolean

  Private Sub DrawHeader()
    FillRect(0, 0, ScreenWidth, 10, New Pixel(0, 0, 0, 200))
    DrawString(2, 1, $"#{Id} {Kind}  keys:{KeyPresses} clicks:{MouseClicks} last:{LastKey} fps:{GetFPS()}", Presets.White)
  End Sub

End Class
