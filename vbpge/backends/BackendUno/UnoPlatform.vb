Imports Microsoft.UI.Input
Imports Microsoft.UI.Windowing
Imports Microsoft.UI.Xaml
Imports Microsoft.UI.Xaml.Controls
Imports Microsoft.UI.Xaml.Input
Imports Microsoft.UI.Xaml.Media
Imports Uno.UI.Hosting
Imports VbPixelGameEngine
Imports Windows.ApplicationModel.DataTransfer
Imports Windows.Graphics

' An Uno Platform backend for the engine, written entirely outside the library: the library knows nothing about Uno.
' Uno Platform is WinUI's API (Window, Grid, the pointer and keyboard events) on every platform, drawn with Skia. The engine's screen
' becomes a PixelScreen control (see PixelScreen.vb) in an ordinary WinUI window, so the same code runs wherever Uno's desktop
' runtime does: Windows (a Win32 window) and Linux (X11).
'
' Uno wants to own the main thread and its event loop, and the window and the game have to stay on that one thread. That is what
' IFrameDriver is for (Avalonia, GLUT and SDL on macOS work the same way): the engine runs everything on the main thread, and
' RunFrames runs Uno's loop, calling the engine once for each frame the display shows.
'
' No XAML is used. Uno's XAML needs a code generator that Visual Basic projects do not get, but everything XAML does can be
' written as code, which is all this takes: a window with one control in it.

''' <summary>The application object Uno needs. It makes the window when Uno is ready for it, which is when the loop has started.</summary>
Friend NotInheritable Class PgeApplication
  Inherits Application

  Private ReadOnly m_owner As UnoPlatform

  Public Sub New(owner As UnoPlatform)
    m_owner = owner
  End Sub

  Protected Overrides Sub OnLaunched(args As LaunchActivatedEventArgs)
    m_owner.CreateWindow()
  End Sub

End Class

''' <summary>A WinUI window drawn with a SkiaSharp canvas. Choose it with <c>game.Backend = UnoPlatform.Backend</c>.</summary>
Friend NotInheritable Class UnoPlatform
  Implements IPlatform, IRenderer, IFrameDriver, IWindowControl, IWindowPlacement, ILockKeys

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("Uno Platform", Function() New UnoPlatform, Function() CType(s_current, IRenderer))

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As UnoPlatform

  Private m_host As IEngineHost
  Private m_window As Window
  Private m_root As UserControl
  Private m_screen As PixelScreen
  Private m_runner As IFrameRunner
  Private m_title As String = "vbPixelGameEngine"
  Private m_closing As Boolean

  ' What the engine asked for. The window is only made when Uno has started its loop (see PgeApplication), which is after this
  Private m_x As Integer
  Private m_y As Integer
  Private m_width As Integer
  Private m_height As Integer
  Private m_fullScreen As Boolean

  Public Sub New()
    s_current = Me
  End Sub

#Region "Pixels"

  ' Uno's size and point structures have no constructor that takes the numbers
  Private Shared Function Size32(width As Integer, height As Integer) As SizeInt32
    Return New SizeInt32 With {.Width = width, .Height = height}
  End Function

  Private Shared Function Point32(x As Integer, y As Integer) As PointInt32
    Return New PointInt32 With {.X = x, .Y = y}
  End Function

#End Region

