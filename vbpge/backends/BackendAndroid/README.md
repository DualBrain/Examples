# Android Backend

Plugs the engine into an Android app, using .NET for Android (the Android API itself) rather than a UI framework, so a game runs on a phone or tablet.

**Level:** 301

.NET for Android is what .NET MAUI is built on, but the engine needs only a surface, input and a frame loop, so this sample uses the layer underneath. One `Activity` holds one view, `PixelScreen` (a `SurfaceView`), that copies each frame into a bitmap and draws it with nearest neighbor sampling inside the letterbox the engine asks for. A finger is the mouse, a mouse or keyboard works too, and sound plays through Android's `AudioTrack`. It is Visual Basic only: no XAML, no layout files and no C#.

## Run it

It needs the `android` workload and the Android SDK (a JDK 17 or later too), then an emulator or a phone with USB debugging on:

```
dotnet workload install android
dotnet build -t:InstallAndroidDependencies -f net10.0-android -p:AndroidSdkDirectory=<a folder> -p:AcceptAndroidSDKLicenses=True
dotnet build -t:Run -f net10.0-android -p:AndroidSdkDirectory=<that folder>
```

(The second command downloads the SDK and accepts Google's license, so read it first.) The app opens full screen in landscape with a small demo: touch to paint, touch with a second finger to erase, and a mouse or keyboard does what it does in the other samples. Keys 1 to 8 (or a tap) play the notes of a scale, and M starts and stops a looping tune. The Back button quits, as Esc does on the desktop. It has been run on an Android 36 emulator on Windows; a real device and the other CPU types have not been tried.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IFrameCallbackDriver` and `IWindowControl`
- Android owning the main thread: an `Activity`'s methods must return, so the engine runs from the display's own frame loop (`IFrameCallbackDriver`, the same idea as the browser backends). `Choreographer` calls once per displayed frame, and the engine is asked for one frame each time
- Visual Basic as an Android app. .NET for Android finds an `Activity` by reading the compiled program, so one written in Visual Basic works as a C# one does. The project turns off the generated resource designer (a C# file), and there are no resources of its own
- Drawing: a `SurfaceView` is drawn with `LockCanvas`; an unfiltered `Paint` scales with nearest neighbor; an `Argb8888` bitmap is stored as R, G, B, A, which is the engine's own order, so a frame is copied in unchanged. The surface is in real pixels, as the engine counts them, so the letterbox is used as it is
- Input as a translation: the first finger is the left button, a second finger at the same time is the right button, a mouse reports its buttons and wheel (`GenericMotion`), and a keyboard goes through `OnKeyDown` and `OnKeyUp` with Android's key codes mapped to the engine's. Back is Escape
- The lifecycle: `OnPause` stops the frames and tells the game it lost focus, `OnResume` starts them again. The surface can be lost while the app is in the background, and nothing is drawn then. The Activity is `SingleTask`, so starting the app again brings the running game back (with what was drawn) instead of making a second one
- Full screen: the system bars are hidden (`WindowInsetsController`, so Android 11 is the lowest this runs on), and come back for a moment on a swipe from the edge
- Sound at the lower level: `AndroidAudioOutput` is only the sound card (an `IAudioOutput`, an `AudioTrack`) of the library's software mixer, the way the SDL2 sample does it. The game calls `Sound.LoadAudioSample` and `Sound.PlaySample` as it would anywhere, and starts the sound with `Sound.InitialiseAudio(New AndroidAudioOutput(), 44100, 1, 4, 1024)`
- `DemoSounds.vb` makes the notes and the tune in code (WAV files held in memory), so no sound files are needed
- Not covered: a window icon (there is none; the app icon is Android's default), the screen rotating (the app stays in landscape), and files dropped on the app
