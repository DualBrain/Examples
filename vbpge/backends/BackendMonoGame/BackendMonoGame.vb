Imports Microsoft.Xna.Framework
Imports Microsoft.Xna.Framework.Graphics
Imports Microsoft.Xna.Framework.Input
Imports VbPixelGameEngine
Imports Key = VbPixelGameEngine.PixelGameEngine.Key
Imports XnaColor = Microsoft.Xna.Framework.Color

' A MonoGame backend for the engine, written entirely outside the library: the library knows nothing about MonoGame.
' MonoGame is a free implementation of Microsoft's XNA Framework. The engine's screen is drawn as an XNA texture with a SpriteBatch.
' MonoGame comes from the MonoGame.Framework.DesktopGL NuGet package (MonoGame on SDL and OpenGL), which carries its native libraries
' for Windows, Linux and macOS.
'
' MonoGame wants to run its own game loop, and its window's events are only looked at inside that loop. That is what IFrameDriver
' is for: the engine runs everything on the main thread, RunFrames runs MonoGame's loop, and each time MonoGame updates the game the
' engine is asked for one frame. The frame is shown by MonoGame's own Draw that follows.

''' <summary>A MonoGame window drawn with a SpriteBatch. Choose it with <c>game.Backend = BackendMonoGame.Backend</c>.</summary>
Friend NotInheritable Class BackendMonoGame
  Implements IPlatform, IRenderer, IFrameDriver, IWindowControl, IWindowPlacement, ILockKeys

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("MonoGame", Function() New BackendMonoGame, Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As BackendMonoGame

  ''' <summary>The XNA Game that gives MonoGame its window and its loop. Each update asks the engine for a frame; each draw shows it.</summary>
  Private NotInheritable Class HostGame
    Inherits Game

    Public Owner As BackendMonoGame

    Protected Overrides Sub Update(gameTime As GameTime)
      Owner.OnUpdate()
    End Sub

    Protected Overrides Sub Draw(gameTime As GameTime)
      Owner.OnDraw()
    End Sub

  End Class

  Private ReadOnly m_keyMap As New List(Of KeyValuePair(Of Keys, Key))
  Private ReadOnly m_keyState As New Dictionary(Of Key, Boolean)

  Private m_host As IEngineHost
  Private m_runner As IFrameRunner
  Private m_game As HostGame
  Private m_graphics As GraphicsDeviceManager
  Private m_batch As SpriteBatch
  Private m_texture As Texture2D
  Private m_width As Integer
  Private m_height As Integer
  Private m_wheel As Integer
  Private m_focused As Boolean = True
  Private m_mouseInside As Boolean
  Private m_view As RenderView
  Private m_resizing As Boolean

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
    Return m_game IsNot Nothing
  End Function

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
    If m_game IsNot Nothing Then m_game.Dispose()
    m_game = Nothing
  End Sub

  Public Function CreateWindowPane(x As Integer, y As Integer, ByRef width As Integer, ByRef height As Integer, fullScreen As Boolean) As Boolean Implements IPlatform.CreateWindowPane

    Try
      m_game = New HostGame With {.Owner = Me, .IsFixedTimeStep = False, .IsMouseVisible = True}
      m_graphics = New GraphicsDeviceManager(m_game) With {
        .PreferredBackBufferWidth = width,
        .PreferredBackBufferHeight = height,
        .IsFullScreen = fullScreen,
        .SynchronizeWithVerticalRetrace = True
      }
      m_game.Window.AllowUserResizing = True
      m_game.Window.Title = "vbPixelGameEngine"
      AddHandler m_game.Exiting, Sub(s, e) m_host.Terminate()
      AddHandler m_game.Activated, Sub(s, e) m_host.UpdateKeyFocus(True)
      AddHandler m_game.Deactivated, Sub(s, e) m_host.UpdateKeyFocus(False)
      AddHandler m_game.Window.ClientSizeChanged, AddressOf OnClientSizeChanged
      AddHandler m_game.Window.FileDrop, Sub(s, e) m_host.UpdateFilesDropped(e.Files)

      ' This makes the window and the graphics device now (otherwise they wait for the game to start), so the renderer can use them
      m_graphics.ApplyChanges()
      If m_graphics.GraphicsDevice Is Nothing Then Return False
    Catch ex As Exception When TypeOf ex Is NoSuitableGraphicsDeviceException OrElse TypeOf ex Is DllNotFoundException OrElse TypeOf ex Is InvalidOperationException
      Console.WriteLine($"MonoGame could not start: {ex.Message}")
      Return False
    End Try

    m_game.Window.Position = New Point(x, y)

    ' Tell the engine the size the window really has
    Dim bounds = m_game.Window.ClientBounds
    m_width = bounds.Width
    m_height = bounds.Height
    width = m_width
    height = m_height
    Return True

  End Function

  Public Sub SetWindowTitle(title As String) Implements IPlatform.SetWindowTitle
    If m_game IsNot Nothing Then m_game.Window.Title = title
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Not used: RunFrames runs MonoGame's loop, which looks at the window's events itself
  End Sub

  ' MonoGame has looked at its events by the time it updates the game (see OnUpdate), so this is where the engine learns what they were
  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent

    If m_game Is Nothing Then Return

    ' Keys: one engine key is down when any of the XNA keys for it is
    Dim pressed = Keyboard.GetState()
    Dim down As New Dictionary(Of Key, Boolean)
    For Each pair In m_keyMap
      If pressed.IsKeyDown(pair.Key) Then down(pair.Value) = True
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

    ' MonoGame says nothing when the pointer enters or leaves the window: look for a change
    Dim inside = pointer.X >= 0 AndAlso pointer.Y >= 0 AndAlso pointer.X < m_width AndAlso pointer.Y < m_height
    If inside <> m_mouseInside Then
      m_mouseInside = inside
      m_host.UpdateMouseFocus(inside)
    End If

  End Sub

  Private Sub OnClientSizeChanged(sender As Object, e As EventArgs)
    If m_resizing Then Return
    Dim bounds = m_game.Window.ClientBounds
    If bounds.Width < 1 OrElse bounds.Height < 1 Then Return
    m_width = bounds.Width
    m_height = bounds.Height
    ' The picture the window shows is as big as the window
    If m_graphics.PreferredBackBufferWidth <> m_width OrElse m_graphics.PreferredBackBufferHeight <> m_height Then
      m_resizing = True
      m_graphics.PreferredBackBufferWidth = m_width
      m_graphics.PreferredBackBufferHeight = m_height
      m_graphics.ApplyChanges()
      m_resizing = False
    End If
    m_host.UpdateWindowSize(m_width, m_height)
  End Sub

