Imports Android.App
Imports Android.Content.PM
Imports Android.OS
Imports Android.Views
Imports VbPixelGameEngine

' The one screen of the app. Android makes this class (it finds it by the attribute) and calls OnCreate on the main thread. The game
' is started from there: with a frame callback driver (see AndroidPlatform.vb) Start returns at once, and the game goes on running
' from Android's own frame loop.
'
' SingleTask: starting the app again brings this Activity (and its game) back instead of making a second one.
'
' Visual Basic has no source generators and no XAML here, and none are needed. .NET for Android finds the Activity by reading the
' compiled program, so an Activity written in Visual Basic works the same as a C# one.

<Activity(Label:="vbPixelGameEngine", MainLauncher:=True, LaunchMode:=LaunchMode.SingleTask,
          Theme:="@android:style/Theme.DeviceDefault.NoActionBar.Fullscreen",
          ScreenOrientation:=ScreenOrientation.Landscape,
          ConfigurationChanges:=ConfigChanges.Orientation Or ConfigChanges.ScreenSize Or ConfigChanges.KeyboardHidden Or ConfigChanges.Keyboard)>
Public Class MainActivity
  Inherits Activity

  ' Kept so that it is not collected while the app runs
  Private m_game As AndroidDemo

  Protected Overrides Sub OnCreate(savedInstanceState As Bundle)
    MyBase.OnCreate(savedInstanceState)

    AndroidPlatform.Activity = Me

    m_game = New AndroidDemo
    If m_game.Construct(320, 200, 3, 3) Then
      m_game.Backend = AndroidPlatform.Backend ' <- the only line that is about Android
      m_game.Start()
    End If
  End Sub

  Protected Overrides Sub OnPause()
    AndroidPlatform.Current?.Pause()
    MyBase.OnPause()
  End Sub

  Protected Overrides Sub OnResume()
    MyBase.OnResume()
    AndroidPlatform.Current?.Resume()
  End Sub

  ' The Android emulator turns a click of the host mouse's right button into a Back key from its own keyboard device (the system's Back
  ' button and gesture come from the virtual device, whose id is -1, instead). The engine has a right mouse button of its own, so a
  ' Back that comes from a keyboard, which has an Escape key for quitting, is not allowed to end the game.
  Private Shared Function IsKeyboardBack(keyCode As Keycode, e As KeyEvent) As Boolean
    Return keyCode = Keycode.Back AndAlso e.DeviceId >= 0 AndAlso e.Device IsNot Nothing AndAlso e.Device.KeyboardType = InputKeyboardType.Alphabetic
  End Function

  Public Overrides Function OnKeyDown(keyCode As Keycode, e As KeyEvent) As Boolean
    If IsKeyboardBack(keyCode, e) Then Return True
    Return If(AndroidPlatform.Current?.OnKey(keyCode, True), False) OrElse MyBase.OnKeyDown(keyCode, e)
  End Function

  Public Overrides Function OnKeyUp(keyCode As Keycode, e As KeyEvent) As Boolean
    If IsKeyboardBack(keyCode, e) Then Return True
    Return If(AndroidPlatform.Current?.OnKey(keyCode, False), False) OrElse MyBase.OnKeyUp(keyCode, e)
  End Function

End Class
