Imports VbPixelGameEngine

' A window launcher: the main window opens other windows, and each of them is an ordinary vbPixelGameEngine program of its
' own (a PixelGameEngine subclass that is constructed and started like any other), with its own animation and its own
' keyboard and mouse input. This is an exploration of what the library does today when more than one engine lives in one
' process, so every window counts the input it receives and the launcher lists what the windows report.

Friend Module Program

  Sub Main()
    Dim launcher As New Launcher
    If launcher.Construct(360, 200, 2, 2) Then
      launcher.Start()
    End If
  End Sub

End Module