#Region "IPlatform"

  Public Function ApplicationStartUp(host As IEngineHost) As Boolean Implements IPlatform.ApplicationStartUp
    m_host = host
    Return True
  End Function

  Public Sub ApplicationCleanUp() Implements IPlatform.ApplicationCleanUp
  End Sub

  Public Function ThreadStartUp() As Boolean Implements IPlatform.ThreadStartUp
    Return True
  End Function

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
  End Sub

  Public Function CreateWindowPane(x As Integer, y As Integer, ByRef width As Integer, ByRef height As Integer, fullScreen As Boolean) As Boolean Implements IPlatform.CreateWindowPane
    ' Only noted: the window is made by CreateWindow, once Uno is running. It gets the size asked for here, in pixels.
    m_x = x
    m_y = y
    m_width = width
    m_height = height
    m_fullScreen = fullScreen
    Return True
  End Function

  ''' <summary>Makes the window, once Uno is running (called by <see cref="PgeApplication"/>).</summary>
  Friend Sub CreateWindow()

    m_screen = New PixelScreen()

    ' The grid is what the pointer events come from (a canvas control may not be hit by them), and the control around it is what the
    ' keyboard events come from, since only a control can have the focus
    Dim grid As New Grid With {.Background = New SolidColorBrush(Microsoft.UI.Colors.Black), .AllowDrop = True}
    grid.Children.Add(m_screen)
    m_root = New UserControl With {.Content = grid, .IsTabStop = True}

    m_window = New Window With {.Title = m_title, .Content = m_root}

    AddHandler m_window.Closed, AddressOf OnClosed
    AddHandler m_window.Activated, AddressOf OnActivated
    AddHandler m_root.KeyDown, Sub(s, e) OnKey(e, True)
    AddHandler m_root.KeyUp, Sub(s, e) OnKey(e, False)
    AddHandler grid.PointerMoved, AddressOf OnPointerMoved
    AddHandler grid.PointerPressed, AddressOf OnPointerPressed
    AddHandler grid.PointerReleased, AddressOf OnPointerReleased
    AddHandler grid.PointerWheelChanged, AddressOf OnPointerWheel
    AddHandler grid.PointerEntered, Sub(s, e) m_host.UpdateMouseFocus(True)
    AddHandler grid.PointerExited, Sub(s, e) m_host.UpdateMouseFocus(False)
    AddHandler grid.SizeChanged, AddressOf OnScreenSizeChanged

    ' Files dropped on the window go to the engine (OnUserFilesDropped)
    AddHandler grid.DragOver, Sub(s, e) e.AcceptedOperation = If(e.DataView.Contains(StandardDataFormats.StorageItems), DataPackageOperation.Copy, DataPackageOperation.None)
    AddHandler grid.Drop, AddressOf OnDrop

    m_window.Activate()

    ' Window sizes are in pixels, and the client area is the part inside the frame, which is the size the engine asked for
    Dim appWindow = m_window.AppWindow
    ResizeClientArea(m_width, m_height)
    appWindow.Move(Point32(m_x, m_y))
    If m_fullScreen Then appWindow.SetPresenter(AppWindowPresenterKind.FullScreen)

    m_root.Focus(FocusState.Programmatic)

    ' Ask for a frame each time the display is ready for one
    AddHandler CompositionTarget.Rendering, AddressOf OnFrame

  End Sub

  Private Sub OnActivated(sender As Object, e As WindowActivatedEventArgs)
    Dim active = e.WindowActivationState <> WindowActivationState.Deactivated
    m_host.UpdateKeyFocus(active)
    ' The keyboard goes to the window's one control, so it works without a click first
    If active Then m_root.Focus(FocusState.Programmatic)
  End Sub

  Public Sub SetWindowTitle(title As String) Implements IPlatform.SetWindowTitle
    m_title = title
    If m_window IsNot Nothing Then m_window.Title = title
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Not used: RunFrames runs the loop
  End Sub

  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent
    ' Not used: Uno delivers its events from its own loop, and the handlers above pass them on
  End Sub

#End Region

#Region "IFrameDriver"

  Public Sub RunFrames(runner As IFrameRunner) Implements IFrameDriver.RunFrames

    m_runner = runner

    ' Uno's host picks the window system it is on: Win32 on Windows, X11 on Linux. Run does not return until the application ends.
    Try
      Dim hostBuilder = UnoPlatformHostBuilder.Create().App(Function() New PgeApplication(Me))
      If OperatingSystem.IsWindows() Then
        hostBuilder = hostBuilder.UseWin32()
      Else
        hostBuilder = hostBuilder.UseX11()
      End If
      hostBuilder.Build().Run()
    Catch ex As Exception When TypeOf ex Is PlatformNotSupportedException OrElse TypeOf ex Is TypeInitializationException OrElse TypeOf ex Is InvalidOperationException
      Console.WriteLine($"Uno Platform could not start: {ex.Message}")
    End Try

  End Sub

  Private Sub OnFrame(sender As Object, e As Object)
    If m_closing Then Return
    ' The engine decides when the game is over (the user closed the window, or OnUserUpdate returned False)
    If Not m_runner.Frame() Then
      m_closing = True
      m_window.Close()
    End If
  End Sub

  Private Sub OnClosed(sender As Object, e As WindowEventArgs)
    ' The user closed the window: the engine finishes the frame it is in, and the loop ends
    m_closing = True
    RemoveHandler CompositionTarget.Rendering, AddressOf OnFrame
    m_host.Terminate()
    Application.Current.Exit()
  End Sub

#End Region

#Region "Input"

  Private Sub OnKey(e As KeyRoutedEventArgs, pressed As Boolean)
    Dim mapped As VbPixelGameEngine.PixelGameEngine.Key
    If UnoKeys.TryMap(e.Key, mapped) Then
      ' The engine makes its own key repeats, and ignores the repeats WinUI sends while a key is held
      m_host.UpdateKey(mapped, pressed)
      e.Handled = True
    End If
  End Sub

  ' Device pixels per unit of WinUI's layout (1 on a normal display, 2 on a 200% one)
  Private ReadOnly Property Scaling As Double
    Get
      Dim root = m_root?.XamlRoot
      Return If(root Is Nothing, 1.0, root.RasterizationScale)
    End Get
  End Property

  ' The mouse is reported in pixels of the window, not WinUI's units
  Private Function Pixels(e As PointerRoutedEventArgs) As (X As Integer, Y As Integer)
    Dim p = e.GetCurrentPoint(DirectCast(m_root.Content, UIElement)).Position
    Dim scale = Scaling
    Return (CInt(Math.Floor(p.X * scale)), CInt(Math.Floor(p.Y * scale)))
  End Function

  Private Sub OnPointerMoved(sender As Object, e As PointerRoutedEventArgs)
    Dim p = Pixels(e)
    m_host.UpdateMouse(p.X, p.Y)
  End Sub

  Private Sub OnPointerPressed(sender As Object, e As PointerRoutedEventArgs)
    Dim p = Pixels(e)
    m_host.UpdateMouse(p.X, p.Y)
    ' Capturing means the release is seen even when the button goes up outside the window
    DirectCast(sender, UIElement).CapturePointer(e.Pointer)
    ' The keyboard goes where the mouse was clicked, which is the window's one control
    m_root.Focus(FocusState.Pointer)
    Select Case e.GetCurrentPoint(DirectCast(sender, UIElement)).Properties.PointerUpdateKind
      Case PointerUpdateKind.LeftButtonPressed : m_host.UpdateMouseButton(0, True)
      Case PointerUpdateKind.RightButtonPressed : m_host.UpdateMouseButton(1, True)
      Case PointerUpdateKind.MiddleButtonPressed : m_host.UpdateMouseButton(2, True)
    End Select
  End Sub

  Private Sub OnPointerReleased(sender As Object, e As PointerRoutedEventArgs)
    Select Case e.GetCurrentPoint(DirectCast(sender, UIElement)).Properties.PointerUpdateKind
      Case PointerUpdateKind.LeftButtonReleased : m_host.UpdateMouseButton(0, False)
      Case PointerUpdateKind.RightButtonReleased : m_host.UpdateMouseButton(1, False)
      Case PointerUpdateKind.MiddleButtonReleased : m_host.UpdateMouseButton(2, False)
    End Select
    DirectCast(sender, UIElement).ReleasePointerCapture(e.Pointer)
  End Sub

  Private Sub OnPointerWheel(sender As Object, e As PointerRoutedEventArgs)
    ' WinUI counts 120 to a notch too, positive when the wheel turns away from the user
    m_host.UpdateMouseWheel(e.GetCurrentPoint(DirectCast(sender, UIElement)).Properties.MouseWheelDelta)
  End Sub

  Private Async Sub OnDrop(sender As Object, e As DragEventArgs)
    If Not e.DataView.Contains(StandardDataFormats.StorageItems) Then Return
    Dim paths As New List(Of String)
    For Each item In Await e.DataView.GetStorageItemsAsync().AsTask()
      If Not String.IsNullOrEmpty(item.Path) Then paths.Add(item.Path)
    Next
    If paths.Count > 0 Then m_host.UpdateFilesDropped(paths)
  End Sub

  Private Sub OnScreenSizeChanged(sender As Object, e As SizeChangedEventArgs)
    Dim scale = Scaling
    m_host.UpdateWindowSize(CInt(Math.Round(e.NewSize.Width * scale)), CInt(Math.Round(e.NewSize.Height * scale)))
  End Sub

#End Region

#Region "IRenderer"

  Public Function CreateDevice(platform As IPlatform, screenWidth As Integer, screenHeight As Integer, fullScreen As Boolean, vsync As Boolean) As Boolean Implements IRenderer.CreateDevice
    ' This renderer only draws into its own window. (Uno presents in step with the display, so vsync is always on.)
    Return ReferenceEquals(platform, Me)
  End Function

  Public Sub DestroyDevice() Implements IRenderer.DestroyDevice
  End Sub

  Public Sub DisplayFrame(frame As Sprite, view As RenderView) Implements IRenderer.DisplayFrame
    m_screen?.Show(frame, view)
  End Sub

  Public Sub ClearBuffer() Implements IRenderer.ClearBuffer
    m_screen?.Clear()
  End Sub

#End Region

#Region "ILockKeys"

  Public Function TryGetLockKeyState(lockKey As LockKey, ByRef isOn As Boolean) As Boolean Implements ILockKeys.TryGetLockKeyState
    Return LockKeys.TryGet(lockKey, isOn)
  End Function

#End Region

#Region "IWindowControl"

  Public ReadOnly Property IsFullScreen As Boolean Implements IWindowControl.IsFullScreen
    Get
      Return m_window IsNot Nothing AndAlso m_window.AppWindow.Presenter.Kind = AppWindowPresenterKind.FullScreen
    End Get
  End Property

  Public Sub ToggleFullScreen() Implements IWindowControl.ToggleFullScreen
    If m_window Is Nothing Then Return
    m_window.AppWindow.SetPresenter(If(IsFullScreen, AppWindowPresenterKind.Overlapped, AppWindowPresenterKind.FullScreen))
  End Sub

  Public Function GetMonitorSize() As (Width As Integer, Height As Integer) Implements IWindowControl.GetMonitorSize
    If m_window Is Nothing Then Return (0, 0)
    Dim area = DisplayArea.GetFromWindowId(m_window.AppWindow.Id, DisplayAreaFallback.Nearest)
    Return (area.OuterBounds.Width, area.OuterBounds.Height)
  End Function

  ' Gives the client area (the part inside the frame) this many pixels. AppWindow has a ResizeClient, but it does nothing in Uno's
  ' Win32 window yet, so this resizes the window by the width of the frame, which is known from the difference between the two sizes.
  Private Sub ResizeClientArea(width As Integer, height As Integer)
    If m_window Is Nothing Then Return
    Dim appWindow = m_window.AppWindow
    For attempt = 0 To 1
      Dim frameWidth = appWindow.Size.Width - appWindow.ClientSize.Width
      Dim frameHeight = appWindow.Size.Height - appWindow.ClientSize.Height
      appWindow.Resize(Size32(width + frameWidth, height + frameHeight))
      If appWindow.ClientSize.Width = width AndAlso appWindow.ClientSize.Height = height Then Exit For
    Next
  End Sub

  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    ResizeClientArea(width, height)
  End Sub

#End Region

#Region "IWindowPlacement"

  ' The game runs on the UI thread here (the platform is an IFrameDriver), so the window can be used directly.

  ' Where the client area (the control that fills the window) is on the screen, in pixels: the window's position is where its frame
  ' starts, so the frame's left, top and bottom edges are added. The frame is the same width on the left, right and bottom.
  Public Function GetWindowPosition() As (X As Integer, Y As Integer) Implements IWindowPlacement.GetWindowPosition
    If m_window Is Nothing Then Return (0, 0)
    Dim appWindow = m_window.AppWindow
    Dim border = (appWindow.Size.Width - appWindow.ClientSize.Width) \ 2
    Dim titleBar = appWindow.Size.Height - appWindow.ClientSize.Height - border * 2
    Return (appWindow.Position.X + border, appWindow.Position.Y + border + titleBar)
  End Function

  Public Function SetWindowPlacement(x As Integer, y As Integer, width As Integer, height As Integer) As Boolean Implements IWindowPlacement.SetWindowPlacement
    If m_window Is Nothing OrElse width < 1 OrElse height < 1 Then Return False
    If IsFullScreen Then ToggleFullScreen()
    SetWindowClientSize(width, height)
    ' Move puts the frame there: then correct by how far the client area ended up from where it was asked
    Dim appWindow = m_window.AppWindow
    appWindow.Move(Point32(x, y))
    For attempt = 0 To 2
      Dim actual = GetWindowPosition()
      If actual.X = x AndAlso actual.Y = y Then Exit For
      appWindow.Move(Point32(appWindow.Position.X + x - actual.X, appWindow.Position.Y + y - actual.Y))
    Next
    Return True
  End Function

  Public Function ShowWindowFrame(show As Boolean) As Boolean Implements IWindowPlacement.ShowWindowFrame
    If m_window Is Nothing Then Return False
    If IsFullScreen Then ToggleFullScreen()
    ' A window without its frame keeps the size of its client area, and moves so that it keeps its place
    Dim appWindow = m_window.AppWindow
    Dim before = GetWindowPosition()
    Dim clientSize = appWindow.ClientSize
    Dim presenter = TryCast(appWindow.Presenter, OverlappedPresenter)
    If presenter Is Nothing Then Return False
    presenter.SetBorderAndTitleBar(show, show)
    ResizeClientArea(clientSize.Width, clientSize.Height)
    For attempt = 0 To 2
      Dim actual = GetWindowPosition()
      If actual.X = before.X AndAlso actual.Y = before.Y Then Exit For
      appWindow.Move(Point32(appWindow.Position.X + before.X - actual.X, appWindow.Position.Y + before.Y - actual.Y))
    Next
    Return True
  End Function

#End Region

End Class