#End Region

#Region "IFrameDriver"

  Public Sub RunFrames(runner As IFrameRunner) Implements IFrameDriver.RunFrames
    m_runner = runner
    m_game.Run()      ' returns when the game exits
  End Sub

  ' MonoGame's update: the engine runs a frame (reads the input, runs the game, and calls DisplayFrame below)
  Private Sub OnUpdate()
    If Not m_runner.Frame() Then m_game.Exit()
  End Sub

  ' MonoGame's draw, which comes right after the update: the screen fills the view; the rest of the window (the letterbox) stays black
  Private Sub OnDraw()
    m_graphics.GraphicsDevice.Clear(XnaColor.Black)
    If m_texture Is Nothing OrElse m_view.ViewWidth < 1 OrElse m_view.ViewHeight < 1 Then Return
    m_batch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone)
    m_batch.Draw(m_texture, New Microsoft.Xna.Framework.Rectangle(m_view.ViewX, m_view.ViewY, m_view.ViewWidth, m_view.ViewHeight), XnaColor.White)
    m_batch.End()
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

  ' The frame is only kept here: MonoGame draws it (OnDraw) when it gets to it, straight after this update
  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame

    ' The screen size can change while the program runs
    If m_texture Is Nothing OrElse frame.Width <> m_texture.Width OrElse frame.Height <> m_texture.Height Then CreateTexture(frame.Width, frame.Height)
    m_texture.SetData(frame.GetData)
    m_view = view

  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    m_view = New RenderView   ' nothing to show: only the black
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

#Region "IWindowPlacement"

  ' MonoGame's Position is where the client area is, which is what the engine asks about

  Public Function GetWindowPosition() As (X As Integer, Y As Integer) Implements IWindowPlacement.GetWindowPosition
    If m_game Is Nothing Then Return (0, 0)
    Dim p = m_game.Window.Position
    Return (p.X, p.Y)
  End Function

  Public Function SetWindowPlacement(x As Integer, y As Integer, width As Integer, height As Integer) As Boolean Implements IWindowPlacement.SetWindowPlacement
    If m_game Is Nothing OrElse width < 1 OrElse height < 1 Then Return False
    If IsFullScreen Then ToggleFullScreen()
    SetWindowClientSize(width, height)
    m_game.Window.Position = New Point(x, y)
    Return True
  End Function

  Public Function ShowWindowFrame(show As Boolean) As Boolean Implements IWindowPlacement.ShowWindowFrame
    If m_game Is Nothing Then Return False
    If IsFullScreen Then ToggleFullScreen()
    m_game.Window.IsBorderless = Not show
    Return True
  End Function

#End Region

#Region "ILockKeys"

  Public Function TryGetLockKeyState(lockKey As LockKey, ByRef isOn As Boolean) As Boolean Implements ILockKeys.TryGetLockKeyState
    Dim state = Keyboard.GetState()
    Select Case lockKey
      Case LockKey.CapsLock : isOn = state.CapsLock : Return True
      Case LockKey.NumLock : isOn = state.NumLock : Return True
      Case Else : Return False
    End Select
  End Function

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
