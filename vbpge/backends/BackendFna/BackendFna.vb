Imports System.Runtime.InteropServices
Imports Microsoft.Xna.Framework
Imports Microsoft.Xna.Framework.Graphics
Imports Microsoft.Xna.Framework.Input
Imports VbPixelGameEngine
Imports Key = VbPixelGameEngine.PixelGameEngine.Key
Imports XnaColor = Microsoft.Xna.Framework.Color

' An FNA backend for the engine, written entirely outside the library: the library knows nothing about FNA.
' FNA is a free reimplementation of Microsoft's XNA Framework. Its game loop is not used: this backend makes a Game and steps it
' one frame at a time (RunOneFrame) from the engine's own loop, and draws the engine's screen as an XNA texture with a SpriteBatch.
' FNA comes from the FNA.NET NuGet package, a build of FNA that carries its native libraries (SDL3, FNA3D, FAudio) for Windows,
' Linux and macOS.
'
' FNA's window has no position, no icon and no file drops in its public interface, so this backend has no IWindowPlacement,
' IWindowIcon or dropped files; it has what XNA's Game, GraphicsDeviceManager and Keyboard and Mouse classes give.
'
' Everything that touches FNA runs on the engine thread. macOS wants SDL on the main thread instead, so there the backend is
' FnaMainThread (below), which asks the engine to run on the main thread with IFrameDriver.

