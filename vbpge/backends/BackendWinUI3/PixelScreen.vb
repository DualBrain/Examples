Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.WindowsRuntime
Imports Microsoft.UI.Xaml
Imports Microsoft.UI.Xaml.Controls
Imports Microsoft.UI.Xaml.Media
Imports Microsoft.UI.Xaml.Media.Imaging
Imports VbPixelGameEngine

''' <summary>
''' A control that shows the engine's screen. It is the only part of the backend that draws, and it can be put anywhere in a WinUI
''' layout next to ordinary controls: <see cref="Show"/> gives it a frame, and WinUI draws it with the rest of the UI.
''' </summary>
''' <remarks>
''' WinUI's <c>Image</c> smooths what it stretches, which blurs pixel art, and it has no setting for nearest neighbor sampling. So the
''' stretching is done here instead: the frame is scaled up by whole pixels into a <c>WriteableBitmap</c> that is exactly as big as
''' the picture will be on the display, and the <c>Image</c> shows that at its own size, so there is nothing left for it to smooth.
''' WinUI sizes things in device independent units and the engine counts pixels, so the image is sized in pixels divided by the scale.
''' </remarks>
<WinRT.WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides"), WinRT.WinRTExposedType(GetType(PixelScreenTypeDetails))>
Friend NotInheritable Class PixelScreen
  Inherits Grid

  Private ReadOnly m_image As New Image With {.Stretch = Stretch.None, .HorizontalAlignment = HorizontalAlignment.Left, .VerticalAlignment = VerticalAlignment.Top}
  Private m_bitmap As WriteableBitmap
  Private m_pixels As UInteger()
  Private m_columns As Integer()

  Public Sub New()
    ' The letterbox (what the screen does not fill) is black. The grid is also what the pointer events come from, since an image
    ' with nothing in it may not be hit by them.
    Background = New SolidColorBrush(Microsoft.UI.Colors.Black)
    Children.Add(m_image)
  End Sub

  ''' <summary>Scales a frame (RGBA pixels, as the engine makes them) into the bitmap that is shown, at the place the view says.</summary>
  ''' <param name="scale">How many display pixels there are in a unit of WinUI's layout.</param>
  Public Sub Show(frame As Sprite, view As RenderView, scale As Double)

    Dim w = view.ViewWidth
    Dim h = view.ViewHeight
    If w < 1 OrElse h < 1 Then
      Clear()
      Return
    End If

    ' The picture can change size (the window is resized), and then so does the bitmap
    If m_bitmap Is Nothing OrElse m_bitmap.PixelWidth <> w OrElse m_bitmap.PixelHeight <> h Then
      m_bitmap = New WriteableBitmap(w, h)
      m_image.Source = m_bitmap
      ReDim m_pixels(w * h - 1)
      ReDim m_columns(w - 1)
    End If

    ' Which column of the frame each column of the picture shows (nearest neighbor)
    For x = 0 To w - 1
      m_columns(x) = Math.Min(frame.Width - 1, CInt(CLng(x) * frame.Width \ w))
    Next

    ' The engine's pixels are four bytes each, R G B A. The bitmap's are B G R A, so the red and blue swap places.
    Dim source = MemoryMarshal.Cast(Of Pixel, UInteger)(frame.GetData.AsSpan())
    For y = 0 To h - 1
      Dim row = Math.Min(frame.Height - 1, CInt(CLng(y) * frame.Height \ h)) * frame.Width
      Dim target = y * w
      For x = 0 To w - 1
        Dim p = source(row + m_columns(x))
        m_pixels(target + x) = (p And &HFF00FF00UI) Or ((p And &HFFUI) << 16) Or ((p >> 16) And &HFFUI)
      Next
    Next

    Using stream = m_bitmap.PixelBuffer.AsStream()
      stream.Write(MemoryMarshal.AsBytes(m_pixels.AsSpan()))
    End Using
    m_bitmap.Invalidate()

    ' Where the picture goes, in units
    If scale <= 0 Then scale = 1
    m_image.Width = w / scale
    m_image.Height = h / scale
    m_image.Margin = New Thickness(view.ViewX / scale, view.ViewY / scale, 0, 0)
    m_image.Visibility = Visibility.Visible

  End Sub

  ''' <summary>Blanks the screen.</summary>
  Public Sub Clear()
    m_image.Visibility = Visibility.Collapsed
  End Sub

End Class
