Imports System.Runtime.InteropServices.JavaScript
Imports VbPixelGameEngine

' The browser's own audio, as a sound engine for the library's Sound extension. OpenSilver has no audio of its own (Silverlight's
' MediaElement plays a file from an address, and its sound is not a part of what a game wants), so this reaches Web Audio, which
' the page has: the browser decodes the sound files (WAV, MP3, OGG and the rest) and mixes whatever plays, so nothing is decoded or
' mixed here. This class only passes the sounds on, to os-audio.js. The game does not know the difference, it calls
' Sound.LoadAudioSample, Sound.PlaySample and the rest, and chooses the engine with one line:
' Sound.InitialiseAudio(OpenSilverAudio.Backend).
'
' The calls into JavaScript are made by hand, as PixelScreen does it: bind a function once, then fill in an array of arguments (the
' first two slots are for an exception and the result) and invoke the binding.
'
' The browser decodes a sound after it is loaded, in the background, so a sound that is played in the first moments may not be
' ready, and a sound the browser cannot decode is not reported to the game (only to the page's console). A page also only starts sound
' once the user has clicked or pressed a key.

''' <summary>Web Audio as an <see cref="IAudioEngine"/>. Choose it with <c>Sound.InitialiseAudio(OpenSilverAudio.Backend)</c>.</summary>
Friend NotInheritable Class OpenSilverAudio
  Implements IAudioEngine

  ''' <summary>The engine to give to <c>Sound.InitialiseAudio</c>.</summary>
  Public Shared ReadOnly Property Backend As New AudioBackend("Web Audio", Function() New OpenSilverAudio)

  Private Shared ReadOnly m_load As JSFunctionBinding = JSFunctionBinding.BindJSFunction("globalThis.pgeOsAudio.load", Nothing,
    {JSMarshalerType.Void, JSMarshalerType.Int32, JSMarshalerType.Array(JSMarshalerType.Byte)})
  Private Shared ReadOnly m_play As JSFunctionBinding = JSFunctionBinding.BindJSFunction("globalThis.pgeOsAudio.play", Nothing,
    {JSMarshalerType.Void, JSMarshalerType.Int32, JSMarshalerType.Boolean, JSMarshalerType.Double})
  Private Shared ReadOnly m_stop As JSFunctionBinding = JSFunctionBinding.BindJSFunction("globalThis.pgeOsAudio.stop", Nothing,
    {JSMarshalerType.Void, JSMarshalerType.Int32})
  Private Shared ReadOnly m_stopAll As JSFunctionBinding = JSFunctionBinding.BindJSFunction("globalThis.pgeOsAudio.stopAll", Nothing,
    {JSMarshalerType.Void})

  Private m_count As Integer

  Public Function Open(settings As AudioSettings) As Boolean Implements IAudioEngine.Open
    Return True
  End Function

  ' The browser decodes any file it knows, so a sound is simply handed over; it is given the next number
  Public Function LoadSample(data As Byte()) As Integer Implements IAudioEngine.LoadSample
    If data Is Nothing OrElse data.Length = 0 Then Return -1
    m_count += 1
    Dim a(3) As JSMarshalerArgument
    Prepare(a)
    a(2).ToJS(m_count)
    a(3).ToJS(data)
    JSFunctionBinding.InvokeJS(m_load, a.AsSpan())
    Return m_count
  End Function

  ' Web Audio decodes the whole sound too, so music is loaded the same way
  Public Function LoadMusic(data As Byte()) As Integer Implements IAudioEngine.LoadMusic
    Return LoadSample(data)
  End Function

  Public Sub Play(id As Integer, looping As Boolean, volume As Single) Implements IAudioEngine.Play
    Dim a(4) As JSMarshalerArgument
    Prepare(a)
    a(2).ToJS(id)
    a(3).ToJS(looping)
    a(4).ToJS(CDbl(Math.Max(0.0F, volume)))
    JSFunctionBinding.InvokeJS(m_play, a.AsSpan())
  End Sub

  Public Sub StopPlaying(id As Integer) Implements IAudioEngine.StopPlaying
    Dim a(2) As JSMarshalerArgument
    Prepare(a)
    a(2).ToJS(id)
    JSFunctionBinding.InvokeJS(m_stop, a.AsSpan())
  End Sub

  Public Sub StopAll() Implements IAudioEngine.StopAll
    Dim a(1) As JSMarshalerArgument
    Prepare(a)
    JSFunctionBinding.InvokeJS(m_stopAll, a.AsSpan())
  End Sub

  Private Shared Sub Prepare(a As JSMarshalerArgument())
    For i = 0 To a.Length - 1
      a(i).Initialize()
    Next
  End Sub

  Public Sub Dispose() Implements IDisposable.Dispose
    StopAll()
  End Sub

End Class