''' <summary>An FNA window drawn with a SpriteBatch. Choose it with <c>game.Backend = BackendFna.Backend</c>.</summary>
Friend Class BackendFna
  Implements IPlatform, IRenderer, IWindowControl

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("FNA", Function() If(OperatingSystem.IsMacOS(), New FnaMainThread, New BackendFna), Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As BackendFna

  ''' <summary>The XNA Game that gives FNA its window and its events. It does nothing by itself: the backend draws when it is time.</summary>
  Private NotInheritable Class HostGame
    Inherits Game

    Public Draws As Boolean
    Public DrawIt As Action

    ' A frame is only drawn (and shown) when the backend asks for it; the other steps only let FNA look at its events
    Protected Overrides Function BeginDraw() As Boolean
      Return Draws AndAlso MyBase.BeginDraw()
    End Function

    Protected Overrides Sub Draw(gameTime As GameTime)
      DrawIt?.Invoke()
    End Sub

  End Class

  Private ReadOnly m_keyMap As New List(Of KeyValuePair(Of Keys, Key))
  Private ReadOnly m_keyState As New Dictionary(Of Key, Boolean)

  Private m_host As IEngineHost
  Private m_game As HostGame
  Private m_graphics As GraphicsDeviceManager
  Private m_batch As SpriteBatch
  Private m_texture As Texture2D
  Private m_requestedWidth As Integer
  Private m_requestedHeight As Integer
  Private m_fullScreen As Boolean
  Private m_width As Integer
  Private m_height As Integer
  Private m_wheel As Integer
  Private m_focused As Boolean = True
  Private m_mouseInside As Boolean
  Private m_pending As Pixel()
  Private m_pendingView As RenderView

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

    ' The game and its window are made here, on the thread that will also run its events
    Try
      m_game = New HostGame With {.IsFixedTimeStep = False, .IsMouseVisible = True, .DrawIt = AddressOf DrawScreen}
      m_graphics = New GraphicsDeviceManager(m_game) With {
        .PreferredBackBufferWidth = m_requestedWidth,
        .PreferredBackBufferHeight = m_requestedHeight,
        .IsFullScreen = m_fullScreen,
        .SynchronizeWithVerticalRetrace = True
      }
      m_game.Window.AllowUserResizing = True
      m_game.Window.Title = "vbPixelGameEngine"
      AddHandler m_game.Exiting, Sub(s, e) m_host.Terminate()
      AddHandler m_game.Activated, Sub(s, e) m_host.UpdateKeyFocus(True)
      AddHandler m_game.Deactivated, Sub(s, e) m_host.UpdateKeyFocus(False)
      AddHandler m_game.Window.ClientSizeChanged, AddressOf OnClientSizeChanged

      ' The first step makes the window and the graphics device (and so lets CreateDevice use them)
      m_game.RunOneFrame()
      ' FNA's own loop (Game.Run) shows the window before it starts, which stepping by hand does not do, so the window is shown here
      SDL3.SDL.SDL_ShowWindow(m_game.Window.Handle)
    Catch ex As Exception When TypeOf ex Is NoSuitableGraphicsDeviceException OrElse TypeOf ex Is DllNotFoundException OrElse TypeOf ex Is InvalidOperationException
      Console.WriteLine($"FNA could not start: {ex.Message}")
      Return False
    End Try

    ' Tell the engine the size the window really has
    Dim bounds = m_game.Window.ClientBounds
    m_width = bounds.Width
    m_height = bounds.Height
    m_host.UpdateWindowSize(m_width, m_height)

    Return True

  End Function

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
    If m_game IsNot Nothing Then m_game.Dispose()
    m_game = Nothing
  End Sub

  Public Function CreateWindowPane(x As Integer, y As Integer, ByRef width As Integer, ByRef height As Integer, fullScreen As Boolean) As Boolean Implements IPlatform.CreateWindowPane
    ' Only remember what was asked for; the window is created on the engine thread (see ThreadStartUp). FNA picks the window's place itself.
    m_requestedWidth = width
    m_requestedHeight = height
    m_fullScreen = fullScreen
    Return True
  End Function

  Public Sub SetWindowTitle(title As String) Implements IPlatform.SetWindowTitle
    If m_game IsNot Nothing Then m_game.Window.Title = title
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Events are looked at on the engine thread, in HandleSystemEvent
  End Sub

  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent

    If m_game Is Nothing Then Return

    ' A step with nothing drawn: FNA looks at its events (the window, the keyboard, the mouse) and updates their state
    m_game.Draws = False
    m_game.RunOneFrame()

    ' Keys: one engine key is down when any of the XNA keys for it is
    Dim keys = Keyboard.GetState()
    Dim down As New Dictionary(Of Key, Boolean)
    For Each pair In m_keyMap
      If keys.IsKeyDown(pair.Key) Then down(pair.Value) = True
    Next
    For Each pair In m_keyMap
      Dim isDown = down.ContainsKey(pair.Value)
      Dim was As Boolean
      m_keyState.TryGetValue(pair.Value, was)
      If isDown <> was Then
        m_keyState(pair.Value) = isDown
        m_host.UpdateKey(pair.Value, isDown)
      End If
    Next

    ' The mouse: its place in the window, the buttons (the engine finds the edges), the wheel (a running total, 120 to a notch)
    Dim pointer = Mouse.GetState()
    m_host.UpdateMouse(pointer.X, pointer.Y)
    m_host.UpdateMouseButton(0, pointer.LeftButton = ButtonState.Pressed)
    m_host.UpdateMouseButton(1, pointer.RightButton = ButtonState.Pressed)
    m_host.UpdateMouseButton(2, pointer.MiddleButton = ButtonState.Pressed)
    If pointer.ScrollWheelValue <> m_wheel Then
      m_host.UpdateMouseWheel(pointer.ScrollWheelValue - m_wheel)
      m_wheel = pointer.ScrollWheelValue
    End If

    ' FNA says nothing when the pointer enters or leaves the window: look for a change
    Dim inside = pointer.X >= 0 AndAlso pointer.Y >= 0 AndAlso pointer.X < m_width AndAlso pointer.Y < m_height
    If inside <> m_mouseInside Then
      m_mouseInside = inside
      m_host.UpdateMouseFocus(inside)
    End If

  End Sub

  Private Sub OnClientSizeChanged(sender As Object, e As EventArgs)
    Dim bounds = m_game.Window.ClientBounds
    If bounds.Width < 1 OrElse bounds.Height < 1 Then Return
    m_width = bounds.Width
    m_height = bounds.Height
    ' The picture the window shows is as big as the window
    If m_graphics.PreferredBackBufferWidth <> m_width OrElse m_graphics.PreferredBackBufferHeight <> m_height Then
      m_graphics.PreferredBackBufferWidth = m_width
      m_graphics.PreferredBackBufferHeight = m_height
      m_graphics.ApplyChanges()
    End If
    m_host.UpdateWindowSize(m_width, m_height)
  End Sub

