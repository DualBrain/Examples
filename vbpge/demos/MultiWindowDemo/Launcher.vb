Imports VbPixelGameEngine

' The main window. It knows the other windows only by the class to make, and starts each on a thread of its own.

Friend Class Launcher
  Inherits PixelGameEngine

  Private Structure Entry
    Public Key As Key
    Public Caption As String
    Public Make As Func(Of PixelGameEngine)
    Public Width, Height, Pixel As Integer
  End Structure

  Private ReadOnly m_entries As New List(Of Entry)
  Private m_angle As Single

  Friend Sub New()
    AppName = "Launcher"
  End Sub

  Protected Overrides Function OnUserCreate() As Boolean
    m_entries.Add(New Entry With {.Key = Key.K1, .Caption = "Bouncing balls", .Make = Function() New BallsWindow, .Width = 200, .Height = 120, .Pixel = 3})
    m_entries.Add(New Entry With {.Key = Key.K2, .Caption = "Starfield", .Make = Function() New StarsWindow, .Width = 160, .Height = 100, .Pixel = 4})
    m_entries.Add(New Entry With {.Key = Key.K3, .Caption = "Paint", .Make = Function() New PaintWindow, .Width = 220, .Height = 140, .Pixel = 3})
    m_entries.Add(New Entry With {.Key = Key.K4, .Caption = "Typing", .Make = Function() New TypingWindow, .Width = 220, .Height = 80, .Pixel = 3})
    Hub.Report("Launcher ready")
    Return True
  End Function

  ''' <summary>The launcher is the parent: when it closes (Escape or the close button) every other window closes with it. They are asked to end and waited for, so each one runs its own OnUserDestroy before the program exits.</summary>
  Protected Overrides Function OnUserDestroy() As Boolean
    Hub.CloseAll(5000)
    Return True
  End Function

  Protected Overrides Function OnUserUpdate(elapsedTime As Single) As Boolean

    m_angle += elapsedTime
    Clear(New Pixel(20, 24, 40))
    DrawString(8, 6, "Launcher", Presets.Yellow, 2)
    DrawString(120, 10, $"windows open: {Hub.OpenWindows}", Presets.Cyan)

    ' The backend says whether it can run beside other engines; if not, the buttons are greyed out and do nothing
    Dim canOpen = SupportsMultipleEngines()
    If Not canOpen Then DrawString(8, 74, "This backend cannot open more windows", Presets.Red)

    ' Buttons: click one or press its number
    For i = 0 To m_entries.Count - 1
      Dim e = m_entries(i)
      Dim x = 8 + (i Mod 2) * 170
      Dim y = 28 + (i \ 2) * 26
      Dim over = canOpen AndAlso GetMouseX() >= x AndAlso GetMouseX() < x + 164 AndAlso GetMouseY() >= y AndAlso GetMouseY() < y + 22
      FillRect(x, y, 164, 22, If(Not canOpen, New Pixel(36, 36, 44), If(over, New Pixel(70, 90, 150), New Pixel(44, 52, 90))))
      DrawRect(x, y, 164, 22, If(canOpen, New Pixel(120, 140, 200), New Pixel(70, 70, 80)))
      DrawString(x + 6, y + 7, $"{i + 1}  {e.Caption}", If(canOpen, Presets.White, New Pixel(90, 90, 100)))
      If canOpen AndAlso (GetKey(e.Key).Pressed OrElse (over AndAlso GetMouse(0).Pressed)) Then
        WindowStarter.Launch(e.Make, e.Width, e.Height, e.Pixel)
      End If
    Next

    ' Something that moves, to show the launcher keeps animating while the others run
    FillCircle(CInt(330 + Math.Cos(m_angle * 3) * 12), CInt(20 + Math.Sin(m_angle * 3) * 8), 4, Presets.Orange)

    DrawString(8, 86, "Reported by the windows:", New Pixel(200, 200, 120))
    Dim y2 = 98
    For Each line In Hub.Recent()
      DrawString(8, y2, line, New Pixel(170, 170, 190))
      y2 += 10
    Next

    DrawString(8, 190, $"Esc closes this and all windows. fps:{GetFPS()}", New Pixel(110, 110, 130))
    Return Not GetKey(Key.ESCAPE).Pressed

  End Function

End Class
