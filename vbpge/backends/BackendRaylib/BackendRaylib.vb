Imports System.Numerics
Imports Raylib_cs
Imports RlColor = Raylib_cs.Color
Imports VbPixelGameEngine
Imports Key = VbPixelGameEngine.PixelGameEngine.Key

' A Raylib backend for the engine, written entirely outside the library: the library knows nothing about Raylib.
' It is one class that is both the platform (window and input) and the renderer (a Raylib texture drawn into the window).
' Raylib comes from the Raylib-cs NuGet package, which carries the native library for Windows, Linux and macOS.
'
' Raylib has no events to subscribe to: it reads the keyboard and mouse once a frame (inside EndDrawing), so the platform
' looks at the state in HandleSystemEvent and tells the engine what changed since last time.
' Everything that touches Raylib runs on the engine thread, because a window's events go to the thread that created it.
' macOS wants it on the main thread instead, so there the backend is RaylibMainThread (below), which asks the engine to
' run on the main thread with IFrameDriver.

''' <summary>A Raylib window. Choose it with <c>game.Backend = BackendRaylib.Backend</c>.</summary>
Friend Class BackendRaylib
  Implements IPlatform, IRenderer, IWindowControl, IWindowPlacement, IWindowIcon

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("Raylib", Function() If(OperatingSystem.IsMacOS(), New RaylibMainThread, New BackendRaylib), Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As BackendRaylib

  ' Raylib answers with its own boolean type, which Visual Basic will not use in a condition on its own
  Private Shared Function Yes(value As [CBool]) As Boolean
    Return value
  End Function

  ' Raylib's keys, and the engine key each one is. Both shift keys are the engine's SHIFT, so a key can have several.
  Private ReadOnly m_keyMap As New List(Of KeyValuePair(Of KeyboardKey, Key))
  Private ReadOnly m_keyState As New Dictionary(Of Key, Boolean)

  Private m_host As IEngineHost
  Private m_open As Boolean
  Private m_texture As Texture2D
  Private m_hasTexture As Boolean
  Private m_requestedWidth As Integer
  Private m_requestedHeight As Integer
  Private m_x As Integer
  Private m_y As Integer
  Private m_fullScreen As Boolean
  Private m_width As Integer
  Private m_height As Integer
  Private m_focused As Boolean = True
  Private m_mouseInside As Boolean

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

    ' The window is made here, on the thread that will also poll its input
    Raylib.SetTraceLogLevel(TraceLogLevel.Warning)
    Raylib.SetConfigFlags(ConfigFlags.ResizableWindow)
    Raylib.InitWindow(m_requestedWidth, m_requestedHeight, "vbPixelGameEngine")
    If Not Yes(Raylib.IsWindowReady()) Then
      Console.WriteLine("Raylib could not create the window")
      Return False
    End If
    m_open = True

    ' The engine decides when to quit: Escape is a key like any other
    Raylib.SetExitKey(KeyboardKey.Null)
    Raylib.SetWindowPosition(m_x, m_y)
    If m_fullScreen Then Raylib.ToggleBorderlessWindowed()

    SetWindowIcon(m_host.WindowIcon)

    ' Tell the engine the size the window really has
    m_width = Raylib.GetScreenWidth()
    m_height = Raylib.GetScreenHeight()
    m_host.UpdateWindowSize(m_width, m_height)

    Return True

  End Function

  ' A window made by a backend has no icon unless the backend sets one; this one passes on the application's (SetWindowIcon)
  ' through EngineIcon.RenderFor, which draws the engine's own (the three blocks of the logo) when there is none.
  Public Sub SetWindowIcon(icon As Sprite) Implements IWindowIcon.SetWindowIcon
    If Not m_open Then Return
    Const size = 64
    Dim rgba = EngineIcon.RenderFor(icon, size)   ' R, G, B, A bytes
    Dim image = Raylib.GenImageColor(size, size, RlColor.Blank)
    For y = 0 To size - 1
      For x = 0 To size - 1
        Dim i = (y * size + x) * 4
        Raylib.ImageDrawPixel(image, x, y, New RlColor(rgba(i), rgba(i + 1), rgba(i + 2), rgba(i + 3)))
      Next
    Next
    Raylib.SetWindowIcon(image) ' Raylib copies it
    Raylib.UnloadImage(image)
  End Sub

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
    If m_open Then Raylib.CloseWindow()
    m_open = False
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
    If m_open Then Raylib.SetWindowTitle(title)
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Raylib reads its input inside EndDrawing (see DisplayFrame); the state is looked at in HandleSystemEvent
  End Sub

  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent

    If Not m_open Then Return

    If Yes(Raylib.WindowShouldClose()) Then m_host.Terminate()

    ' Keys: one engine key is down when any of the Raylib keys for it is
    Dim down As New Dictionary(Of Key, Boolean)
    For Each pair In m_keyMap
      If Yes(Raylib.IsKeyDown(pair.Key)) Then down(pair.Value) = True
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

    ' The mouse: its place in the window, the buttons (the engine finds the edges), the wheel
    m_host.UpdateMouse(Raylib.GetMouseX(), Raylib.GetMouseY())
    m_host.UpdateMouseButton(0, Yes(Raylib.IsMouseButtonDown(MouseButton.Left)))
    m_host.UpdateMouseButton(1, Yes(Raylib.IsMouseButtonDown(MouseButton.Right)))
    m_host.UpdateMouseButton(2, Yes(Raylib.IsMouseButtonDown(MouseButton.Middle)))
    Dim wheel = Raylib.GetMouseWheelMove()
    If wheel <> 0.0F Then m_host.UpdateMouseWheel(CInt(MathF.Round(wheel * 120.0F)))

    ' Raylib reports no events for these: look for a change
    Dim w = Raylib.GetScreenWidth(), h = Raylib.GetScreenHeight()
    If w <> m_width OrElse h <> m_height Then
      m_width = w
      m_height = h
      m_host.UpdateWindowSize(w, h)
    End If
    Dim focused = Yes(Raylib.IsWindowFocused())
    If focused <> m_focused Then
      m_focused = focused
      m_host.UpdateKeyFocus(focused)
    End If
    Dim inside = Yes(Raylib.IsCursorOnScreen())
    If inside <> m_mouseInside Then
      m_mouseInside = inside
      m_host.UpdateMouseFocus(inside)
    End If

    ' Files dropped on the window, all at once
    If Yes(Raylib.IsFileDropped()) Then
      Dim list = Raylib.LoadDroppedFiles()
      Dim files(CInt(list.Count) - 1) As String
      For i = 0 To files.Length - 1
        files(i) = list(CUInt(i))
      Next
      Raylib.UnloadDroppedFiles(list)
      If files.Length > 0 Then m_host.UpdateFilesDropped(files)
    End If

  End Sub

#End Region

#Region "IRenderer"

  Public Function CreateDevice(platform As IPlatform, screenWidth As Integer, screenHeight As Integer, fullScreen As Boolean, vsync As Boolean) As Boolean Implements IRenderer.CreateDevice

    ' This renderer only draws into its own window
    If Not ReferenceEquals(platform, Me) OrElse Not m_open Then Return False

    If vsync Then Raylib.SetWindowState(ConfigFlags.VSyncHint)
    Return CreateTexture(screenWidth, screenHeight)

  End Function

  Private Function CreateTexture(width As Integer, height As Integer) As Boolean
    ReleaseTexture()
    ' A blank image of the screen's size is the texture's first contents (R, G, B, A bytes, like the engine's pixels)
    Dim image = Raylib.GenImageColor(width, height, RlColor.Black)
    m_texture = Raylib.LoadTextureFromImage(image)
    Raylib.UnloadImage(image)
    m_hasTexture = m_texture.Id <> 0UI
    ' Nearest neighbor, so the pixels stay square
    If m_hasTexture Then Raylib.SetTextureFilter(m_texture, TextureFilter.Point)
    Return m_hasTexture
  End Function

  Private Sub ReleaseTexture()
    If m_hasTexture Then Raylib.UnloadTexture(m_texture)
    m_hasTexture = False
  End Sub

  Public Sub DestroyDevice() Implements IRenderer.DestroyDevice
    If m_open Then ReleaseTexture()
  End Sub

  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame

    ' The screen size can change while the program runs
    If Not m_hasTexture OrElse frame.Width <> m_texture.Width OrElse frame.Height <> m_texture.Height Then
      If Not CreateTexture(frame.Width, frame.Height) Then Return
    End If

    Raylib.UpdateTexture(m_texture, frame.GetData)

    ' The screen fills the view; the rest of the window (the letterbox) stays black
    Raylib.BeginDrawing()
    Raylib.ClearBackground(RlColor.Black)
    Raylib.DrawTexturePro(m_texture,
                          New Rectangle(0.0F, 0.0F, frame.Width, frame.Height),
                          New Rectangle(view.ViewX, view.ViewY, view.ViewWidth, view.ViewHeight),
                          Vector2.Zero, 0.0F, RlColor.White)
    Raylib.EndDrawing()    ' shows the picture and reads the input for the next frame

  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    If Not m_open Then Return
    Raylib.BeginDrawing()
    Raylib.ClearBackground(RlColor.Black)
    Raylib.EndDrawing()
  End Sub

#End Region

#Region "IWindowControl"

  Public ReadOnly Property IsFullScreen As Boolean Implements IWindowControl.IsFullScreen
    Get
      Return m_open AndAlso Yes(Raylib.IsWindowState(ConfigFlags.BorderlessWindowMode))
    End Get
  End Property

  Public Sub ToggleFullScreen() Implements IWindowControl.ToggleFullScreen
    If m_open Then Raylib.ToggleBorderlessWindowed()
  End Sub

  Public Function GetMonitorSize() As (Width As Integer, Height As Integer) Implements IWindowControl.GetMonitorSize
    If Not m_open Then Return (0, 0)
    Dim monitor = Raylib.GetCurrentMonitor()
    Return (Raylib.GetMonitorWidth(monitor), Raylib.GetMonitorHeight(monitor))
  End Function

  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    If m_open Then Raylib.SetWindowSize(width, height)
  End Sub

#End Region

#Region "IWindowPlacement"

  ' Raylib's window position and size are those of the client area, which is what the engine asks about

  Public Function GetWindowPosition() As (X As Integer, Y As Integer) Implements IWindowPlacement.GetWindowPosition
    If Not m_open Then Return (0, 0)
    Dim p = Raylib.GetWindowPosition()
    Return (CInt(p.X), CInt(p.Y))
  End Function

  Public Function SetWindowPlacement(x As Integer, y As Integer, width As Integer, height As Integer) As Boolean Implements IWindowPlacement.SetWindowPlacement
    If Not m_open OrElse width < 1 OrElse height < 1 Then Return False
    If IsFullScreen Then ToggleFullScreen()
    Raylib.SetWindowSize(width, height)
    Raylib.SetWindowPosition(x, y)
    Return True
  End Function

  Public Function ShowWindowFrame(show As Boolean) As Boolean Implements IWindowPlacement.ShowWindowFrame
    If Not m_open Then Return False
    If IsFullScreen Then ToggleFullScreen()
    If show Then
      Raylib.ClearWindowState(ConfigFlags.UndecoratedWindow)
    Else
      Raylib.SetWindowState(ConfigFlags.UndecoratedWindow)
    End If
    Return True
  End Function

#End Region

  ' Raylib has no lock key state to ask for, so this backend leaves out ILockKeys: the engine then works the lock keys out from the key presses.

  Private Sub MapKey(rayKey As KeyboardKey, engineKey As Key)
    m_keyMap.Add(New KeyValuePair(Of KeyboardKey, Key)(rayKey, engineKey))
  End Sub

  ' Raylib names keys by what they are on a US keyboard layout
  Private Sub BuildKeyMap()

    For i = 0 To 25 : MapKey(CType(CInt(KeyboardKey.A) + i, KeyboardKey), CType(CInt(Key.A) + i, Key)) : Next ' A-Z (consecutive in both)
    Dim digits = {KeyboardKey.One, KeyboardKey.Two, KeyboardKey.Three, KeyboardKey.Four, KeyboardKey.Five, KeyboardKey.Six, KeyboardKey.Seven, KeyboardKey.Eight, KeyboardKey.Nine}
    For i = 0 To 8 : MapKey(digits(i), CType(CInt(Key.K1) + i, Key)) : Next
    MapKey(KeyboardKey.Zero, Key.K0)
    For i = 0 To 11 : MapKey(CType(CInt(KeyboardKey.F1) + i, KeyboardKey), CType(CInt(Key.F1) + i, Key)) : Next ' F1-F12
    Dim pad = {KeyboardKey.Kp1, KeyboardKey.Kp2, KeyboardKey.Kp3, KeyboardKey.Kp4, KeyboardKey.Kp5, KeyboardKey.Kp6, KeyboardKey.Kp7, KeyboardKey.Kp8, KeyboardKey.Kp9}
    For i = 0 To 8 : MapKey(pad(i), CType(CInt(Key.NP1) + i, Key)) : Next
    MapKey(KeyboardKey.Kp0, Key.NP0)

    MapKey(KeyboardKey.Enter, Key.ENTER) : MapKey(KeyboardKey.KpEnter, Key.ENTER)
    MapKey(KeyboardKey.Escape, Key.ESCAPE) : MapKey(KeyboardKey.Backspace, Key.BACK)
    MapKey(KeyboardKey.Tab, Key.TAB) : MapKey(KeyboardKey.Space, Key.SPACE) : MapKey(KeyboardKey.CapsLock, Key.CAPS_LOCK)
    MapKey(KeyboardKey.ScrollLock, Key.SCROLL) : MapKey(KeyboardKey.Pause, Key.PAUSE) : MapKey(KeyboardKey.Insert, Key.INS)
    MapKey(KeyboardKey.Home, Key.HOME) : MapKey(KeyboardKey.PageUp, Key.PGUP) : MapKey(KeyboardKey.Delete, Key.DEL)
    MapKey(KeyboardKey.End, Key.END) : MapKey(KeyboardKey.PageDown, Key.PGDN)
    MapKey(KeyboardKey.Right, Key.RIGHT) : MapKey(KeyboardKey.Left, Key.LEFT) : MapKey(KeyboardKey.Down, Key.DOWN) : MapKey(KeyboardKey.Up, Key.UP)
    MapKey(KeyboardKey.KpDivide, Key.NP_DIV) : MapKey(KeyboardKey.KpMultiply, Key.NP_MUL) : MapKey(KeyboardKey.KpSubtract, Key.NP_SUB)
    MapKey(KeyboardKey.KpAdd, Key.NP_ADD) : MapKey(KeyboardKey.KpDecimal, Key.NP_DECIMAL)
    MapKey(KeyboardKey.LeftControl, Key.CTRL) : MapKey(KeyboardKey.RightControl, Key.CTRL)
    MapKey(KeyboardKey.LeftShift, Key.SHIFT) : MapKey(KeyboardKey.RightShift, Key.SHIFT)
    MapKey(KeyboardKey.LeftAlt, Key.ALT) : MapKey(KeyboardKey.RightAlt, Key.ALT)

    MapKey(KeyboardKey.Minus, Key.MINUS) : MapKey(KeyboardKey.Equal, Key.EQUALS)
    MapKey(KeyboardKey.LeftBracket, Key.OEM_4) : MapKey(KeyboardKey.RightBracket, Key.OEM_6) : MapKey(KeyboardKey.Backslash, Key.OEM_5)
    MapKey(KeyboardKey.Semicolon, Key.OEM_1) : MapKey(KeyboardKey.Apostrophe, Key.OEM_7) : MapKey(KeyboardKey.Grave, Key.OEM_3)
    MapKey(KeyboardKey.Comma, Key.COMMA) : MapKey(KeyboardKey.Period, Key.PERIOD) : MapKey(KeyboardKey.Slash, Key.OEM_2)

  End Sub

End Class

''' <summary>
''' The same backend for systems that need the window on the main thread (macOS): by implementing <see cref="IFrameDriver"/> it makes
''' the engine run the window, the input and the game on one thread. Raylib reads its input inside every frame, so the loop is trivial.
''' </summary>
Friend NotInheritable Class RaylibMainThread
  Inherits BackendRaylib
  Implements IFrameDriver

  Public Sub RunFrames(runner As IFrameRunner) Implements IFrameDriver.RunFrames
    While runner.Frame()
    End While
  End Sub

End Class
