Imports Android.App
Imports Android.OS
Imports Android.Views
Imports VbPixelGameEngine
Imports EngineKey = VbPixelGameEngine.PixelGameEngine.Key

' An Android backend for the engine, written entirely outside the library: the library knows nothing about Android. It uses .NET for
' Android, which is the Android API itself (an Activity, a SurfaceView, MotionEvent, AudioTrack); .NET MAUI is a UI framework built on
' top of it, and the engine does not need one. The engine's screen becomes a PixelScreen view (see PixelScreen.vb) that fills the
' Activity.
'
' Android owns the main thread, and an Activity's methods have to return so that Android can deliver events and draw. That is what
' IFrameCallbackDriver is for (the browser backends work the same way): Start returns at once, and each time the display is ready
' for a frame (Choreographer, which is Android's vsync) the engine is asked for one.
'
' A phone has a touch screen and a few buttons, so the input is a translation: a finger is the mouse (the first touches are the left
' button, a second finger at the same time is the right button), a mouse or trackpad (an emulator or a tablet with one) is a mouse,
' and a keyboard (hardware, or an emulator's) is the keyboard. The Back button is Escape.

''' <summary>The engine in an Android Activity. Choose it with <c>game.Backend = AndroidPlatform.Backend</c>.</summary>
Friend NotInheritable Class AndroidPlatform
  Implements IPlatform, IRenderer, IFrameCallbackDriver, IWindowControl

  ''' <summary>The backend to give to the engine.</summary>
  Public Shared ReadOnly Property Backend As New Backend("Android", Function() New AndroidPlatform, Function() CType(s_current, IRenderer))

  ''' <summary>The Activity the game runs in. Set it before the game is started.</summary>
  Public Shared Property Activity As Activity

  ' The platform and the renderer are the same object, so the second factory hands back the first one's result
  Private Shared s_current As AndroidPlatform

  ''' <summary>The platform that is running, for the Activity's key and lifecycle methods to pass things to.</summary>
  Public Shared ReadOnly Property Current As AndroidPlatform
    Get
      Return s_current
    End Get
  End Property

  Private m_host As IEngineHost
  Private m_screen As PixelScreen
  Private m_runner As IFrameRunner
  Private m_finished As Action
  Private ReadOnly m_ticker As New FrameTicker(Me)
  Private m_running As Boolean
  Private m_immersive As Boolean = True

  ' A key pressed and released between two frames would never be seen as pressed (the engine compares the key state from one frame to
  ' the next), and a keyboard that sends both at once, as an emulator's can, would lose quick taps. So a release for a key the engine
  ' has not yet had a frame with is kept until after the next frame.
  Private ReadOnly m_fresh As New HashSet(Of EngineKey)
  Private ReadOnly m_deferred As New List(Of EngineKey)

  Public Sub New()
    s_current = Me
  End Sub

#Region "IPlatform"

  Public Function ApplicationStartUp(host As IEngineHost) As Boolean Implements IPlatform.ApplicationStartUp
    m_host = host
    Return True
  End Function

  Public Sub ApplicationCleanUp() Implements IPlatform.ApplicationCleanUp
  End Sub

  Public Function ThreadStartUp() As Boolean Implements IPlatform.ThreadStartUp
    Return m_screen IsNot Nothing
  End Function

  Public Sub ThreadCleanUp() Implements IPlatform.ThreadCleanUp
  End Sub

  Public Function CreateWindowPane(x As Integer, y As Integer, ByRef width As Integer, ByRef height As Integer, fullScreen As Boolean) As Boolean Implements IPlatform.CreateWindowPane

    Dim act = Activity
    If act Is Nothing Then Return False

    m_screen = New PixelScreen(act)
    AddHandler m_screen.Touch, Sub(s, e) e.Handled = OnTouch(e.Event)
    AddHandler m_screen.GenericMotion, Sub(s, e) e.Handled = OnGenericMotion(e.Event)
    AddHandler m_screen.SurfaceSizeChanged, Sub(w, h) m_host.UpdateWindowSize(w, h)
    act.SetContentView(m_screen)
    ApplyImmersive()

    ' There is no window to choose the size of: the screen is the size the device has, and the engine is told it
    Dim metrics = act.Resources.DisplayMetrics
    width = metrics.WidthPixels
    height = metrics.HeightPixels
    m_screen.RequestFocus()
    Return True

  End Function

  Public Sub SetWindowTitle(title As String) Implements IPlatform.SetWindowTitle
    ' The title is what the task switcher shows
    If Activity IsNot Nothing Then Activity.Title = title
  End Sub

  Public Sub StartSystemEventLoop() Implements IPlatform.StartSystemEventLoop
    ' Not used: Android delivers events to the handlers above and to the Activity
  End Sub

  Public Sub HandleSystemEvent() Implements IPlatform.HandleSystemEvent
    ' Not used: Android delivers events to the handlers above and to the Activity
  End Sub

