Imports System.Runtime.InteropServices
Imports System.Threading
Imports SDL2
Imports VbPixelGameEngine

' SDL2's own audio, as the sound card of the library's software mixer. SDL opens the audio device and plays what is queued to it;
' the mixer (the library's SoftwareAudioEngine, which the Sound extension uses when it is given an output) does the mixing and the
' decoding, and this class only passes the mixed blocks on. The game does not know the difference, it calls Sound.LoadAudioSample,
' Sound.PlaySample and the rest, and starts the sound with: Sound.InitialiseAudio(New Sdl2AudioOutput, 44100, 1, 4, 1024).
'
' This is the other way to plug in sound: SDL (without the separate SDL_mixer library) has no mixer of its own, only the device, so the
' device is what is replaced. The other samples in this folder replace the whole engine instead, with a library that mixes.

''' <summary>An SDL2 audio device, queued to with SDL_QueueAudio. Give it to <c>Sound.InitialiseAudio</c>.</summary>
Friend NotInheritable Class Sdl2AudioOutput
  Implements Sound.IAudioOutput

  <DllImport("SDL2", CallingConvention:=CallingConvention.Cdecl)>
  Private Shared Function SDL_OpenAudioDevice(device As IntPtr, isCapture As Integer, ByRef desired As SDL.SDL_AudioSpec, ByRef obtained As SDL.SDL_AudioSpec, allowedChanges As Integer) As UInteger
  End Function

  Private m_device As UInteger
  Private m_queueLimit As UInteger
  Private m_closing As Boolean

  Public Function Open(sampleRate As Integer, channels As Integer, blockCount As Integer, blockSamples As Integer) As Boolean Implements Sound.IAudioOutput.Open

    ' SDL_Init in the window code started the video; the audio is a part of SDL of its own
    If SDL.SDL_InitSubSystem(SDL.SDL_INIT_AUDIO) < 0 Then Return False

    Dim wanted As New SDL.SDL_AudioSpec With {
      .freq = sampleRate,
      .format = SDL.AUDIO_S16LSB,
      .channels = CByte(channels),
      .samples = CUShort(blockSamples \ channels)
    }
    Dim obtained As New SDL.SDL_AudioSpec
    ' No name means the system's default device. The binding insists on a name (it fails on Nothing), so SDL is called directly here.
    m_device = SDL_OpenAudioDevice(IntPtr.Zero, 0, wanted, obtained, 0)
    If m_device = 0UI Then
      SDL.SDL_QuitSubSystem(SDL.SDL_INIT_AUDIO)
      Return False
    End If

    ' The queue holds as many blocks as the mixer was told it may (the bytes of a 16-bit block are twice its values)
    m_queueLimit = CUInt(blockCount * blockSamples * 2)
    SDL.SDL_PauseAudioDevice(m_device, 0)  ' a device starts paused
    Return True

  End Function

  Public Function Write(block As Short()) As Boolean Implements Sound.IAudioOutput.Write

    ' Wait while the queue is as full as it should be: the mixer runs ahead of the sound card by that much, which is its latency
    While Not m_closing AndAlso SDL.SDL_GetQueuedAudioSize(m_device) >= m_queueLimit
      Thread.Sleep(2)
    End While
    If m_closing Then Return False

    Dim pinned = GCHandle.Alloc(block, GCHandleType.Pinned)
    Try
      SDL.SDL_QueueAudio(m_device, pinned.AddrOfPinnedObject(), CUInt(block.Length * 2))
    Finally
      pinned.Free()
    End Try
    Return True

  End Function

  Public Sub Dispose() Implements IDisposable.Dispose
    m_closing = True
    If m_device <> 0UI Then
      SDL.SDL_CloseAudioDevice(m_device)
      m_device = 0UI
      SDL.SDL_QuitSubSystem(SDL.SDL_INIT_AUDIO)
    End If
  End Sub

End Class
