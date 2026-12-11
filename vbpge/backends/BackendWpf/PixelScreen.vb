Imports System.Runtime.InteropServices
Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports VbPixelGameEngine

''' <summary>
''' A control that shows the engine's screen. It is the only part of the backend that draws, and it can be put anywhere in a
''' WPF window next to ordinary controls: <see cref="Show"/> gives it a frame, and WPF draws it with the rest of the UI.
''' </summary>
''' <remarks>
''' WPF sizes things in device independent units (96 to the inch), and the engine counts pixels, so the control converts: a view in
''' pixels (from <see cref="RenderView"/>) is divided by <see cref="Scaling"/> to get units.
''' </remarks>
Friend NotInheritable Class PixelScreen
  Inherits FrameworkElement

  Private m_bitmap As WriteableBitmap
  Private m_view As RenderView
  Private m_bytes As Byte()

  Public Sub New()
    ' Nearest neighbor, so the pixels stay square
    RenderOptions.SetBitmapScalingMode(Me, BitmapScalingMode.NearestNeighbor)
    ClipToBounds = True
  End Sub

  ''' <summary>Device pixels per unit of WPF's layout (1 on a normal display, 2 on a 200% one).</summary>
  Public ReadOnly Property Scaling As Double
    Get
      Return VisualTreeHelper.GetDpi(Me).DpiScaleX
    End Get
  End Property

  ''' <summary>Copies a frame (RGBA pixels, as the engine makes them) into the bitmap WPF draws, and asks for a redraw.</summary>
  Public Sub Show(frame As Sprite, view As RenderView)

    ' The screen size can change while the program runs
    If m_bitmap Is Nothing OrElse m_bitmap.PixelWidth <> frame.Width OrElse m_bitmap.PixelHeight <> frame.Height Then
      m_bitmap = New WriteableBitmap(frame.Width, frame.Height, 96, 96, PixelFormats.Bgra32, Nothing)
    End If

    ' The engine's pixels are four bytes each, R G B A; WPF has no such format, only B G R A, so the red and blue swap places
    Dim rowBytes = frame.Width * 4
    If m_bytes Is Nothing OrElse m_bytes.Length <> rowBytes * frame.Height Then ReDim m_bytes(rowBytes * frame.Height - 1)
    MemoryMarshal.AsBytes(frame.GetData.AsSpan()).CopyTo(m_bytes)
    For i = 0 To m_bytes.Length - 4 Step 4
      Dim r = m_bytes(i)
      m_bytes(i) = m_bytes(i + 2)
      m_bytes(i + 2) = r
      m_bytes(i + 3) = 255   ' the screen is opaque
    Next
    m_bitmap.WritePixels(New Int32Rect(0, 0, frame.Width, frame.Height), m_bytes, rowBytes, 0)

    m_view = view
    InvalidateVisual()

  End Sub

  ''' <summary>Blanks the screen.</summary>
  Public Sub Clear()
    m_bitmap = Nothing
    InvalidateVisual()
  End Sub

  Protected Overrides Sub OnRender(context As DrawingContext)

    ' The letterbox (what the screen does not fill) is black
    context.DrawRectangle(Brushes.Black, Nothing, New Rect(0, 0, ActualWidth, ActualHeight))
    If m_bitmap Is Nothing Then Return

    Dim unitsPerPixel = 1.0 / Scaling
    context.DrawImage(m_bitmap, New Rect(m_view.ViewX * unitsPerPixel, m_view.ViewY * unitsPerPixel, m_view.ViewWidth * unitsPerPixel, m_view.ViewHeight * unitsPerPixel))

  End Sub

End Class