#End Region

#Region "IFrameCallbackDriver"

  Public Sub StartFrames(runner As IFrameRunner, finished As Action) Implements IFrameCallbackDriver.StartFrames
    m_runner = runner
    m_finished = finished
    m_running = True
    Choreographer.Instance.PostFrameCallback(m_ticker)
  End Sub

  ' Android calls this once for each frame the display shows
  Private Sub OnFrame()
    If Not m_running Then Return
    Dim more = m_runner.Frame()
    m_fresh.Clear()
    If m_deferred.Count > 0 Then
      For Each key In m_deferred
        m_host.UpdateKey(key, False)
      Next
      m_deferred.Clear()
    End If
    If more Then
      Choreographer.Instance.PostFrameCallback(m_ticker)
    Else
      ' The engine decided the game is over (OnUserUpdate returned False): stop asking for frames, and close the Activity
      m_running = False
      m_finished()
      Activity?.Finish()
    End If
  End Sub

  ''' <summary>Called from the Activity's OnPause: the app is not in front, so the game stops drawing and loses the keyboard.</summary>
  Public Sub Pause()
    m_running = False
    m_host?.UpdateKeyFocus(False)
  End Sub

  ''' <summary>Called from the Activity's OnResume: frames start again.</summary>
  Public Sub [Resume]()
    m_host?.UpdateKeyFocus(True)
    ApplyImmersive()
    If m_runner IsNot Nothing AndAlso Not m_running Then
      m_running = True
      Choreographer.Instance.PostFrameCallback(m_ticker)
    End If
  End Sub

  ' Choreographer wants an object that implements its callback interface
  Private NotInheritable Class FrameTicker
    Inherits Java.Lang.Object
    Implements Choreographer.IFrameCallback

    Private ReadOnly m_owner As AndroidPlatform

    Public Sub New(owner As AndroidPlatform)
      m_owner = owner
    End Sub

    Public Sub DoFrame(frameTimeNanos As Long) Implements Choreographer.IFrameCallback.DoFrame
      m_owner.OnFrame()
    End Sub

  End Class

#End Region