#End Region

#Region "IRenderer"

  Public Function CreateDevice(platform As IPlatform, screenWidth As Integer, screenHeight As Integer, fullScreen As Boolean, vsync As Boolean) As Boolean Implements IRenderer.CreateDevice

    ' This renderer only draws into its own window
    If Not ReferenceEquals(platform, Me) OrElse m_game Is Nothing OrElse m_graphics.GraphicsDevice Is Nothing Then Return False

    If m_graphics.SynchronizeWithVerticalRetrace <> vsync Then
      m_graphics.SynchronizeWithVerticalRetrace = vsync
      m_graphics.ApplyChanges()
    End If
    m_batch = New SpriteBatch(m_graphics.GraphicsDevice)
    CreateTexture(screenWidth, screenHeight)
    Return True

  End Function

  Private Sub CreateTexture(width As Integer, height As Integer)
    If m_texture IsNot Nothing Then m_texture.Dispose()
    ' The engine's pixels are the bytes R, G, B, A, which is XNA's Color format
    m_texture = New Texture2D(m_graphics.GraphicsDevice, width, height, False, SurfaceFormat.Color)
  End Sub

  Public Sub DestroyDevice() Implements IRenderer.DestroyDevice
    If m_texture IsNot Nothing Then m_texture.Dispose()
    If m_batch IsNot Nothing Then m_batch.Dispose()
    m_texture = Nothing
    m_batch = Nothing
  End Sub

  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame

    ' The screen size can change while the program runs
    If m_texture Is Nothing OrElse frame.Width <> m_texture.Width OrElse frame.Height <> m_texture.Height Then CreateTexture(frame.Width, frame.Height)
    m_texture.SetData(frame.GetData)

    m_pendingView = view
    m_game.Draws = True
    m_game.RunOneFrame()   ' draws the screen (DrawScreen, from the game's Draw) and shows it
    m_game.Draws = False

  End Sub

  ' The screen fills the view; the rest of the window (the letterbox) stays black
  Private Sub DrawScreen()
    Dim device = m_graphics.GraphicsDevice
    device.Clear(XnaColor.Black)
    If m_pendingView.ViewWidth < 1 OrElse m_pendingView.ViewHeight < 1 Then Return   ' nothing to show: only the black
    m_batch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone)
    m_batch.Draw(m_texture, New Microsoft.Xna.Framework.Rectangle(m_pendingView.ViewX, m_pendingView.ViewY, m_pendingView.ViewWidth, m_pendingView.ViewHeight), XnaColor.White)
    m_batch.End()
  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    If m_game Is Nothing Then Return
    m_pendingView = New RenderView
    m_game.Draws = True
    m_game.RunOneFrame()
    m_game.Draws = False
  End Sub

#End Region

#Region "IWindowControl"

  Public ReadOnly Property IsFullScreen As Boolean Implements IWindowControl.IsFullScreen
    Get
      Return m_graphics IsNot Nothing AndAlso m_graphics.IsFullScreen
    End Get
  End Property

  Public Sub ToggleFullScreen() Implements IWindowControl.ToggleFullScreen
    If m_graphics Is Nothing Then Return
    m_graphics.ToggleFullScreen()
  End Sub

  Public Function GetMonitorSize() As (Width As Integer, Height As Integer) Implements IWindowControl.GetMonitorSize
    Dim mode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode
    Return (mode.Width, mode.Height)
  End Function

  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    If m_graphics Is Nothing Then Return
    m_graphics.PreferredBackBufferWidth = width
    m_graphics.PreferredBackBufferHeight = height
    m_graphics.ApplyChanges()
  End Sub

