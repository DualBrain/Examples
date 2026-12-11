Imports System.IO
Imports Android.App
Imports Android.Content.PM
Imports Android.OS
Imports Android.Views
Imports VbPixelGameEngine

' The start up for Android: put the game's pictures and music where it expects them, tell it to use the Android backend, sound card
' and PNG decoder, then run the game itself, which knows nothing about Android (it is the same Program.vb the Windows, Linux and web versions
' use). See the BackendAndroid sample for how the backend works.
'
' SingleTask: starting the app again brings this Activity (and its game) back instead of making a second one.

<Activity(Label:="Shadow of the Beast", MainLauncher:=True, LaunchMode:=LaunchMode.SingleTask,
          Theme:="@android:style/Theme.DeviceDefault.NoActionBar.Fullscreen",
          ScreenOrientation:=ScreenOrientation.Landscape,
          ConfigurationChanges:=ConfigChanges.Orientation Or ConfigChanges.ScreenSize Or ConfigChanges.KeyboardHidden Or ConfigChanges.Keyboard)>
Public Class MainActivity
  Inherits Activity

  ' Kept so that it is not collected while the app runs
  Private m_game As ShadowOfTheBeast

  Protected Overrides Sub OnCreate(savedInstanceState As Bundle)
    MyBase.OnCreate(savedInstanceState)

    ExtractAssets()

    AndroidPlatform.Activity = Me
    ShadowOfTheBeast.AudioOutput = New AndroidAudioOutput()
    ' Android has neither GDI+ nor libpng, so the engine's managed decoder reads the PNG files (the browser version does the same)
    Sprite.ImageLoader = New ManagedPngLoader()

    m_game = New ShadowOfTheBeast
    If m_game.Construct(320, 180, 4, 4) Then
      m_game.Backend = AndroidPlatform.Backend ' <- the line that is about Android
      m_game.Start()
    End If
  End Sub

  ' An app has no folder of files next to the program, so the pictures and the music travel inside it. The app's own folder is
  ' writable: writing them out gives the game the "assets/name.png" files it opens, from the folder it runs in.
  Private Sub ExtractAssets()
    Dim root = FilesDir.AbsolutePath
    Dim assembly = GetType(MainActivity).Assembly
    For Each name In assembly.GetManifestResourceNames()
      If Not name.StartsWith("assets/", StringComparison.Ordinal) Then Continue For
      Dim target = Path.Combine(root, name)
      Directory.CreateDirectory(Path.GetDirectoryName(target))
      Using source = assembly.GetManifestResourceStream(name)
        If File.Exists(target) AndAlso New FileInfo(target).Length = source.Length Then Continue For
        Using output = File.Create(target)
          source.CopyTo(output)
        End Using
      End Using
    Next
    System.Environment.CurrentDirectory = root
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
  ' button and gesture come from the virtual device, whose id is -1, instead). A Back that comes from a keyboard, which has an Escape
  ' key for quitting, is not allowed to end the game.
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
