Imports OpenTK.Audio.OpenAL
Imports VbPixelGameEngine

' OpenTK's own audio, as a sound engine for the library's Sound extension. OpenTK wraps OpenAL, the audio library that goes with
' OpenGL: a buffer holds the sound, and a source is one playing of it, which OpenAL mixes with the others and plays through the
' sound card. Nothing is mixed here: this class only hands the sounds to OpenAL. The game does not know the difference, it calls
' Sound.LoadAudioSample, Sound.PlaySample and the rest, and chooses the engine with one line: Sound.InitialiseAudio(OpenTkAudio.Backend).
'
' OpenAL itself is not part of OpenTK or of Windows. This project copies OpenAL Soft (the free implementation, from the
' Silk.NET.OpenAL.Soft.Native package) next to the program under the name OpenTK looks for; Linux uses the library of the same name
' as the system's, which the project copies the same way. OpenAL plays PCM, so a sound that is not a 16-bit WAV file is not loaded.

''' <summary>OpenAL, through OpenTK, as an <see cref="IAudioEngine"/>. Choose it with <c>Sound.InitialiseAudio(OpenTkAudio.Backend)</c>.</summary>
Friend NotInheritable Class OpenTkAudio
  Implements IAudioEngine

  ''' <summary>The engine to give to <c>Sound.InitialiseAudio</c>.</summary>
  Public Shared ReadOnly Property Backend As New AudioBackend("OpenTK audio (OpenAL)", Function() New OpenTkAudio)

  ' One sound that has been loaded, and the sources of it that are playing
  Private NotInheritable Class Entry
    Public Buffer As Integer
    Public ReadOnly Sources As New List(Of Integer)
  End Class

  Private ReadOnly m_entries As New List(Of Entry)
  Private ReadOnly m_lock As New Object
  Private m_device As ALDevice
  Private m_context As ALContext

  Public Function Open(settings As AudioSettings) As Boolean Implements IAudioEngine.Open
    m_device = ALC.OpenDevice(Nothing)
    If m_device = ALDevice.Null Then Return False
    m_context = ALC.CreateContext(m_device, CType(Nothing, Integer()))
    If m_context = ALContext.Null Then
      ALC.CloseDevice(m_device)
      Return False
    End If
    Return ALC.MakeContextCurrent(m_context)
  End Function

  Public Function LoadSample(data As Byte()) As Integer Implements IAudioEngine.LoadSample

    Dim channels, rate As Integer
    Dim pcm As Short() = Nothing
    If Not ReadWav(data, channels, rate, pcm) Then Return -1

    SyncLock m_lock
      Dim buffer = AL.GenBuffer()
      AL.BufferData(buffer, If(channels = 1, ALFormat.Mono16, ALFormat.Stereo16), pcm, rate)
      m_entries.Add(New Entry With {.Buffer = buffer})
      Return m_entries.Count
    End SyncLock

  End Function

  ' OpenAL has no streaming that is simpler than a buffer, so music is loaded the same way
  Public Function LoadMusic(data As Byte()) As Integer Implements IAudioEngine.LoadMusic
    Return LoadSample(data)
  End Function

  Public Sub Play(id As Integer, looping As Boolean, volume As Single) Implements IAudioEngine.Play
    SyncLock m_lock
      Dim entry = Find(id)
      If entry Is Nothing Then Return
      ' The sources that have finished are done with
      For i = entry.Sources.Count - 1 To 0 Step -1
        If State(entry.Sources(i)) = ALSourceState.Stopped Then
          AL.DeleteSource(entry.Sources(i))
          entry.Sources.RemoveAt(i)
        End If
      Next
      Dim source = AL.GenSource()
      AL.Source(source, ALSourcei.Buffer, entry.Buffer)
      AL.Source(source, ALSourceb.Looping, looping)
      AL.Source(source, ALSourcef.Gain, Math.Max(0.0F, volume))
      AL.SourcePlay(source)
      entry.Sources.Add(source)
    End SyncLock
  End Sub

  Public Sub StopPlaying(id As Integer) Implements IAudioEngine.StopPlaying
    SyncLock m_lock
      Dim entry = Find(id)
      If entry Is Nothing Then Return
      For Each source In entry.Sources
        If State(source) = ALSourceState.Playing Then
          AL.SourceStop(source)
          Exit For
        End If
      Next
    End SyncLock
  End Sub

  Public Sub StopAll() Implements IAudioEngine.StopAll
    SyncLock m_lock
      For Each entry In m_entries
        For Each source In entry.Sources
          AL.SourceStop(source)
        Next
      Next
    End SyncLock
  End Sub

  Private Shared Function State(source As Integer) As ALSourceState
    Dim value As Integer
    AL.GetSource(source, ALGetSourcei.SourceState, value)
    Return CType(value, ALSourceState)
  End Function

  Private Function Find(id As Integer) As Entry
    Return If(id >= 1 AndAlso id <= m_entries.Count, m_entries(id - 1), Nothing)
  End Function

  ''' <summary>Reads the format and the samples of a 16-bit PCM WAV file, which is what OpenAL is given.</summary>
  Private Shared Function ReadWav(data As Byte(), ByRef channels As Integer, ByRef rate As Integer, ByRef pcm As Short()) As Boolean

    If data Is Nothing OrElse data.Length < 12 OrElse BitConverter.ToUInt32(data, 0) <> &H46464952UI OrElse BitConverter.ToUInt32(data, 8) <> &H45564157UI Then Return False

    Dim position = 12
    Dim bits = 0
    While position + 8 <= data.Length
      Dim tag = BitConverter.ToUInt32(data, position)
      Dim size = CInt(BitConverter.ToUInt32(data, position + 4))
      Dim body = position + 8
      If tag = &H20746D66UI Then          ' "fmt "
        If BitConverter.ToUInt16(data, body) <> 1 Then Return False ' not PCM
        channels = BitConverter.ToUInt16(data, body + 2)
        rate = CInt(BitConverter.ToUInt32(data, body + 4))
        bits = BitConverter.ToUInt16(data, body + 14)
      ElseIf tag = &H61746164UI Then      ' "data"
        If bits <> 16 OrElse channels < 1 OrElse channels > 2 Then Return False
        Dim count = Math.Min(size, data.Length - body) \ 2
        ReDim pcm(count - 1)
        Buffer.BlockCopy(data, body, pcm, 0, count * 2)
        Return True
      End If
      position = body + size + (size And 1)
    End While
    Return False

  End Function

  Public Sub Dispose() Implements IDisposable.Dispose
    SyncLock m_lock
      For Each entry In m_entries
        For Each source In entry.Sources
          AL.SourceStop(source)
          AL.DeleteSource(source)
        Next
        AL.DeleteBuffer(entry.Buffer)
      Next
      m_entries.Clear()
    End SyncLock
    ALC.MakeContextCurrent(ALContext.Null)
    ALC.DestroyContext(m_context)
    ALC.CloseDevice(m_device)
  End Sub

End Class
