Imports Android.Content
Imports Android.Graphics
Imports Android.Views
Imports Java.Nio
Imports VbPixelGameEngine

''' <summary>
''' A view that shows the engine's screen. It is the only part of the backend that draws: <see cref="Show"/> gives it a frame and it
''' draws that into its surface, scaled to the letterbox the engine asks for.
''' </summary>
''' <remarks>
''' Android sizes a surface in pixels (not in density independent units), the same as the engine counts them, so the view the engine
''' asks for is used as it is. A <c>Paint</c> with no filtering draws a scaled bitmap with nearest neighbor sampling, so the pixels
''' stay square. The bitmap is <c>Argb8888</c>, which Android keeps in memory as the bytes R, G, B, A: the engine's own order, so a
''' frame is copied in without changing it.
''' </remarks>
Friend NotInheritable Class PixelScreen
  Inherits SurfaceView
  Implements ISurfaceHolderCallback

  Private ReadOnly m_paint As New Paint(PaintFlags.Dither)  ' no FilterBitmap flag: scaling is nearest neighbor
  Private m_bitmap As Bitmap
  Private m_bytes As Byte()
  Private m_surfaceReady As Boolean

  ''' <summary>Raised when the surface changes size, with the new size in pixels.</summary>
  Public Event SurfaceSizeChanged(width As Integer, height As Integer)

  Public Sub New(context As Context)
    MyBase.New(context)
    Holder.AddCallback(Me)
    Focusable = True
    FocusableInTouchMode = True
  End Sub

  Public Sub SurfaceCreated(holder As ISurfaceHolder) Implements ISurfaceHolderCallback.SurfaceCreated
    m_surfaceReady = True
  End Sub

  Public Sub SurfaceChanged(holder As ISurfaceHolder, format As Format, width As Integer, height As Integer) Implements ISurfaceHolderCallback.SurfaceChanged
    RaiseEvent SurfaceSizeChanged(width, height)
  End Sub

  Public Sub SurfaceDestroyed(holder As ISurfaceHolder) Implements ISurfaceHolderCallback.SurfaceDestroyed
    m_surfaceReady = False
  End Sub

  ''' <summary>Draws a frame (RGBA pixels, as the engine makes them) into the surface, in the letterbox the view says.</summary>
  Public Sub Show(frame As Sprite, view As RenderView)

    ' Before the surface exists, or after the app has gone to the background, there is nothing to draw on
    If Not m_surfaceReady Then Return

    ' The screen size can change while the program runs
    If m_bitmap Is Nothing OrElse m_bitmap.Width <> frame.Width OrElse m_bitmap.Height <> frame.Height Then
      m_bitmap?.Dispose()
      m_bitmap = Bitmap.CreateBitmap(frame.Width, frame.Height, Bitmap.Config.Argb8888)
      ReDim m_bytes(frame.Width * frame.Height * 4 - 1)
    End If
    System.Runtime.InteropServices.MemoryMarshal.AsBytes(frame.GetData.AsSpan()).CopyTo(m_bytes)
    Using buffer = ByteBuffer.Wrap(m_bytes)
      m_bitmap.CopyPixelsFromBuffer(buffer)
    End Using

    Dim canvas = Holder.LockCanvas()
    If canvas Is Nothing Then Return
    Try
      ' The letterbox (what the screen does not fill) is black
      canvas.DrawColor(Android.Graphics.Color.Black)
      If view.ViewWidth > 0 AndAlso view.ViewHeight > 0 Then
        canvas.DrawBitmap(m_bitmap,
                          New Rect(0, 0, m_bitmap.Width, m_bitmap.Height),
                          New Rect(view.ViewX, view.ViewY, view.ViewX + view.ViewWidth, view.ViewY + view.ViewHeight),
                          m_paint)
      End If
    Finally
      Holder.UnlockCanvasAndPost(canvas)
    End Try

  End Sub

  ''' <summary>Blanks the screen.</summary>
  Public Sub Clear()
    If Not m_surfaceReady Then Return
    Dim canvas = Holder.LockCanvas()
    If canvas Is Nothing Then Return
    canvas.DrawColor(Android.Graphics.Color.Black)
    Holder.UnlockCanvasAndPost(canvas)
  End Sub

End Class
