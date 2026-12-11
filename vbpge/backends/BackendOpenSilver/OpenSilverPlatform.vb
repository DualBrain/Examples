Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media
Imports VbPixelGameEngine
Imports Key = VbPixelGameEngine.PixelGameEngine.Key
Imports OsKey = System.Windows.Input.Key

' An OpenSilver backend for the engine, written entirely outside the library: the library knows nothing about OpenSilver.
' OpenSilver runs Silverlight and WPF style applications in a web browser, on .NET's WebAssembly runtime. The engine's screen
' becomes a PixelScreen page (see PixelScreen.vb), so it is an ordinary piece of an OpenSilver user interface.
'
' A browser cannot block: the page's code has to return so that the browser can draw and deliver events. That is what
' IFrameCallbackDriver is for (the library's own browser backend works the same way): Start returns at once, and each time the
' browser is ready to draw (CompositionTarget.Rendering) the engine is asked for one frame.
'
' Windows, Linux and macOS are all the same here: the program runs in whatever browser opens the page.

''' <summary>The engine in an OpenSilver page. Choose it with <c>game.Backend = OpenSilverPlatform.Backend</c>.</summary>
Friend NotInheritable Class OpenSilverPlatform
  Implements IPlatform, IRenderer, IFrameCallbackDriver, IWindowControl

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("OpenSilver", Function() New OpenSilverPlatform, Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As OpenSilverPlatform

  Private ReadOnly m_keyMap As New Dictionary(Of OsKey, Key)

  Private m_host As IEngineHost
  Private m_page As PixelScreen
  Private m_runner As IFrameRunner
  Private m_finished As Action
  Private m_lastRender As Object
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
    Return m_page IsNot Nothing
  End Function

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
  End Sub

  Public Function CreateWindowPane(x As Integer, y As Integer, ByRef width As Integer, ByRef height As Integer, fullScreen As Boolean) As Boolean Implements IPlatform.CreateWindowPane

    m_page = New PixelScreen()
    Dim surface = m_page.Surface

    AddHandler m_page.KeyDown, Sub(s, e) OnKey(e, True)
    AddHandler m_page.KeyUp, Sub(s, e) OnKey(e, False)
    AddHandler surface.MouseMove, AddressOf OnMouseMove
    AddHandler surface.MouseLeftButtonDown, Sub(s, e)
                                               ' A click gives the keyboard back to the page (after a click elsewhere on the web page, say)
                                               m_page.Focus()
                                               OnMouseButton(e, 0, True)
                                             End Sub
    AddHandler surface.MouseLeftButtonUp, Sub(s, e) OnMouseButton(e, 0, False)
    AddHandler surface.MouseRightButtonDown, Sub(s, e) OnMouseButton(e, 1, True)
    AddHandler surface.MouseRightButtonUp, Sub(s, e) OnMouseButton(e, 1, False)
    AddHandler surface.MouseWheel, AddressOf OnMouseWheel
    AddHandler surface.MouseEnter, Sub(s, e) m_host.UpdateMouseFocus(True)
    AddHandler surface.MouseLeave, Sub(s, e) m_host.UpdateMouseFocus(False)
    AddHandler surface.SizeChanged, Sub(s, e) m_host.UpdateWindowSize(CInt(e.NewSize.Width), CInt(e.NewSize.Height))
    AddHandler m_page.GotFocus, Sub(s, e) m_host.UpdateKeyFocus(True)
    AddHandler m_page.LostFocus, Sub(s, e) m_host.UpdateKeyFocus(False)

    ' The page fills the browser window, so the window is not the size that was asked for: the engine gets the size it really has
    Application.Current.RootVisual = m_page
    ' The window is white unless told otherwise, and it would hide the canvas that the frame is drawn on, which is behind it
    Application.Current.MainWindow.Background = New SolidColorBrush(Colors.Transparent)
    Dim content = Application.Current.Host.Content
    width = CInt(content.ActualWidth)
    height = CInt(content.ActualHeight)
    ' A page takes the keyboard only once it is on the screen (Focus returns False before that), so it asks for it when it has loaded
    AddHandler m_page.Loaded, Sub(s, e) m_page.Focus()
    OpenSilver.Interop.ExecuteJavaScriptVoid("document.title = $0", m_title)

    Return True

  End Function

  Public Sub SetWindowTitle(title As String) Implements IPlatform.SetWindowTitle
    m_title = title
    OpenSilver.Interop.ExecuteJavaScriptVoid("document.title = $0", title)
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Not used: the browser delivers events to the handlers above
  End Sub

  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent
    ' Not used: the browser delivers events to the handlers above
  End Sub

#End Region

#Region "IFrameCallbackDriver"

  Public Sub StartFrames(runner As IFrameRunner, finished As Action) Implements IFrameCallbackDriver.StartFrames
    m_runner = runner
    m_finished = finished
    AddHandler CompositionTarget.Rendering, AddressOf OnRendering
  End Sub

  Private Sub OnRendering(sender As Object, e As EventArgs)
    If Not m_runner.Frame() Then
      ' The engine decided the game is over (OnUserUpdate returned False): stop asking for frames
      RemoveHandler CompositionTarget.Rendering, AddressOf OnRendering
      m_finished()
    End If
  End Sub

#End Region

#Region "Input"

  Private Sub OnKey(e As KeyEventArgs, pressed As Boolean)
    Dim mapped As Key
    If m_keyMap.TryGetValue(e.Key, mapped) Then
      ' The engine makes its own key repeats, and ignores the repeats the browser sends while a key is held
      m_host.UpdateKey(mapped, pressed)
      e.Handled = True   ' so the browser does not also act on it (F11 and Backspace, for two)
    End If
  End Sub

  ' The mouse is reported in pixels of the page
  Private Sub OnMouseMove(sender As Object, e As MouseEventArgs)
    Dim p = e.GetPosition(m_page.Surface)
    m_host.UpdateMouse(CInt(Math.Floor(p.X)), CInt(Math.Floor(p.Y)))
  End Sub

  Private Sub OnMouseButton(e As MouseButtonEventArgs, button As Integer, pressed As Boolean)
    Dim p = e.GetPosition(m_page.Surface)
    m_host.UpdateMouse(CInt(Math.Floor(p.X)), CInt(Math.Floor(p.Y)))
    m_host.UpdateMouseButton(button, pressed)
    e.Handled = True   ' no browser context menu on the right button
  End Sub

  Private Sub OnMouseWheel(sender As Object, e As MouseWheelEventArgs)
    ' One notch is a delta of 120, as the engine counts
    m_host.UpdateMouseWheel(e.Delta)
    e.Handled = True
  End Sub

#End Region

#Region "IRenderer"

  Public Function CreateDevice(platform As IPlatform, screenWidth As Integer, screenHeight As Integer, fullScreen As Boolean, vsync As Boolean) As Boolean Implements IRenderer.CreateDevice
    ' This renderer only draws into its own page. (The browser shows frames in step with the display, so vsync is always on.)
    Return ReferenceEquals(platform, Me) AndAlso m_page IsNot Nothing
  End Function

  Public Sub DestroyDevice() Implements IRenderer.DestroyDevice
  End Sub

  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame
    m_page.Show(frame, view)
  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    m_page?.Clear()
  End Sub

#End Region

#Region "IWindowControl"

  ' The browser's full screen has to be asked for in answer to a key or a click, which a key press is

  Public ReadOnly Property IsFullScreen As Boolean Implements IWindowControl.IsFullScreen
    Get
      Return Application.Current.Host.Content.IsFullScreen
    End Get
  End Property

  Public Sub ToggleFullScreen() Implements IWindowControl.ToggleFullScreen
    Dim content = Application.Current.Host.Content
    content.IsFullScreen = Not content.IsFullScreen
  End Sub

  Public Function GetMonitorSize() As (Width As Integer, Height As Integer) Implements IWindowControl.GetMonitorSize
    Dim content = Application.Current.Host.Content
    Return (CInt(content.ActualWidth), CInt(content.ActualHeight))
  End Function

  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    ' The page is as big as the browser window: nothing to set
  End Sub

#End Region

  ' The keys, named as WPF names them (OpenSilver has the same names), for a US keyboard layout
  Private Sub BuildKeyMap()

    For i = 0 To 25 : m_keyMap(CType(CInt(OsKey.A) + i, OsKey)) = CType(CInt(Key.A) + i, Key) : Next ' A-Z (consecutive in both)
    For i = 0 To 9 : m_keyMap(CType(CInt(OsKey.D0) + i, OsKey)) = CType(CInt(Key.K0) + i, Key) : Next ' 0-9
    For i = 0 To 11 : m_keyMap(CType(CInt(OsKey.F1) + i, OsKey)) = CType(CInt(Key.F1) + i, Key) : Next ' F1-F12
    For i = 0 To 9 : m_keyMap(CType(CInt(OsKey.NumPad0) + i, OsKey)) = CType(CInt(Key.NP0) + i, Key) : Next ' keypad 0-9

    m_keyMap(OsKey.Enter) = Key.ENTER : m_keyMap(OsKey.Escape) = Key.ESCAPE : m_keyMap(OsKey.Back) = Key.BACK
    m_keyMap(OsKey.Tab) = Key.TAB : m_keyMap(OsKey.Space) = Key.SPACE : m_keyMap(OsKey.CapsLock) = Key.CAPS_LOCK
    m_keyMap(OsKey.Scroll) = Key.SCROLL : m_keyMap(OsKey.Pause) = Key.PAUSE : m_keyMap(OsKey.Insert) = Key.INS
    m_keyMap(OsKey.Home) = Key.HOME : m_keyMap(OsKey.PageUp) = Key.PGUP : m_keyMap(OsKey.Delete) = Key.DEL
    m_keyMap(OsKey.End) = Key.END : m_keyMap(OsKey.PageDown) = Key.PGDN
    m_keyMap(OsKey.Right) = Key.RIGHT : m_keyMap(OsKey.Left) = Key.LEFT : m_keyMap(OsKey.Down) = Key.DOWN : m_keyMap(OsKey.Up) = Key.UP
    m_keyMap(OsKey.Divide) = Key.NP_DIV : m_keyMap(OsKey.Multiply) = Key.NP_MUL : m_keyMap(OsKey.Subtract) = Key.NP_SUB
    m_keyMap(OsKey.Add) = Key.NP_ADD : m_keyMap(OsKey.Decimal) = Key.NP_DECIMAL
    m_keyMap(OsKey.Ctrl) = Key.CTRL : m_keyMap(OsKey.Shift) = Key.SHIFT : m_keyMap(OsKey.Alt) = Key.ALT

    m_keyMap(OsKey.OemMinus) = Key.MINUS : m_keyMap(OsKey.OemPlus) = Key.EQUALS
    m_keyMap(OsKey.OemOpenBrackets) = Key.OEM_4 : m_keyMap(OsKey.OemCloseBrackets) = Key.OEM_6 : m_keyMap(OsKey.OemPipe) = Key.OEM_5
    m_keyMap(OsKey.OemSemicolon) = Key.OEM_1 : m_keyMap(OsKey.OemQuotes) = Key.OEM_7 : m_keyMap(OsKey.OemTilde) = Key.OEM_3
    m_keyMap(OsKey.OemComma) = Key.COMMA : m_keyMap(OsKey.OemPeriod) = Key.PERIOD : m_keyMap(OsKey.OemQuestion) = Key.OEM_2

  End Sub

End Class
