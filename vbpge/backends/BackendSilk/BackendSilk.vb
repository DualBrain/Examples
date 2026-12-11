Imports System.Numerics
Imports Silk.NET.Input
Imports Silk.NET.Maths
Imports Silk.NET.OpenGL
Imports Silk.NET.Windowing
Imports VbPixelGameEngine
Imports Key = VbPixelGameEngine.PixelGameEngine.Key
Imports SilkKey = Silk.NET.Input.Key

' A Silk.NET backend for the engine, written entirely outside the library: the library knows nothing about Silk.NET.
' It is one class that is both the platform (a Silk.NET window and its input) and the renderer (the frame as an OpenGL texture,
' drawn with a small shader through Silk.NET.OpenGL). Silk.NET comes from NuGet (Silk.NET.Windowing, Input and OpenGL), with GLFW
' underneath, which the packages carry.
'
' Everything that touches the window runs on the engine thread, because a window's events go to the thread that created it.
' macOS wants it on the main thread instead, so there the backend is SilkMainThread (below), which asks the engine to run on
' the main thread with IFrameDriver.

''' <summary>A Silk.NET window drawn with OpenGL 3.3. Choose it with <c>game.Backend = BackendSilk.Backend</c>.</summary>
Friend Class BackendSilk
  Implements IPlatform, IRenderer, IWindowControl, IWindowPlacement

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("Silk.NET", Function() If(OperatingSystem.IsMacOS(), New SilkMainThread, New BackendSilk), Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As BackendSilk

  Private ReadOnly m_keyMap As New Dictionary(Of SilkKey, Key)

  Private m_host As IEngineHost
  Private m_window As IWindow
  Private m_input As IInputContext
  Private m_gl As GL
  Private m_requestedWidth As Integer
  Private m_requestedHeight As Integer
  Private m_x As Integer
  Private m_y As Integer
  Private m_fullScreen As Boolean
  Private m_program As UInteger
  Private m_vao As UInteger
  Private m_texture As UInteger
  Private m_textureWidth As Integer
  Private m_textureHeight As Integer

  Public Sub New()
    s_current = Me
    BuildKeyMap()
  End Sub

#Region "IPlatform"

  Public Function ApplicationStartUp(host As IEngineHost) As Boolean Implements IPlatform.ApplicationStartUp
    m_host = host
    Return True
  End Function

  Public Sub ApplicationCleanUp() Implements IPlatform.ApplicationCleanUp
  End Sub

  Public Function ThreadStartUp() As Boolean Implements IPlatform.ThreadStartUp

    ' The window is made here, on the thread that will also poll its events
    Dim options = WindowOptions.Default
    options.Size = New Vector2D(Of Integer)(m_requestedWidth, m_requestedHeight)
    options.Position = New Vector2D(Of Integer)(m_x, m_y)
    options.Title = "vbPixelGameEngine"
    options.API = New GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.ForwardCompatible, New APIVersion(3, 3))
    options.WindowState = If(m_fullScreen, WindowState.Fullscreen, WindowState.Normal)
    options.IsEventDriven = True      ' the engine decides when a frame is drawn, not the window
    options.ShouldSwapAutomatically = False
    options.VSync = False             ' set again by the renderer, which is the one that is told

    Try
      m_window = Window.Create(options)
      m_window.Initialize()
    Catch ex As Exception When TypeOf ex Is PlatformNotSupportedException OrElse TypeOf ex Is InvalidOperationException
      Console.WriteLine($"Silk.NET could not create the window: {ex.Message}")
      Return False
    End Try

    AddHandler m_window.Closing, Sub() m_host.Terminate()
    AddHandler m_window.Resize, Sub(size) m_host.UpdateWindowSize(size.X, size.Y)
    AddHandler m_window.FocusChanged, Sub(focused) m_host.UpdateKeyFocus(focused)
    AddHandler m_window.FileDrop, Sub(files) m_host.UpdateFilesDropped(files)

    ' Keyboard and mouse come from an input context made from the window
    m_input = m_window.CreateInput()
    For Each keyboard In m_input.Keyboards
      AddHandler keyboard.KeyDown, Sub(kb, key, scancode) OnKey(key, True)
      AddHandler keyboard.KeyUp, Sub(kb, key, scancode) OnKey(key, False)
    Next
    For Each mouse In m_input.Mice
      AddHandler mouse.MouseMove, Sub(m, p) m_host.UpdateMouse(CInt(p.X), CInt(p.Y))
      AddHandler mouse.MouseDown, Sub(m, button) OnMouseButton(button, True)
      AddHandler mouse.MouseUp, Sub(m, button) OnMouseButton(button, False)
      AddHandler mouse.Scroll, Sub(m, wheel) m_host.UpdateMouseWheel(CInt(MathF.Round(wheel.Y * 120.0F)))
    Next

    ' Tell the engine the size the window really has
    m_host.UpdateWindowSize(m_window.Size.X, m_window.Size.Y)

    Return True

  End Function

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
    If m_input IsNot Nothing Then m_input.Dispose()
    If m_window IsNot Nothing Then m_window.Dispose()
    m_input = Nothing
    m_window = Nothing
  End Sub

  Public Function CreateWindowPane(x As Integer, y As Integer, ByRef width As Integer, ByRef height As Integer, fullScreen As Boolean) As Boolean Implements IPlatform.CreateWindowPane
    ' Only remember what was asked for; the window is created on the engine thread (see ThreadStartUp)
    m_x = x
    m_y = y
    m_requestedWidth = width
    m_requestedHeight = height
    m_fullScreen = fullScreen
    Return True
  End Function

  Public Sub SetWindowTitle(title As String) Implements IPlatform.SetWindowTitle
    If m_window IsNot Nothing Then m_window.Title = title
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Events are processed on the engine thread, in HandleSystemEvent
  End Sub

  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent
    ' The handlers above run from here
    If m_window IsNot Nothing Then m_window.DoEvents()
  End Sub

  Private Sub OnKey(key As SilkKey, pressed As Boolean)
    Dim mapped As Key
    If m_keyMap.TryGetValue(key, mapped) Then m_host.UpdateKey(mapped, pressed)
  End Sub

  Private Sub OnMouseButton(button As MouseButton, pressed As Boolean)
    Select Case button
      Case MouseButton.Left : m_host.UpdateMouseButton(0, pressed)
      Case MouseButton.Right : m_host.UpdateMouseButton(1, pressed)
      Case MouseButton.Middle : m_host.UpdateMouseButton(2, pressed)
    End Select
  End Sub

#End Region

#Region "IRenderer"

  ' The screen is a texture drawn as a rectangle that is made from the vertex number alone, so there is no vertex data at all
  Private Const VertexShader As String = "#version 330 core" & vbLf &
    "out vec2 uv;" & vbLf &
    "void main() {" & vbLf &
    "  vec2 p = vec2(float(gl_VertexID & 1), float((gl_VertexID >> 1) & 1));" & vbLf &
    "  uv = vec2(p.x, 1.0 - p.y);" & vbLf &
    "  gl_Position = vec4(p * 2.0 - 1.0, 0.0, 1.0);" & vbLf &
    "}"

  Private Const FragmentShader As String = "#version 330 core" & vbLf &
    "in vec2 uv;" & vbLf &
    "out vec4 color;" & vbLf &
    "uniform sampler2D screen;" & vbLf &
    "void main() { color = vec4(texture(screen, uv).rgb, 1.0); }"

  Public Function CreateDevice(platform As IPlatform, screenWidth As Integer, screenHeight As Integer, fullScreen As Boolean, vsync As Boolean) As Boolean Implements IRenderer.CreateDevice

    ' This renderer only draws into its own window
    If Not ReferenceEquals(platform, Me) OrElse m_window Is Nothing Then Return False

    m_window.MakeCurrent()
    m_gl = GL.GetApi(m_window)
    m_window.VSync = vsync

    Dim vs = CompileShader(ShaderType.VertexShader, VertexShader)
    Dim fs = CompileShader(ShaderType.FragmentShader, FragmentShader)
    If vs = 0UI OrElse fs = 0UI Then Return False
    m_program = m_gl.CreateProgram()
    m_gl.AttachShader(m_program, vs)
    m_gl.AttachShader(m_program, fs)
    m_gl.LinkProgram(m_program)
    m_gl.DeleteShader(vs)
    m_gl.DeleteShader(fs)
    Dim linked As Integer
    m_gl.GetProgram(m_program, ProgramPropertyARB.LinkStatus, linked)
    If linked = 0 Then
      Console.WriteLine($"OpenGL could not link the shader: {m_gl.GetProgramInfoLog(m_program)}")
      Return False
    End If

    ' Core profile wants a vertex array even when there is nothing in it
    m_vao = m_gl.GenVertexArray()
    m_texture = m_gl.GenTexture()
    CreateTexture(screenWidth, screenHeight)
    Return True

  End Function

  Private Function CompileShader(kind As ShaderType, source As String) As UInteger
    Dim shader = m_gl.CreateShader(kind)
    m_gl.ShaderSource(shader, source)
    m_gl.CompileShader(shader)
    Dim ok As Integer
    m_gl.GetShader(shader, ShaderParameterName.CompileStatus, ok)
    If ok = 0 Then
      Console.WriteLine($"OpenGL could not compile the {kind}: {m_gl.GetShaderInfoLog(shader)}")
      Return 0UI
    End If
    Return shader
  End Function

  Private Sub CreateTexture(width As Integer, height As Integer)
    m_gl.BindTexture(TextureTarget.Texture2D, m_texture)
    ' Nearest neighbor, so the pixels stay square. (TexParameterI: Visual Basic cannot pick TexParameter's overload out of the pointer ones, and the I form takes the same whole numbers.)
    m_gl.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, CInt(GLEnum.Nearest))
    m_gl.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, CInt(GLEnum.Nearest))
    m_gl.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, CInt(GLEnum.ClampToEdge))
    m_gl.TexParameterI(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, CInt(GLEnum.ClampToEdge))
    m_textureWidth = 0   ' the first frame fills it in
    m_textureHeight = 0
  End Sub

  Public Sub DestroyDevice() Implements IRenderer.DestroyDevice
    If m_gl Is Nothing Then Return
    If m_texture <> 0UI Then m_gl.DeleteTexture(m_texture)
    If m_vao <> 0UI Then m_gl.DeleteVertexArray(m_vao)
    If m_program <> 0UI Then m_gl.DeleteProgram(m_program)
    m_texture = 0UI
    m_vao = 0UI
    m_program = 0UI
    m_gl.Dispose()
    m_gl = Nothing
  End Sub

  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame

    ' The window's size in pixels (it is more than the window's size on a high resolution display)
    Dim fb = m_window.FramebufferSize
    Dim scale = If(m_window.Size.X > 0, fb.X / CSng(m_window.Size.X), 1.0F)

    ' The screen fills the view; the rest of the window (the letterbox) stays black
    m_gl.Viewport(0, 0, CUInt(fb.X), CUInt(fb.Y))
    m_gl.ClearColor(0.0F, 0.0F, 0.0F, 1.0F)
    m_gl.Clear(ClearBufferMask.ColorBufferBit)

    m_gl.BindTexture(TextureTarget.Texture2D, m_texture)
    m_gl.PixelStore(PixelStoreParameter.UnpackAlignment, 4)

    ' The engine's pixels are the bytes R, G, B, A, which is exactly this format. The first one is where the pointer starts.
    Dim data = frame.GetData
    If frame.Width <> m_textureWidth OrElse frame.Height <> m_textureHeight Then
      m_gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8, CUInt(frame.Width), CUInt(frame.Height), 0, PixelFormat.Rgba, Silk.NET.OpenGL.PixelType.UnsignedByte, data(0))
      m_textureWidth = frame.Width
      m_textureHeight = frame.Height
    Else
      m_gl.TexSubImage2D(TextureTarget.Texture2D, 0, 0, 0, CUInt(frame.Width), CUInt(frame.Height), PixelFormat.Rgba, Silk.NET.OpenGL.PixelType.UnsignedByte, data(0))
    End If

    ' OpenGL counts rows from the bottom; the view is counted from the top
    Dim vw = CInt(view.ViewWidth * scale), vh = CInt(view.ViewHeight * scale)
    m_gl.Viewport(CInt(view.ViewX * scale), fb.Y - CInt(view.ViewY * scale) - vh, CUInt(vw), CUInt(vh))
    m_gl.UseProgram(m_program)
    m_gl.BindVertexArray(m_vao)
    m_gl.DrawArrays(PrimitiveType.TriangleStrip, 0, 4UI)

    m_window.SwapBuffers()

  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    If m_window Is Nothing OrElse m_gl Is Nothing Then Return
    m_gl.ClearColor(0.0F, 0.0F, 0.0F, 1.0F)
    m_gl.Clear(ClearBufferMask.ColorBufferBit)
    m_window.SwapBuffers()
  End Sub

#End Region

#Region "IWindowControl"

  Public ReadOnly Property IsFullScreen As Boolean Implements IWindowControl.IsFullScreen
    Get
      Return m_window IsNot Nothing AndAlso m_window.WindowState = WindowState.Fullscreen
    End Get
  End Property

  Public Sub ToggleFullScreen() Implements IWindowControl.ToggleFullScreen
    If m_window Is Nothing Then Return
    m_window.WindowState = If(IsFullScreen, WindowState.Normal, WindowState.Fullscreen)
  End Sub

  Public Function GetMonitorSize() As (Width As Integer, Height As Integer) Implements IWindowControl.GetMonitorSize
    If m_window Is Nothing OrElse m_window.Monitor Is Nothing Then Return (0, 0)
    Dim bounds = m_window.Monitor.Bounds
    Return (bounds.Size.X, bounds.Size.Y)
  End Function

  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    If m_window IsNot Nothing Then m_window.Size = New Vector2D(Of Integer)(width, height)
  End Sub

#End Region

#Region "IWindowPlacement"

  ' Silk.NET's Position and Size are those of the client area, which is what the engine asks about

  Public Function GetWindowPosition() As (X As Integer, Y As Integer) Implements IWindowPlacement.GetWindowPosition
    If m_window Is Nothing Then Return (0, 0)
    Return (m_window.Position.X, m_window.Position.Y)
  End Function

  Public Function SetWindowPlacement(x As Integer, y As Integer, width As Integer, height As Integer) As Boolean Implements IWindowPlacement.SetWindowPlacement
    If m_window Is Nothing OrElse width < 1 OrElse height < 1 Then Return False
    If IsFullScreen Then ToggleFullScreen()
    m_window.Size = New Vector2D(Of Integer)(width, height)
    m_window.Position = New Vector2D(Of Integer)(x, y)
    Return True
  End Function

  Public Function ShowWindowFrame(show As Boolean) As Boolean Implements IWindowPlacement.ShowWindowFrame
    If m_window Is Nothing Then Return False
    If IsFullScreen Then ToggleFullScreen()
    m_window.WindowBorder = If(show, WindowBorder.Resizable, WindowBorder.Hidden)
    Return True
  End Function

#End Region

  ' Silk.NET cannot say whether Caps Lock or Num Lock is on, and (through VB) has no easy way to set the window icon: this backend leaves out
  ' ILockKeys and IWindowIcon

  ' Silk.NET names keys by what they are on a US keyboard layout (they are GLFW's)
  Private Sub BuildKeyMap()

    For i = 0 To 25 : m_keyMap(CType(CInt(SilkKey.A) + i, SilkKey)) = CType(CInt(Key.A) + i, Key) : Next ' A-Z (consecutive in both)
    For i = 0 To 9 : m_keyMap(CType(CInt(SilkKey.Number0) + i, SilkKey)) = CType(CInt(Key.K0) + i, Key) : Next ' 0-9
    For i = 0 To 11 : m_keyMap(CType(CInt(SilkKey.F1) + i, SilkKey)) = CType(CInt(Key.F1) + i, Key) : Next ' F1-F12
    For i = 0 To 9 : m_keyMap(CType(CInt(SilkKey.Keypad0) + i, SilkKey)) = CType(CInt(Key.NP0) + i, Key) : Next ' keypad 0-9

    m_keyMap(SilkKey.Enter) = Key.ENTER : m_keyMap(SilkKey.KeypadEnter) = Key.ENTER : m_keyMap(SilkKey.Escape) = Key.ESCAPE : m_keyMap(SilkKey.Backspace) = Key.BACK
    m_keyMap(SilkKey.Tab) = Key.TAB : m_keyMap(SilkKey.Space) = Key.SPACE : m_keyMap(SilkKey.CapsLock) = Key.CAPS_LOCK
    m_keyMap(SilkKey.ScrollLock) = Key.SCROLL : m_keyMap(SilkKey.Pause) = Key.PAUSE : m_keyMap(SilkKey.Insert) = Key.INS
    m_keyMap(SilkKey.Home) = Key.HOME : m_keyMap(SilkKey.PageUp) = Key.PGUP : m_keyMap(SilkKey.Delete) = Key.DEL
    m_keyMap(SilkKey.End) = Key.END : m_keyMap(SilkKey.PageDown) = Key.PGDN
    m_keyMap(SilkKey.Right) = Key.RIGHT : m_keyMap(SilkKey.Left) = Key.LEFT : m_keyMap(SilkKey.Down) = Key.DOWN : m_keyMap(SilkKey.Up) = Key.UP
    m_keyMap(SilkKey.KeypadDivide) = Key.NP_DIV : m_keyMap(SilkKey.KeypadMultiply) = Key.NP_MUL : m_keyMap(SilkKey.KeypadSubtract) = Key.NP_SUB
    m_keyMap(SilkKey.KeypadAdd) = Key.NP_ADD : m_keyMap(SilkKey.KeypadDecimal) = Key.NP_DECIMAL
    m_keyMap(SilkKey.ControlLeft) = Key.CTRL : m_keyMap(SilkKey.ControlRight) = Key.CTRL
    m_keyMap(SilkKey.ShiftLeft) = Key.SHIFT : m_keyMap(SilkKey.ShiftRight) = Key.SHIFT
    m_keyMap(SilkKey.AltLeft) = Key.ALT : m_keyMap(SilkKey.AltRight) = Key.ALT

    m_keyMap(SilkKey.Minus) = Key.MINUS : m_keyMap(SilkKey.Equal) = Key.EQUALS
    m_keyMap(SilkKey.LeftBracket) = Key.OEM_4 : m_keyMap(SilkKey.RightBracket) = Key.OEM_6 : m_keyMap(SilkKey.BackSlash) = Key.OEM_5
    m_keyMap(SilkKey.Semicolon) = Key.OEM_1 : m_keyMap(SilkKey.Apostrophe) = Key.OEM_7 : m_keyMap(SilkKey.GraveAccent) = Key.OEM_3
    m_keyMap(SilkKey.Comma) = Key.COMMA : m_keyMap(SilkKey.Period) = Key.PERIOD : m_keyMap(SilkKey.Slash) = Key.OEM_2

  End Sub

End Class

''' <summary>
''' The same backend for systems that need the window on the main thread (macOS): by implementing <see cref="IFrameDriver"/> it makes
''' the engine run the window, the events and the game on one thread. Silk.NET processes its events inside every frame, so the loop is trivial.
''' </summary>
Friend NotInheritable Class SilkMainThread
  Inherits BackendSilk
  Implements IFrameDriver

  Public Sub RunFrames(runner As IFrameRunner) Implements IFrameDriver.RunFrames
    While runner.Frame()
    End While
  End Sub

End Class
