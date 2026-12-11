Imports System.Windows
Imports VbPixelGameEngine

' The OpenSilver application. OpenSilver runs Silverlight and WPF style applications (XAML, controls, layout) in a web browser on
' .NET's WebAssembly runtime; the Browser folder holds the page that starts it, and this is what it starts.
'
' This one has no XAML: the engine's screen is a control (see PixelScreen.vb) that the backend puts in the page, where any other
' OpenSilver control could be next to it. Starting the game is all it does.

Public Class App
  Inherits Application

  Private m_game As OpenSilverDemo

  Public Sub New()
    m_game = New OpenSilverDemo
    ' The browser's window is the engine's window: 320 by 200, two to a pixel to begin with, as large as the page lets it be
    If m_game.Construct(320, 200, 2, 2) Then
      m_game.Backend = OpenSilverPlatform.Backend ' <- the only line that is about OpenSilver
      m_game.Start()
    End If
  End Sub

End Class