#End Region

  ' XNA's keys, which are named by what they are on a US keyboard layout
  Private Sub MapKey(xnaKey As Keys, engineKey As Key)
    m_keyMap.Add(New KeyValuePair(Of Keys, Key)(xnaKey, engineKey))
  End Sub

  Private Sub BuildKeyMap()

    For i = 0 To 25 : MapKey(CType(CInt(Keys.A) + i, Keys), CType(CInt(Key.A) + i, Key)) : Next ' A-Z (consecutive in both)
    For i = 0 To 9 : MapKey(CType(CInt(Keys.D0) + i, Keys), CType(CInt(Key.K0) + i, Key)) : Next ' 0-9
    For i = 0 To 11 : MapKey(CType(CInt(Keys.F1) + i, Keys), CType(CInt(Key.F1) + i, Key)) : Next ' F1-F12
    For i = 0 To 9 : MapKey(CType(CInt(Keys.NumPad0) + i, Keys), CType(CInt(Key.NP0) + i, Key)) : Next ' keypad 0-9

    MapKey(Keys.Enter, Key.ENTER) : MapKey(Keys.Escape, Key.ESCAPE) : MapKey(Keys.Back, Key.BACK)
    MapKey(Keys.Tab, Key.TAB) : MapKey(Keys.Space, Key.SPACE) : MapKey(Keys.CapsLock, Key.CAPS_LOCK)
    MapKey(Keys.Scroll, Key.SCROLL) : MapKey(Keys.Pause, Key.PAUSE) : MapKey(Keys.Insert, Key.INS)
    MapKey(Keys.Home, Key.HOME) : MapKey(Keys.PageUp, Key.PGUP) : MapKey(Keys.Delete, Key.DEL)
    MapKey(Keys.End, Key.END) : MapKey(Keys.PageDown, Key.PGDN)
    MapKey(Keys.Right, Key.RIGHT) : MapKey(Keys.Left, Key.LEFT) : MapKey(Keys.Down, Key.DOWN) : MapKey(Keys.Up, Key.UP)
    MapKey(Keys.Divide, Key.NP_DIV) : MapKey(Keys.Multiply, Key.NP_MUL) : MapKey(Keys.Subtract, Key.NP_SUB)
    MapKey(Keys.Add, Key.NP_ADD) : MapKey(Keys.Decimal, Key.NP_DECIMAL)
    MapKey(Keys.LeftControl, Key.CTRL) : MapKey(Keys.RightControl, Key.CTRL)
    MapKey(Keys.LeftShift, Key.SHIFT) : MapKey(Keys.RightShift, Key.SHIFT)
    MapKey(Keys.LeftAlt, Key.ALT) : MapKey(Keys.RightAlt, Key.ALT)

    MapKey(Keys.OemMinus, Key.MINUS) : MapKey(Keys.OemPlus, Key.EQUALS)
    MapKey(Keys.OemOpenBrackets, Key.OEM_4) : MapKey(Keys.OemCloseBrackets, Key.OEM_6) : MapKey(Keys.OemPipe, Key.OEM_5)
    MapKey(Keys.OemSemicolon, Key.OEM_1) : MapKey(Keys.OemQuotes, Key.OEM_7) : MapKey(Keys.OemTilde, Key.OEM_3)
    MapKey(Keys.OemComma, Key.COMMA) : MapKey(Keys.OemPeriod, Key.PERIOD) : MapKey(Keys.OemQuestion, Key.OEM_2)

  End Sub

End Class

''' <summary>
''' The same backend for systems that need SDL on the main thread (macOS): by implementing <see cref="IFrameDriver"/> it makes
''' the engine run the window, the events and the game on one thread.
''' </summary>
Friend NotInheritable Class FnaMainThread
  Inherits BackendFna
  Implements IFrameDriver

  Public Sub RunFrames(runner As IFrameRunner) Implements IFrameDriver.RunFrames
    While runner.Frame()
    End While
  End Sub

End Class
