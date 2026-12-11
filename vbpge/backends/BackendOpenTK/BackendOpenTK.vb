Imports System.Runtime.InteropServices
Imports OpenTK.Graphics.OpenGL4
Imports OpenTK.Mathematics
Imports OpenTK.Windowing.Common
Imports OpenTK.Windowing.Common.Input
Imports OpenTK.Windowing.Desktop
Imports OpenTK.Windowing.GraphicsLibraryFramework
Imports VbPixelGameEngine
Imports Key = VbPixelGameEngine.PixelGameEngine.Key

' An OpenTK backend for the engine, written entirely outside the library: the library knows nothing about OpenTK.
' It is one class that is both the platform (an OpenTK NativeWindow and its events) and the renderer (the frame as an OpenGL
' texture, drawn with a small shader). OpenTK comes from the OpenTK NuGet package; the windowing is GLFW's, which it carries.
'
' OpenTK (through GLFW) insists on being used from the program's main thread, so this backend implements IFrameDriver: the engine then
' runs the window, its events and the game on the main thread, and RunFrames is the loop that asks for one frame after another.

''' <summary>An OpenTK window drawn with OpenGL 3.3. Choose it with <c>game.Backend = BackendOpenTK.Backend</c>.</summary>
Friend Class BackendOpenTK
  Implements IPlatform, IRenderer, IFrameDriver, IWindowControl, IWindowPlacement, IWindowIcon

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("OpenTK", Function() New BackendOpenTK, Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As BackendOpenTK

  Private ReadOnly m_keyMap As New Dictionary(Of Keys, Key)

  Private m_host As IEngineHost
  Private m_window As NativeWindow
  Private m_requestedWidth As Integer
  Private m_requestedHeight As Integer
  Private m_x As Integer
  Private m_y As Integer
  Private m_fullScreen As Boolean
  Private m_program As Integer
  Private m_vao As Integer
  Private m_texture As Integer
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
    Dim settings As New NativeWindowSettings With {
      .ClientSize = New Vector2i(m_requestedWidth, m_requestedHeight),
      .Title = "vbPixelGameEngine",
      .API = OpenTK.Windowing.Common.ContextAPI.OpenGL,
      .Profile = ContextProfile.Core,
      .APIVersion = New Version(3, 3),
      .WindowState = If(m_fullScreen, WindowState.Fullscreen, WindowState.Normal),
      .StartVisible = False
    }
    Try
      m_window = New NativeWindow(settings)
    Catch ex As Exception When TypeOf ex Is GLFWException OrElse TypeOf ex Is InvalidOperationException
      Console.WriteLine($"OpenTK could not create the window: {ex.Message}")
      Return False
    End Try

    m_window.ClientLocation = New Vector2i(m_x, m_y)
    SetWindowIcon(m_host.WindowIcon)
    m_window.IsVisible = True

    AddHandler m_window.Closing, Sub(e) m_host.Terminate()
    AddHandler m_window.Resize, Sub(e) m_host.UpdateWindowSize(e.Width, e.Height)
    AddHandler m_window.FocusedChanged, Sub(e) m_host.UpdateKeyFocus(e.IsFocused)
    AddHandler m_window.MouseEnter, Sub() m_host.UpdateMouseFocus(True)
    AddHandler m_window.MouseLeave, Sub() m_host.UpdateMouseFocus(False)
    AddHandler m_window.KeyDown, AddressOf OnKeyDown
    AddHandler m_window.KeyUp, AddressOf OnKeyUp
    AddHandler m_window.MouseMove, Sub(e) m_host.UpdateMouse(CInt(e.Position.X), CInt(e.Position.Y))
    AddHandler m_window.MouseDown, Sub(e) OnMouseButton(e.Button, True)
    AddHandler m_window.MouseUp, Sub(e) OnMouseButton(e.Button, False)
    AddHandler m_window.MouseWheel, Sub(e) m_host.UpdateMouseWheel(CInt(MathF.Round(e.OffsetY * 120.0F)))
    AddHandler m_window.FileDrop, Sub(e) m_host.UpdateFilesDropped(e.FileNames)

    ' Tell the engine the size the window really has
    m_host.UpdateWindowSize(m_window.ClientSize.X, m_window.ClientSize.Y)

    Return True

  End Function

  ' A window made by a backend has no icon unless the backend sets one; this one passes on the application's (SetWindowIcon)
  ' through EngineIcon.RenderFor, which draws the engine's own (the three blocks of the logo) when there is none.
  Public Sub SetWindowIcon(icon As Sprite) Implements IWindowIcon.SetWindowIcon
    If m_window Is Nothing Then Return
    Const size = 64
    m_window.Icon = New WindowIcon(New OpenTK.Windowing.Common.Input.Image(size, size, EngineIcon.RenderFor(icon, size)))
  End Sub

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
    If m_window IsNot Nothing Then m_window.Dispose()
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
    ' The handlers above run from here; 0 is "do not wait for an event"
    If m_window IsNot Nothing Then m_window.ProcessEvents(0.0)
  End Sub

  Private Sub OnKeyDown(e As KeyboardKeyEventArgs)
    ' The engine makes its own key repeats
    Dim mapped As Key
    If Not e.IsRepeat AndAlso m_keyMap.TryGetValue(e.Key, mapped) Then m_host.UpdateKey(mapped, True)
  End Sub

  Private Sub OnKeyUp(e As KeyboardKeyEventArgs)
    Dim mapped As Key
    If m_keyMap.TryGetValue(e.Key, mapped) Then m_host.UpdateKey(mapped, False)
  End Sub

  Private Sub OnMouseButton(button As OpenTK.Windowing.GraphicsLibraryFramework.MouseButton, pressed As Boolean)
    Select Case button
      Case OpenTK.Windowing.GraphicsLibraryFramework.MouseButton.Left : m_host.UpdateMouseButton(0, pressed)
      Case OpenTK.Windowing.GraphicsLibraryFramework.MouseButton.Right : m_host.UpdateMouseButton(1, pressed)
      Case OpenTK.Windowing.GraphicsLibraryFramework.MouseButton.Middle : m_host.UpdateMouseButton(2, pressed)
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
    GL.LoadBindings(New GLFWBindingsContext())
    m_window.VSync = If(vsync, VSyncMode.On, VSyncMode.Off)

    Dim vs = CompileShader(ShaderType.VertexShader, VertexShader)
    Dim fs = CompileShader(ShaderType.FragmentShader, FragmentShader)
    If vs = 0 OrElse fs = 0 Then Return False
    m_program = GL.CreateProgram()
    GL.AttachShader(m_program, vs)
    GL.AttachShader(m_program, fs)
    GL.LinkProgram(m_program)
    GL.DeleteShader(vs)
    GL.DeleteShader(fs)
    Dim linked As Integer
    GL.GetProgram(m_program, GetProgramParameterName.LinkStatus, linked)
    If linked = 0 Then
      Console.WriteLine($"OpenGL could not link the shader: {GL.GetProgramInfoLog(m_program)}")
      Return False
    End If

    ' Core profile wants a vertex array even when there is nothing in it
    m_vao = GL.GenVertexArray()
    m_texture = GL.GenTexture()
    CreateTexture(screenWidth, screenHeight)
    Return True

  End Function

  Private Shared Function CompileShader(kind As ShaderType, source As String) As Integer
    Dim shader = GL.CreateShader(kind)
    GL.ShaderSource(shader, source)
    GL.CompileShader(shader)
    Dim ok As Integer
    GL.GetShader(shader, ShaderParameter.CompileStatus, ok)
    If ok = 0 Then
      Console.WriteLine($"OpenGL could not compile the {kind}: {GL.GetShaderInfoLog(shader)}")
      Return 0
    End If
    Return shader
  End Function

  Private Sub CreateTexture(width As Integer, height As Integer)
    GL.BindTexture(TextureTarget.Texture2D, m_texture)
    ' Nearest neighbor, so the pixels stay square
    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, CInt(TextureMinFilter.Nearest))
    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, CInt(TextureMagFilter.Nearest))
    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, CInt(TextureWrapMode.ClampToEdge))
    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, CInt(TextureWrapMode.ClampToEdge))
    ' The engine's pixels are the bytes R, G, B, A, which is exactly this format
    GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba8, width, height, 0, PixelFormat.Rgba, OpenTK.Graphics.OpenGL4.PixelType.UnsignedByte, IntPtr.Zero)
    m_textureWidth = width
    m_textureHeight = height
  End Sub

  Public Sub DestroyDevice() Implements IRenderer.DestroyDevice
    If m_window Is Nothing Then Return
    If m_texture <> 0 Then GL.DeleteTexture(m_texture)
    If m_vao <> 0 Then GL.DeleteVertexArray(m_vao)
    If m_program <> 0 Then GL.DeleteProgram(m_program)
    m_texture = 0
    m_vao = 0
    m_program = 0
  End Sub

  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame

    ' The window's size in pixels (it is more than the client size on a high resolution display)
    Dim fb = m_window.FramebufferSize
    Dim scale = If(m_window.ClientSize.X > 0, fb.X / CSng(m_window.ClientSize.X), 1.0F)

    ' The screen fills the view; the rest of the window (the letterbox) stays black
    GL.Viewport(0, 0, fb.X, fb.Y)
    GL.ClearColor(0.0F, 0.0F, 0.0F, 1.0F)
    GL.Clear(ClearBufferMask.ColorBufferBit)

    GL.BindTexture(TextureTarget.Texture2D, m_texture)
    GL.PixelStore(PixelStoreParameter.UnpackAlignment, 4)

    ' The screen size can change while the program runs
    Dim pixels = GCHandle.Alloc(frame.GetData, GCHandleType.Pinned)
    Try
      If frame.Width <> m_textureWidth OrElse frame.Height <> m_textureHeight Then
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba8, frame.Width, frame.Height, 0, PixelFormat.Rgba, OpenTK.Graphics.OpenGL4.PixelType.UnsignedByte, pixels.AddrOfPinnedObject())
        m_textureWidth = frame.Width
        m_textureHeight = frame.Height
      Else
        GL.TexSubImage2D(TextureTarget.Texture2D, 0, 0, 0, frame.Width, frame.Height, PixelFormat.Rgba, OpenTK.Graphics.OpenGL4.PixelType.UnsignedByte, pixels.AddrOfPinnedObject())
      End If
    Finally
      pixels.Free()
    End Try

    ' OpenGL counts rows from the bottom; the view is counted from the top
    Dim vw = CInt(view.ViewWidth * scale), vh = CInt(view.ViewHeight * scale)
    GL.Viewport(CInt(view.ViewX * scale), fb.Y - CInt(view.ViewY * scale) - vh, vw, vh)
    GL.UseProgram(m_program)
    GL.BindVertexArray(m_vao)
    GL.DrawArrays(PrimitiveType.TriangleStrip, 0, 4)

    m_window.Context.SwapBuffers()

  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    If m_window Is Nothing Then Return
    GL.ClearColor(0.0F, 0.0F, 0.0F, 1.0F)
    GL.Clear(ClearBufferMask.ColorBufferBit)
    m_window.Context.SwapBuffers()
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
    If m_window Is Nothing Then Return (0, 0)
    Dim monitor = Monitors.GetMonitorFromWindow(m_window)
    Return (monitor.HorizontalResolution, monitor.VerticalResolution)
  End Function

  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    If m_window IsNot Nothing Then m_window.ClientSize = New Vector2i(width, height)
  End Sub

#End Region

#Region "IWindowPlacement"

  ' OpenTK's ClientLocation and ClientSize are those of the client area, which is what the engine asks about

  Public Function GetWindowPosition() As (X As Integer, Y As Integer) Implements IWindowPlacement.GetWindowPosition
    If m_window Is Nothing Then Return (0, 0)
    Return (m_window.ClientLocation.X, m_window.ClientLocation.Y)
  End Function

  Public Function SetWindowPlacement(x As Integer, y As Integer, width As Integer, height As Integer) As Boolean Implements IWindowPlacement.SetWindowPlacement
    If m_window Is Nothing OrElse width < 1 OrElse height < 1 Then Return False
    If IsFullScreen Then ToggleFullScreen()
    m_window.ClientSize = New Vector2i(width, height)
    m_window.ClientLocation = New Vector2i(x, y)
    Return True
  End Function

  Public Function ShowWindowFrame(show As Boolean) As Boolean Implements IWindowPlacement.ShowWindowFrame
    If m_window Is Nothing Then Return False
    If IsFullScreen Then ToggleFullScreen()
    m_window.WindowBorder = If(show, WindowBorder.Resizable, WindowBorder.Hidden)
    Return True
  End Function

#End Region

  ' The engine runs the window, its events and the game on the main thread, one frame after another
  Public Sub RunFrames(runner As IFrameRunner) Implements IFrameDriver.RunFrames
    While runner.Frame()
    End While
  End Sub

  ' OpenTK cannot say whether Caps Lock or Num Lock is on, so this backend leaves out ILockKeys

  ' OpenTK names keys by what they are on a US keyboard layout (they are GLFW's)
  Private Sub BuildKeyMap()

    For i = 0 To 25 : m_keyMap(CType(CInt(Keys.A) + i, Keys)) = CType(CInt(Key.A) + i, Key) : Next ' A-Z (consecutive in both)
    For i = 0 To 9 : m_keyMap(CType(CInt(Keys.D0) + i, Keys)) = CType(CInt(Key.K0) + i, Key) : Next ' 0-9
    For i = 0 To 11 : m_keyMap(CType(CInt(Keys.F1) + i, Keys)) = CType(CInt(Key.F1) + i, Key) : Next ' F1-F12
    For i = 0 To 9 : m_keyMap(CType(CInt(Keys.KeyPad0) + i, Keys)) = CType(CInt(Key.NP0) + i, Key) : Next ' keypad 0-9

    m_keyMap(Keys.Enter) = Key.ENTER : m_keyMap(Keys.KeyPadEnter) = Key.ENTER : m_keyMap(Keys.Escape) = Key.ESCAPE : m_keyMap(Keys.Backspace) = Key.BACK
    m_keyMap(Keys.Tab) = Key.TAB : m_keyMap(Keys.Space) = Key.SPACE : m_keyMap(Keys.CapsLock) = Key.CAPS_LOCK
    m_keyMap(Keys.ScrollLock) = Key.SCROLL : m_keyMap(Keys.Pause) = Key.PAUSE : m_keyMap(Keys.Insert) = Key.INS
    m_keyMap(Keys.Home) = Key.HOME : m_keyMap(Keys.PageUp) = Key.PGUP : m_keyMap(Keys.Delete) = Key.DEL
    m_keyMap(Keys.End) = Key.END : m_keyMap(Keys.PageDown) = Key.PGDN
    m_keyMap(Keys.Right) = Key.RIGHT : m_keyMap(Keys.Left) = Key.LEFT : m_keyMap(Keys.Down) = Key.DOWN : m_keyMap(Keys.Up) = Key.UP
    m_keyMap(Keys.KeyPadDivide) = Key.NP_DIV : m_keyMap(Keys.KeyPadMultiply) = Key.NP_MUL : m_keyMap(Keys.KeyPadSubtract) = Key.NP_SUB
    m_keyMap(Keys.KeyPadAdd) = Key.NP_ADD : m_keyMap(Keys.KeyPadDecimal) = Key.NP_DECIMAL
    m_keyMap(Keys.LeftControl) = Key.CTRL : m_keyMap(Keys.RightControl) = Key.CTRL
    m_keyMap(Keys.LeftShift) = Key.SHIFT : m_keyMap(Keys.RightShift) = Key.SHIFT
    m_keyMap(Keys.LeftAlt) = Key.ALT : m_keyMap(Keys.RightAlt) = Key.ALT

    m_keyMap(Keys.Minus) = Key.MINUS : m_keyMap(Keys.Equal) = Key.EQUALS
    m_keyMap(Keys.LeftBracket) = Key.OEM_4 : m_keyMap(Keys.RightBracket) = Key.OEM_6 : m_keyMap(Keys.Backslash) = Key.OEM_5
    m_keyMap(Keys.Semicolon) = Key.OEM_1 : m_keyMap(Keys.Apostrophe) = Key.OEM_7 : m_keyMap(Keys.GraveAccent) = Key.OEM_3
    m_keyMap(Keys.Comma) = Key.COMMA : m_keyMap(Keys.Period) = Key.PERIOD : m_keyMap(Keys.Slash) = Key.OEM_2

  End Sub

End Class
