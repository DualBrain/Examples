Imports System.Runtime.InteropServices
Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports VbPixelGameEngine
Imports Key = VbPixelGameEngine.PixelGameEngine.Key
Imports WpfKey = System.Windows.Input.Key

' A WPF backend for the engine, written entirely outside the library: the library knows nothing about WPF.
' The engine's screen becomes a PixelScreen control (see PixelScreen.vb) in an ordinary WPF window. WPF is part of .NET on Windows, so
' there is no package to add: the project only says UseWPF. It runs on Windows only.
'
' WPF wants to own the main thread and its dispatcher, and the window and the game have to stay on that one thread. That is what
' IFrameDriver is for: the engine runs everything on the main thread, and RunFrames runs WPF's loop, calling the engine once for each
' frame the display shows (CompositionTarget.Rendering).
'
' No XAML is used: the window and its one control are made in code, which is all this takes.

''' <summary>A WPF window drawn with a bitmap. Choose it with <c>game.Backend = WpfPlatform.Backend</c>.</summary>
Friend NotInheritable Class WpfPlatform
  Implements IPlatform, IRenderer, IFrameDriver, IWindowControl, IWindowPlacement, IWindowIcon, ILockKeys

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("WPF", Function() New WpfPlatform, Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As WpfPlatform

  Private ReadOnly m_keyMap As New Dictionary(Of WpfKey, Key)

  Private m_host As IEngineHost
  Private m_app As Application
  Private m_window As Window
  Private m_screen As PixelScreen
  Private m_runner As IFrameRunner
  Private m_lastRender As TimeSpan = TimeSpan.MinValue
  Private m_fullScreen As Boolean
  Private m_title As String = "vbPixelGameEngine"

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
    Return m_window IsNot Nothing
  End Function

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
    If m_window IsNot Nothing Then m_window.Close()
    m_window = Nothing
  End Sub

  Public Function CreateWindowPane(x As Integer, y As Integer, ByRef width As Integer, ByRef height As Integer, fullScreen As Boolean) As Boolean Implements IPlatform.CreateWindowPane

    ' The application object is made here, but not run: this backend runs the loop itself, from RunFrames
    If Application.Current Is Nothing Then
      m_app = New Application With {.ShutdownMode = ShutdownMode.OnExplicitShutdown}
    Else
      m_app = Application.Current
    End If

    m_screen = New PixelScreen()
    m_window = New Window With {
      .Title = m_title,
      .Content = m_screen,
      .Background = Brushes.Black,
      .WindowStartupLocation = WindowStartupLocation.Manual,
      .ResizeMode = ResizeMode.CanResize,
      .AllowDrop = True
    }
    SetWindowIcon(m_host.WindowIcon)

    AddHandler m_window.Closed, AddressOf OnClosed
    AddHandler m_window.Activated, Sub(s, e) m_host.UpdateKeyFocus(True)
    AddHandler m_window.Deactivated, Sub(s, e) m_host.UpdateKeyFocus(False)
    AddHandler m_window.PreviewKeyDown, Sub(s, e) OnKey(e, True)
    AddHandler m_window.PreviewKeyUp, Sub(s, e) OnKey(e, False)
    AddHandler m_screen.MouseMove, AddressOf OnMouseMove
    AddHandler m_screen.MouseDown, AddressOf OnMouseDown
    AddHandler m_screen.MouseUp, AddressOf OnMouseUp
    AddHandler m_screen.MouseWheel, AddressOf OnMouseWheel
    AddHandler m_screen.MouseEnter, Sub(s, e) m_host.UpdateMouseFocus(True)
    AddHandler m_screen.MouseLeave, Sub(s, e) m_host.UpdateMouseFocus(False)
    AddHandler m_screen.SizeChanged, AddressOf OnScreenSizeChanged
    AddHandler m_window.DragOver, Sub(s, e)
                                    e.Effects = If(e.Data.GetDataPresent(DataFormats.FileDrop), DragDropEffects.Copy, DragDropEffects.None)
                                    e.Handled = True
                                  End Sub
    AddHandler m_window.Drop, AddressOf OnDrop

    ' The window is sized in WPF's units, and its frame takes some, so the window is shown first, then sized so that the part the engine
    ' draws in (the control) has the pixels that were asked for; the engine is told the size it really got.
    Dim scaling = VisualTreeHelper.GetDpi(m_window).DpiScaleX
    m_window.Width = width / scaling + 16
    m_window.Height = height / scaling + 39
    m_window.Show()
    m_window.UpdateLayout()
    If fullScreen Then
      SetFullScreen(True)
    Else
      scaling = m_screen.Scaling
      m_window.Width += width / scaling - m_screen.ActualWidth
      m_window.Height += height / scaling - m_screen.ActualHeight
      m_window.UpdateLayout()
      m_window.Left = x / scaling
      m_window.Top = y / scaling
      width = CInt(Math.Round(m_screen.ActualWidth * scaling))
      height = CInt(Math.Round(m_screen.ActualHeight * scaling))
    End If

    Return True

  End Function

  ' A window made by a backend gets no icon unless it sets one. This one passes on the application's (SetWindowIcon) through
  ' EngineIcon.RenderFor, which draws the engine's own (the three blocks of the logo) when there is none, so no icon file is needed.
  Public Sub SetWindowIcon(icon As Sprite) Implements IWindowIcon.SetWindowIcon
    If m_window Is Nothing Then Return
    Const size = 64
    Dim bytes = EngineIcon.RenderFor(icon, size)   ' R, G, B, A; WPF wants B, G, R, A
    For i = 0 To bytes.Length - 4 Step 4
      Dim r = bytes(i)
      bytes(i) = bytes(i + 2)
      bytes(i + 2) = r
    Next
    Dim bitmap = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgra32, Nothing, bytes, size * 4)
    bitmap.Freeze()
    m_window.Icon = bitmap
  End Sub

  Public Sub SetWindowTitle(title As String) Implements IPlatform.SetWindowTitle
    m_title = title
    If m_window IsNot Nothing Then m_window.Title = title
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Not used: RunFrames runs the loop
  End Sub

  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent
    ' Not used: WPF delivers its events from its own loop, and the handlers above pass them on
  End Sub

#End Region

#Region "IFrameDriver"

  Public Sub RunFrames(runner As IFrameRunner) Implements IFrameDriver.RunFrames

    m_runner = runner

    ' Ask for a frame each time the display is ready for one. The engine decides when the game is over (the user closed the
    ' window, or OnUserUpdate returned False); either way the window is closed and the loop below ends.
    AddHandler CompositionTarget.Rendering, AddressOf OnRendering

    m_app.Run()

    RemoveHandler CompositionTarget.Rendering, AddressOf OnRendering

  End Sub

  Private Sub OnRendering(sender As Object, e As EventArgs)
    ' WPF can say it twice for one frame
    Dim time = CType(e, RenderingEventArgs).RenderingTime
    If time = m_lastRender Then Return
    m_lastRender = time
    If Not m_runner.Frame() Then m_app.Shutdown()
  End Sub

  Private Sub OnClosed(sender As Object, e As EventArgs)
    ' The user closed the window: the engine finishes the frame it is in, and the loop ends
    m_host.Terminate()
    m_app.Shutdown()
  End Sub

#End Region

#Region "Input"

  Private Sub OnKey(e As KeyEventArgs, pressed As Boolean)
    ' Alt keys come as the "system" key, with the real one in SystemKey
    Dim key = If(e.Key = WpfKey.System, e.SystemKey, e.Key)
    Dim mapped As Key
    If m_keyMap.TryGetValue(key, mapped) Then
      ' The engine makes its own key repeats, and ignores the repeats WPF sends while a key is held
      m_host.UpdateKey(mapped, pressed)
      e.Handled = True
    End If
  End Sub

  ' The mouse is reported in pixels of the window, not WPF's units
  Private Sub OnMouseMove(sender As Object, e As MouseEventArgs)
    Dim p = e.GetPosition(m_screen)
    Dim scaling = m_screen.Scaling
    m_host.UpdateMouse(CInt(Math.Floor(p.X * scaling)), CInt(Math.Floor(p.Y * scaling)))
  End Sub

  Private Sub OnMouseDown(sender As Object, e As MouseButtonEventArgs)
    OnMouseMove(sender, e)
    ' Capturing means the release is seen even when the button goes up outside the window
    m_screen.CaptureMouse()
    Select Case e.ChangedButton
      Case MouseButton.Left : m_host.UpdateMouseButton(0, True)
      Case MouseButton.Right : m_host.UpdateMouseButton(1, True)
      Case MouseButton.Middle : m_host.UpdateMouseButton(2, True)
    End Select
  End Sub

  Private Sub OnMouseUp(sender As Object, e As MouseButtonEventArgs)
    Select Case e.ChangedButton
      Case MouseButton.Left : m_host.UpdateMouseButton(0, False)
      Case MouseButton.Right : m_host.UpdateMouseButton(1, False)
      Case MouseButton.Middle : m_host.UpdateMouseButton(2, False)
    End Select
    If e.LeftButton = MouseButtonState.Released AndAlso e.RightButton = MouseButtonState.Released AndAlso e.MiddleButton = MouseButtonState.Released Then m_screen.ReleaseMouseCapture()
  End Sub

  Private Sub OnMouseWheel(sender As Object, e As MouseWheelEventArgs)
    ' WPF already counts 120 to a notch, as the engine does
    m_host.UpdateMouseWheel(e.Delta)
  End Sub

  Private Sub OnDrop(sender As Object, e As DragEventArgs)
    Dim files = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
    If files IsNot Nothing AndAlso files.Length > 0 Then m_host.UpdateFilesDropped(files)
    e.Handled = True
  End Sub

  Private Sub OnScreenSizeChanged(sender As Object, e As SizeChangedEventArgs)
    Dim scaling = m_screen.Scaling
    m_host.UpdateWindowSize(CInt(Math.Round(e.NewSize.Width * scaling)), CInt(Math.Round(e.NewSize.Height * scaling)))
  End Sub

#End Region

#Region "IRenderer"

  Public Function CreateDevice(platform As IPlatform, screenWidth As Integer, screenHeight As Integer, fullScreen As Boolean, vsync As Boolean) As Boolean Implements IRenderer.CreateDevice
    ' This renderer only draws into its own window. (WPF presents in step with the display, so vsync is always on.)
    Return ReferenceEquals(platform, Me) AndAlso m_screen IsNot Nothing
  End Function

  Public Sub DestroyDevice() Implements IRenderer.DestroyDevice
  End Sub

  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame
    m_screen.Show(frame, view)
  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    m_screen?.Clear()
  End Sub

#End Region

#Region "ILockKeys"

  Public Function TryGetLockKeyState(lockKey As LockKey, ByRef isOn As Boolean) As Boolean Implements ILockKeys.TryGetLockKeyState
    Select Case lockKey
      Case LockKey.CapsLock : isOn = Keyboard.IsKeyToggled(WpfKey.CapsLock) : Return True
      Case LockKey.NumLock : isOn = Keyboard.IsKeyToggled(WpfKey.NumLock) : Return True
      Case Else : Return False
    End Select
  End Function

#End Region

#Region "IWindowControl"

  Public ReadOnly Property IsFullScreen As Boolean Implements IWindowControl.IsFullScreen
    Get
      Return m_fullScreen
    End Get
  End Property

  ' WPF has no full screen as such: a window with no frame, maximized, covers the screen (and the taskbar)
  Private Sub SetFullScreen(on_ As Boolean)
    If m_window Is Nothing Then Return
    m_fullScreen = on_
    If on_ Then
      m_window.WindowStyle = WindowStyle.None
      m_window.ResizeMode = ResizeMode.NoResize
      m_window.WindowState = WindowState.Maximized
    Else
      m_window.WindowState = WindowState.Normal
      m_window.WindowStyle = WindowStyle.SingleBorderWindow
      m_window.ResizeMode = ResizeMode.CanResize
    End If
  End Sub

  Public Sub ToggleFullScreen() Implements IWindowControl.ToggleFullScreen
    SetFullScreen(Not m_fullScreen)
  End Sub

  Public Function GetMonitorSize() As (Width As Integer, Height As Integer) Implements IWindowControl.GetMonitorSize
    If m_window Is Nothing Then Return (0, 0)
    Dim scaling = m_screen.Scaling
    Return (CInt(SystemParameters.PrimaryScreenWidth * scaling), CInt(SystemParameters.PrimaryScreenHeight * scaling))
  End Function

  ' Make the part the engine draws in this many pixels: the window grows by what its frame takes
  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    If m_window Is Nothing Then Return
    Dim scaling = m_screen.Scaling
    m_window.Width += width / scaling - m_screen.ActualWidth
    m_window.Height += height / scaling - m_screen.ActualHeight
    m_window.UpdateLayout()
  End Sub

#End Region

#Region "IWindowPlacement"

  ' The game runs on the UI thread here (the platform is an IFrameDriver), so the window can be used directly.

  ' Where the client area (the control that fills the window) is on the screen, in pixels
  Public Function GetWindowPosition() As (X As Integer, Y As Integer) Implements IWindowPlacement.GetWindowPosition
    If m_screen Is Nothing OrElse m_window Is Nothing Then Return (0, 0)
    Dim origin = m_screen.PointToScreen(New Point(0, 0))
    Return (CInt(origin.X), CInt(origin.Y))
  End Function

  Public Function SetWindowPlacement(x As Integer, y As Integer, width As Integer, height As Integer) As Boolean Implements IWindowPlacement.SetWindowPlacement
    If m_window Is Nothing OrElse width < 1 OrElse height < 1 Then Return False
    If m_fullScreen Then SetFullScreen(False)
    SetWindowClientSize(width, height)
    MoveClientTo(x, y)
    Return True
  End Function

  ' Window.Left and Top are where the frame goes, in units: put it there, then correct by how far the client area ended up from where it was asked
  Private Sub MoveClientTo(x As Integer, y As Integer)
    Dim scaling = m_screen.Scaling
    m_window.Left = x / scaling
    m_window.Top = y / scaling
    For attempt = 0 To 2
      Dim actual = GetWindowPosition()
      If actual.X = x AndAlso actual.Y = y Then Exit For
      m_window.Left += (x - actual.X) / scaling
      m_window.Top += (y - actual.Y) / scaling
    Next
  End Sub

  Public Function ShowWindowFrame(show As Boolean) As Boolean Implements IWindowPlacement.ShowWindowFrame
    If m_window Is Nothing Then Return False
    If m_fullScreen Then SetFullScreen(False)
    ' Without its frame the client area keeps its size, and the window moves so that it keeps its place
    Dim before = GetWindowPosition()
    Dim scaling = m_screen.Scaling
    Dim clientWidth = CInt(Math.Round(m_screen.ActualWidth * scaling)), clientHeight = CInt(Math.Round(m_screen.ActualHeight * scaling))
    m_window.WindowStyle = If(show, WindowStyle.SingleBorderWindow, WindowStyle.None)
    m_window.UpdateLayout()
    SetWindowClientSize(clientWidth, clientHeight)
    MoveClientTo(before.X, before.Y)
    Return True
  End Function

#End Region

  ' WPF names keys by what the keyboard layout says they are; the punctuation keys are named for a US layout
  Private Sub BuildKeyMap()

    For i = 0 To 25 : m_keyMap(CType(CInt(WpfKey.A) + i, WpfKey)) = CType(CInt(Key.A) + i, Key) : Next ' A-Z (consecutive in both)
    For i = 0 To 9 : m_keyMap(CType(CInt(WpfKey.D0) + i, WpfKey)) = CType(CInt(Key.K0) + i, Key) : Next ' 0-9
    For i = 0 To 11 : m_keyMap(CType(CInt(WpfKey.F1) + i, WpfKey)) = CType(CInt(Key.F1) + i, Key) : Next ' F1-F12
    For i = 0 To 9 : m_keyMap(CType(CInt(WpfKey.NumPad0) + i, WpfKey)) = CType(CInt(Key.NP0) + i, Key) : Next ' keypad 0-9

    m_keyMap(WpfKey.Return) = Key.ENTER : m_keyMap(WpfKey.Escape) = Key.ESCAPE : m_keyMap(WpfKey.Back) = Key.BACK
    m_keyMap(WpfKey.Tab) = Key.TAB : m_keyMap(WpfKey.Space) = Key.SPACE : m_keyMap(WpfKey.Capital) = Key.CAPS_LOCK
    m_keyMap(WpfKey.Scroll) = Key.SCROLL : m_keyMap(WpfKey.Pause) = Key.PAUSE : m_keyMap(WpfKey.Insert) = Key.INS
    m_keyMap(WpfKey.Home) = Key.HOME : m_keyMap(WpfKey.Prior) = Key.PGUP : m_keyMap(WpfKey.Delete) = Key.DEL
    m_keyMap(WpfKey.End) = Key.END : m_keyMap(WpfKey.Next) = Key.PGDN
    m_keyMap(WpfKey.Right) = Key.RIGHT : m_keyMap(WpfKey.Left) = Key.LEFT : m_keyMap(WpfKey.Down) = Key.DOWN : m_keyMap(WpfKey.Up) = Key.UP
    m_keyMap(WpfKey.Divide) = Key.NP_DIV : m_keyMap(WpfKey.Multiply) = Key.NP_MUL : m_keyMap(WpfKey.Subtract) = Key.NP_SUB
    m_keyMap(WpfKey.Add) = Key.NP_ADD : m_keyMap(WpfKey.Decimal) = Key.NP_DECIMAL
    m_keyMap(WpfKey.LeftCtrl) = Key.CTRL : m_keyMap(WpfKey.RightCtrl) = Key.CTRL
    m_keyMap(WpfKey.LeftShift) = Key.SHIFT : m_keyMap(WpfKey.RightShift) = Key.SHIFT
    m_keyMap(WpfKey.LeftAlt) = Key.ALT : m_keyMap(WpfKey.RightAlt) = Key.ALT

    m_keyMap(WpfKey.OemMinus) = Key.MINUS : m_keyMap(WpfKey.OemPlus) = Key.EQUALS
    m_keyMap(WpfKey.OemOpenBrackets) = Key.OEM_4 : m_keyMap(WpfKey.Oem6) = Key.OEM_6 : m_keyMap(WpfKey.Oem5) = Key.OEM_5
    m_keyMap(WpfKey.Oem1) = Key.OEM_1 : m_keyMap(WpfKey.OemQuotes) = Key.OEM_7 : m_keyMap(WpfKey.OemTilde) = Key.OEM_3
    m_keyMap(WpfKey.OemComma) = Key.COMMA : m_keyMap(WpfKey.OemPeriod) = Key.PERIOD : m_keyMap(WpfKey.OemQuestion) = Key.OEM_2

  End Sub

End Class
