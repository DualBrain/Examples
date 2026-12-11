Imports System.IO
Imports Microsoft.Xna.Framework.Audio
Imports VbPixelGameEngine

' MonoGame's own audio, as a sound engine for the library's Sound extension. XNA's SoundEffect (which MonoGame keeps, on top of OpenAL) loads a
' WAV file and plays it through the sound card, mixing whatever plays, so nothing is mixed here: this class only hands the sounds
' to MonoGame. The game does not know the difference, it calls Sound.LoadAudioSample, Sound.PlaySample and the rest, and chooses the
' engine with one line: Sound.InitialiseAudio(MonoGameAudio.Backend).
'
' A SoundEffect is the sound itself, and a SoundEffectInstance is one playing of it, so playing a sound again before it has
' finished is just another instance. XNA reads WAV files (PCM and ADPCM); its Song class plays music from files through the media
' player, which a game that needs MP3 or OGG would use, so long sounds here are WAV like the short ones.

''' <summary>MonoGame's SoundEffect as an <see cref="IAudioEngine"/>. Choose it with <c>Sound.InitialiseAudio(MonoGameAudio.Backend)</c>.</summary>
Friend NotInheritable Class MonoGameAudio
  Implements IAudioEngine

  ''' <summary>The engine to give to <c>Sound.InitialiseAudio</c>.</summary>
  Public Shared ReadOnly Property Backend As New AudioBackend("MonoGame audio", Function() New MonoGameAudio)

  ' One sound that has been loaded, and the instances of it that are playing
  Private NotInheritable Class Entry
    Public Effect As SoundEffect
    Public ReadOnly Playing As New List(Of SoundEffectInstance)
  End Class

  Private ReadOnly m_entries As New List(Of Entry)
  Private ReadOnly m_lock As New Object

  Public Function Open(settings As AudioSettings) As Boolean Implements IAudioEngine.Open
    Try
      ' Touching SoundEffect starts MonoGame's audio, which fails when there is no sound card to play on
      Dim volume = SoundEffect.MasterVolume
      Return True
    Catch ex As NoAudioHardwareException
      Return False
    End Try
  End Function

  Public Function LoadSample(data As Byte()) As Integer Implements IAudioEngine.LoadSample
    Try
      Using stream As New MemoryStream(data)
        SyncLock m_lock
          m_entries.Add(New Entry With {.Effect = SoundEffect.FromStream(stream)})
          Return m_entries.Count
        End SyncLock
      End Using
    Catch ex As Exception When TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is ArgumentException OrElse TypeOf ex Is NoAudioHardwareException
      ' Not a file XNA can play
      Return -1
    End Try
  End Function

  ' XNA has no streaming for sound effects, so music is loaded the same way
  Public Function LoadMusic(data As Byte()) As Integer Implements IAudioEngine.LoadMusic
    Return LoadSample(data)
  End Function

  Public Sub Play(id As Integer, looping As Boolean, volume As Single) Implements IAudioEngine.Play
    SyncLock m_lock
      Dim entry = Find(id)
      If entry Is Nothing Then Return
      ' The instances that have finished are done with
      For i = entry.Playing.Count - 1 To 0 Step -1
        If entry.Playing(i).State = SoundState.Stopped Then
          entry.Playing(i).Dispose()
          entry.Playing.RemoveAt(i)
        End If
      Next
      Dim instance = entry.Effect.CreateInstance()
      instance.IsLooped = looping
      instance.Volume = Math.Clamp(volume, 0.0F, 1.0F)
      instance.Play()
      entry.Playing.Add(instance)
    End SyncLock
  End Sub

  Public Sub StopPlaying(id As Integer) Implements IAudioEngine.StopPlaying
    SyncLock m_lock
      Dim entry = Find(id)
      If entry Is Nothing Then Return
      For Each instance In entry.Playing
        If instance.State = SoundState.Playing Then
          instance.Stop()
          Exit For
        End If
      Next
    End SyncLock
  End Sub

  Public Sub StopAll() Implements IAudioEngine.StopAll
    SyncLock m_lock
      For Each entry In m_entries
        For Each instance In entry.Playing
          instance.Stop()
        Next
      Next
    End SyncLock
  End Sub

  Private Function Find(id As Integer) As Entry
    Return If(id >= 1 AndAlso id <= m_entries.Count, m_entries(id - 1), Nothing)
  End Function

  Public Sub Dispose() Implements IDisposable.Dispose
    SyncLock m_lock
      For Each entry In m_entries
        For Each instance In entry.Playing
          instance.Stop()
          instance.Dispose()
        Next
        entry.Effect.Dispose()
      Next
      m_entries.Clear()
    End SyncLock
  End Sub

End Class