#Region "Input"

  ''' <summary>Called from the Activity's OnKeyDown and OnKeyUp. Returns True when the key was the game's.</summary>
  Public Function OnKey(keyCode As Keycode, pressed As Boolean) As Boolean
    Dim mapped As EngineKey
    If m_host IsNot Nothing AndAlso AndroidKeys.TryMap(keyCode, mapped) Then
      ' The engine makes its own key repeats, and ignores the repeats Android sends while a key is held
      If pressed Then
        m_deferred.Remove(mapped)
        m_fresh.Add(mapped)
        m_host.UpdateKey(mapped, True)
      ElseIf m_fresh.Contains(mapped) Then
        If Not m_deferred.Contains(mapped) Then m_deferred.Add(mapped)
      Else
        m_host.UpdateKey(mapped, False)
      End If
      Return True
    End If
    Return False
  End Function

  Private Function OnTouch(e As MotionEvent) As Boolean

    m_host.UpdateMouseFocus(True)
    m_host.UpdateMouse(CInt(Math.Floor(e.GetX(0))), CInt(Math.Floor(e.GetY(0))))

    If e.GetToolType(0) = MotionEventToolType.Mouse Then
      ' A mouse or trackpad says which buttons are down
      m_host.UpdateMouseButton(0, (e.ButtonState And MotionEventButtonState.Primary) <> 0)
      m_host.UpdateMouseButton(1, (e.ButtonState And MotionEventButtonState.Secondary) <> 0)
      m_host.UpdateMouseButton(2, (e.ButtonState And MotionEventButtonState.Tertiary) <> 0)
      Return True
    End If

    ' Fingers: the first one is the left button, a second one at the same time is the right button
    Select Case e.ActionMasked
      Case MotionEventActions.Down : m_host.UpdateMouseButton(0, True)
      Case MotionEventActions.PointerDown : m_host.UpdateMouseButton(1, True)
      Case MotionEventActions.PointerUp : m_host.UpdateMouseButton(1, False)
      Case MotionEventActions.Up, MotionEventActions.Cancel
        m_host.UpdateMouseButton(0, False)
        m_host.UpdateMouseButton(1, False)
    End Select
    Return True

  End Function

  ' A mouse that is not pressed, and its wheel, are not touch events
  Private Function OnGenericMotion(e As MotionEvent) As Boolean
    If Not e.IsFromSource(InputSourceType.Mouse) Then Return False
    m_host.UpdateMouse(CInt(Math.Floor(e.GetX(0))), CInt(Math.Floor(e.GetY(0))))
    If e.ActionMasked = MotionEventActions.Scroll Then
      ' Android counts a notch as 1, the engine as 120, positive when the wheel turns away from the user
      m_host.UpdateMouseWheel(CInt(e.GetAxisValue(Axis.Vscroll) * 120))
    End If
    Return True
  End Function

#End Region

#Region "IRenderer"

  Public Function CreateDevice(platform As IPlatform, screenWidth As Integer, screenHeight As Integer, fullScreen As Boolean, vsync As Boolean) As Boolean Implements IRenderer.CreateDevice
    ' This renderer only draws into its own view. (Android presents in step with the display, so vsync is always on.)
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

#Region "IWindowControl"

  ' An Android app has no window to size or place, only the system bars (the status bar and the navigation bar) that can be hidden.
  ' "Full screen" is that: hidden, which is how the game starts.

  Public ReadOnly Property IsFullScreen As Boolean Implements IWindowControl.IsFullScreen
    Get
      Return m_immersive
    End Get
  End Property

  Public Sub ToggleFullScreen() Implements IWindowControl.ToggleFullScreen
    m_immersive = Not m_immersive
    ApplyImmersive()
  End Sub

  Private Sub ApplyImmersive()
    Dim controller = Activity?.Window?.InsetsController
    If controller Is Nothing Then Return
    If m_immersive Then
      ' The bars come back for a moment when the user swipes from the edge
      controller.SystemBarsBehavior = CInt(WindowInsetsControllerBehavior.ShowTransientBarsBySwipe)
      controller.Hide(WindowInsets.Type.SystemBars())
    Else
      controller.Show(WindowInsets.Type.SystemBars())
    End If
  End Sub

  Public Function GetMonitorSize() As (Width As Integer, Height As Integer) Implements IWindowControl.GetMonitorSize
    If Activity Is Nothing Then Return (0, 0)
    Dim metrics = Activity.Resources.DisplayMetrics
    Return (metrics.WidthPixels, metrics.HeightPixels)
  End Function

  Public Sub SetWindowClientSize(width As Integer, height As Integer) Implements IWindowControl.SetWindowClientSize
    ' The app fills the screen: nothing to set
  End Sub

#End Region

End Class
