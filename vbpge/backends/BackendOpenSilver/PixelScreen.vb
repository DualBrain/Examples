Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.JavaScript
Imports System.Windows.Controls
Imports System.Windows.Media
Imports VbPixelGameEngine

''' <summary>
''' A page that shows the engine's screen. It is the only part of the backend that draws.
''' </summary>
''' <remarks>
''' OpenSilver has an <c>Image</c> and a <c>WriteableBitmap</c>, but a bitmap that changes sixty times a second is a new picture file
''' each time (a blob the browser has to load), and the browser never finishes loading one before the next arrives. So the frame is
''' drawn on an HTML canvas instead: <c>os-pixels.js</c> makes the canvas, behind OpenSilver's page, and <see cref="Show"/> hands it the
''' frame's bytes. OpenSilver's page above it is transparent and takes the keyboard and mouse. Any OpenSilver control could be
''' added to <see cref="Surface"/>, and it would be drawn over the engine's screen.
''' </remarks>
Friend NotInheritable Class PixelScreen
  Inherits Page

  Private ReadOnly m_canvas As New Canvas With {.Background = New SolidColorBrush(Colors.Transparent)}
  Private m_bytes As Byte()

  ' Visual Basic has no source generators, so the call into the page's JavaScript is made by hand, as the library's own browser
  ' backend does it (BrowserInterop): bind the function once, then fill in an array of arguments (the first two slots are for an
  ' exception and the result) and invoke the binding.
  Private Shared ReadOnly m_present As JSFunctionBinding = JSFunctionBinding.BindJSFunction("globalThis.pgeOs.present", Nothing,
    {JSMarshalerType.Void, JSMarshalerType.Array(JSMarshalerType.Byte), JSMarshalerType.Int32, JSMarshalerType.Int32, JSMarshalerType.Int32,
     JSMarshalerType.Int32, JSMarshalerType.Int32, JSMarshalerType.Int32})
  Private Shared ReadOnly m_clear As JSFunctionBinding = JSFunctionBinding.BindJSFunction("globalThis.pgeOs.clear", Nothing, {JSMarshalerType.Void})

  Public Sub New()
    m_canvas.Background = New SolidColorBrush(Colors.Transparent)
    Background = New SolidColorBrush(Colors.Transparent)
    Content = m_canvas
    IsTabStop = True
  End Sub

  ''' <summary>The canvas that fills the page, for the mouse and the size.</summary>
  Public ReadOnly Property Surface As Canvas
    Get
      Return m_canvas
    End Get
  End Property

  ''' <summary>Hands a frame (RGBA pixels, as the engine makes them) to the canvas, to be drawn where the view says.</summary>
  Public Sub Show(frame As Sprite, view As RenderView)

    ' The engine's pixels are four bytes each, R G B A, which is what a canvas's ImageData is
    Dim size = frame.Width * frame.Height * 4
    If m_bytes Is Nothing OrElse m_bytes.Length <> size Then ReDim m_bytes(size - 1)
    MemoryMarshal.AsBytes(frame.GetData.AsSpan()).CopyTo(m_bytes)

    Dim a(8) As JSMarshalerArgument
    For i = 0 To a.Length - 1
      a(i).Initialize()
    Next
    a(2).ToJS(m_bytes)
    a(3).ToJS(frame.Width)
    a(4).ToJS(frame.Height)
    a(5).ToJS(view.ViewX)
    a(6).ToJS(view.ViewY)
    a(7).ToJS(view.ViewWidth)
    a(8).ToJS(view.ViewHeight)
    JSFunctionBinding.InvokeJS(m_present, a.AsSpan())

  End Sub

  ''' <summary>Blanks the screen.</summary>
  Public Sub Clear()
    Dim a(1) As JSMarshalerArgument
    a(0).Initialize()
    a(1).Initialize()
    JSFunctionBinding.InvokeJS(m_clear, a.AsSpan())
  End Sub

End Class
