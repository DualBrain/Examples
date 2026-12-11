Imports Android.Media
Imports VbPixelGameEngine
Imports AudioEncoding = Android.Media.Encoding

' Android's sound device, for the library's Sound extension. Android has its own players (SoundPool, MediaPlayer), but this sample
' uses the lower level: AudioTrack is only the sound card, a stream of 16-bit samples that Android mixes with the other apps' sound
' and sends to the speaker. The mixing of the game's own sounds is done by the library's software mixer, which hands each finished
' block to Write, as it does on every other platform. So the game does not know the difference: it calls Sound.LoadAudioSample,
' Sound.PlaySample and the rest, and starts the sound with Sound.InitialiseAudio(New AndroidAudioOutput(), 44100, 1, 4, 1024).

''' <summary>An Android <c>AudioTrack</c> as the output of the library's software mixer.</summary>
Friend NotInheritable Class AndroidAudioOutput
  Implements Sound.IAudioOutput

  Private m_track As AudioTrack
  Private m_closing As Boolean

  Public Function Open(sampleRate As Integer, channels As Integer, blockCount As Integer, blockSamples As Integer) As Boolean Implements Sound.IAudioOutput.Open

    Dim channelMask = If(channels = 1, ChannelOut.Mono, ChannelOut.Stereo)
    Dim format = New AudioFormat.Builder().SetEncoding(AudioEncoding.Pcm16bit).SetSampleRate(sampleRate).SetChannelMask(channelMask).Build()
    Dim attributes = New AudioAttributes.Builder().SetUsage(AudioUsageKind.Game).SetContentType(AudioContentType.Music).Build()

    ' The buffer holds the blocks the mixer may queue, and never less than the smallest buffer the device works with
    Dim bufferBytes = Math.Max(AudioTrack.GetMinBufferSize(sampleRate, channelMask, AudioEncoding.Pcm16bit), blockCount * blockSamples * 2)

    Try
      m_track = New AudioTrack.Builder().SetAudioAttributes(attributes).SetAudioFormat(format).SetBufferSizeInBytes(bufferBytes).SetTransferMode(AudioTrackMode.Stream).Build()
      m_track.Play()
      Return True
    Catch ex As Exception When TypeOf ex Is Java.Lang.Exception OrElse TypeOf ex Is InvalidOperationException
      m_track?.Dispose()
      m_track = Nothing
      Return False
    End Try

  End Function

  ' A write to a stream AudioTrack waits until there is room, which is the pacing the mixer needs
  Public Function Write(block As Short()) As Boolean Implements Sound.IAudioOutput.Write
    If m_closing OrElse m_track Is Nothing Then Return False
    Dim offset = 0
    While offset < block.Length AndAlso Not m_closing
      Dim written = m_track.Write(block, offset, block.Length - offset)
      If written < 0 Then Return False
      offset += written
    End While
    Return Not m_closing
  End Function

  Public Sub Dispose() Implements IDisposable.Dispose
    m_closing = True
    If m_track IsNot Nothing Then
      m_track.Stop()
      m_track.Release()
      m_track.Dispose()
      m_track = Nothing
    End If
  End Sub

End Class
