Imports System.Runtime.InteropServices
Imports SkiaSharp
Imports Uno.WinUI.Graphics2DSK
Imports VbPixelGameEngine

''' <summary>
''' A control that shows the engine's screen. It is the only part of the backend that draws, and it can be put anywhere in a WinUI
''' layout next to ordinary controls: <see cref="Show"/> gives it a frame, and Uno draws it with the rest of the UI.
''' </summary>
''' <remarks>
''' WinUI's own <c>Image</c> smooths what it stretches, which blurs pixel art, so this is a SkiaSharp canvas instead
''' (<c>SKCanvasElement</c>): the frame is drawn with nearest neighbor sampling. WinUI sizes things in device independent units and
''' the engine counts pixels, so a view in pixels is divided by the scale of the canvas to get the units it draws in.
''' </remarks>
Friend NotInheritable Class PixelScreen
  Inherits SKCanvasElement

  ' The frame is made on the game's thread and drawn on Uno's render thread, so the two take turns
  Private ReadOnly m_lock As New Object
  Private m_bitmap As SKBitmap
  Private m_view As RenderView
  Private m_bytes As Byte()

  ''' <summary>Copies a frame (RGBA pixels, as the engine makes them) into the bitmap that is drawn, and asks for a redraw.</summary>
  Public Sub Show(frame As Sprite, view As RenderView)

    SyncLock m_lock

      ' The screen size can change while the program runs
      If m_bitmap Is Nothing OrElse m_bitmap.Width <> frame.Width OrElse m_bitmap.Height <> frame.Height Then
        m_bitmap?.Dispose()
        ' The engine's pixels are four bytes each, R G B A, which is what Rgba8888 is
        m_bitmap = New SKBitmap(New SKImageInfo(frame.Width, frame.Height, SKColorType.Rgba8888, SKAlphaType.Opaque))
      End If

      Dim rowBytes = frame.Width * 4
      If m_bytes Is Nothing OrElse m_bytes.Length <> rowBytes * frame.Height Then ReDim m_bytes(rowBytes * frame.Height - 1)
      MemoryMarshal.AsBytes(frame.GetData.AsSpan()).CopyTo(m_bytes)

      Dim pixels = m_bitmap.GetPixels()
      If m_bitmap.RowBytes = rowBytes Then
        Marshal.Copy(m_bytes, 0, pixels, m_bytes.Length)
      Else
        ' The bitmap pads its rows
        For y = 0 To frame.Height - 1
          Marshal.Copy(m_bytes, y * rowBytes, pixels + y * m_bitmap.RowBytes, rowBytes)
        Next
      End If
      m_view = view

    End SyncLock

    Invalidate()

  End Sub

  ''' <summary>Blanks the screen.</summary>
  Public Sub Clear()
    SyncLock m_lock
      m_bitmap?.Dispose()
      m_bitmap = Nothing
    End SyncLock
    Invalidate()
  End Sub

  Protected Overrides Sub RenderOverride(canvas As SKCanvas, area As Windows.Foundation.Size)

    ' The letterbox (what the screen does not fill) is black
    canvas.Clear(SKColors.Black)

    SyncLock m_lock

      If m_bitmap Is Nothing OrElse m_view.ViewWidth < 1 OrElse m_view.ViewHeight < 1 Then Return

      ' The canvas draws in units; the view is in pixels, and the canvas's own scale says how many pixels are in a unit
      Dim pixelsPerUnit = canvas.TotalMatrix.ScaleX
      If pixelsPerUnit <= 0 Then pixelsPerUnit = 1
      Dim target = SKRect.Create(CSng(m_view.ViewX / pixelsPerUnit), CSng(m_view.ViewY / pixelsPerUnit), CSng(m_view.ViewWidth / pixelsPerUnit), CSng(m_view.ViewHeight / pixelsPerUnit))

      Using image = SKImage.FromBitmap(m_bitmap)
        canvas.DrawImage(image, SKRect.Create(0, 0, m_bitmap.Width, m_bitmap.Height), target, New SKSamplingOptions(SKFilterMode.Nearest, SKMipmapMode.None))
      End Using

    End SyncLock

  End Sub

End Class
