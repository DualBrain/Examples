Imports System.IO
Imports System.Threading
Imports Raylib_cs
Imports VbPixelGameEngine
Imports RlMusic = Raylib_cs.Music
Imports RlSound = Raylib_cs.Sound

' Raylib's own audio, as a sound engine for the library's Sound extension. Raylib has an audio module (built on miniaudio) that
' opens the sound card, decodes WAV, OGG, MP3, FLAC and tracker files, and mixes what plays, so nothing is mixed here: this class
' only hands the sounds to Raylib. The game does not know the difference, it calls Sound.LoadAudioSample, Sound.PlaySample and
' the rest, and chooses the engine with one line: Sound.InitialiseAudio(RaylibAudio.Backend).
'
' Raylib plays a Sound one at a time and has no looping for it, and plays long sounds as a Music stream that has to be fed
' (UpdateMusicStream) often. Both are looked after here: a loaded sound gets more voices (aliases that share its data) when it
' plays again before it has finished, and a thread feeds the music and restarts the sounds that loop.

''' <summary>Raylib's audio module as an <see cref="IAudioEngine"/>. Choose it with <c>Sound.InitialiseAudio(RaylibAudio.Backend)</c>.</summary>
Friend NotInheritable Class RaylibAudio
  Implements IAudioEngine

  ''' <summary>The engine to give to <c>Sound.InitialiseAudio</c>.</summary>
  Public Shared ReadOnly Property Backend As New AudioBackend("Raylib audio", Function() New RaylibAudio)

  Private Const MaxVoices As Integer = 8

  ' One sound that has been loaded: a short one (Voices) or a long one (Stream)
  Private NotInheritable Class Entry
    Public Voices As New List(Of RlSound)
    Public Looping As Boolean
    Public Stream As RlMusic
    Public IsStream As Boolean
    Public StreamPlaying As Boolean
    Public TempFile As String
  End Class

  ' Raylib's audio functions are called from the game thread and from the thread that feeds the music
  Private ReadOnly m_lock As New Object
  Private ReadOnly m_entries As New List(Of Entry)
  Private m_thread As Thread
  Private m_running As Boolean

  ' Raylib's booleans are a type of their own, which Visual Basic cannot test directly
  Private Shared Function Yes(value As [CBool]) As Boolean
    Return CBool(value)
  End Function

  Public Function Open(settings As AudioSettings) As Boolean Implements IAudioEngine.Open
    Raylib.InitAudioDevice()
    If Not Yes(Raylib.IsAudioDeviceReady()) Then Return False
    m_running = True
    m_thread = New Thread(AddressOf Feed) With {.IsBackground = True, .Name = "Raylib audio"}
    m_thread.Start()
    Return True
  End Function

  ' Raylib reads a sound from memory by its file type, so the type is worked out from the first bytes
  Private Shared Function FileType(data As Byte()) As String
    If data.Length >= 4 Then
      If data(0) = AscW("R"c) AndAlso data(1) = AscW("I"c) AndAlso data(2) = AscW("F"c) AndAlso data(3) = AscW("F"c) Then Return ".wav"
      If data(0) = AscW("O"c) AndAlso data(1) = AscW("g"c) AndAlso data(2) = AscW("g"c) AndAlso data(3) = AscW("S"c) Then Return ".ogg"
      If data(0) = AscW("f"c) AndAlso data(1) = AscW("L"c) AndAlso data(2) = AscW("a"c) AndAlso data(3) = AscW("C"c) Then Return ".flac"
      If data(0) = AscW("I"c) AndAlso data(1) = AscW("D"c) AndAlso data(2) = AscW("3"c) Then Return ".mp3"
    End If
    Return If(data.Length >= 2 AndAlso data(0) = &HFF AndAlso (data(1) And &HE0) = &HE0, ".mp3", ".mod")
  End Function

  Public Function LoadSample(data As Byte()) As Integer Implements IAudioEngine.LoadSample
    SyncLock m_lock
      Dim wave = Raylib.LoadWaveFromMemory(FileType(data), data)
      Dim sound = Raylib.LoadSoundFromWave(wave)
      Raylib.UnloadWave(wave)
      If Not Yes(Raylib.IsSoundValid(sound)) Then Return -1
      Dim entry As New Entry
      entry.Voices.Add(sound)
      m_entries.Add(entry)
      Return m_entries.Count
    End SyncLock
  End Function

  ' A long sound is played from a file, which Raylib keeps open and reads as it plays (reading from memory would need the bytes
  ' to stay where they are for as long as the sound lives)
  Public Function LoadMusic(data As Byte()) As Integer Implements IAudioEngine.LoadMusic
    Dim tempFile = Path.Combine(Path.GetTempPath(), "pge-" & Guid.NewGuid().ToString("N") & FileType(data))
    File.WriteAllBytes(tempFile, data)
    SyncLock m_lock
      Dim stream = Raylib.LoadMusicStream(tempFile)
      If Not Yes(Raylib.IsMusicValid(stream)) Then
        File.Delete(tempFile)
        Return -1
      End If
      m_entries.Add(New Entry With {.IsStream = True, .Stream = stream, .TempFile = tempFile})
      Return m_entries.Count
    End SyncLock
  End Function

  Public Sub Play(id As Integer, looping As Boolean, volume As Single) Implements IAudioEngine.Play
    SyncLock m_lock
      Dim entry = Find(id)
      If entry Is Nothing Then Return

      If entry.IsStream Then
        entry.Stream.Looping = looping
        Raylib.SetMusicVolume(entry.Stream, volume)
        Raylib.PlayMusicStream(entry.Stream)
        entry.StreamPlaying = True
        Return
      End If

      ' A sound that is still playing gets another voice, so the same sound can play over itself; with all the voices busy, the
      ' first one starts again
      Dim voice As RlSound = entry.Voices(0)
      Dim found = False
      For Each candidate In entry.Voices
        If Not Yes(Raylib.IsSoundPlaying(candidate)) Then
          voice = candidate
          found = True
          Exit For
        End If
      Next
      If Not found AndAlso entry.Voices.Count < MaxVoices Then
        voice = Raylib.LoadSoundAlias(entry.Voices(0))
        entry.Voices.Add(voice)
      End If
      entry.Looping = looping
      Raylib.SetSoundVolume(voice, volume)
      Raylib.PlaySound(voice)
    End SyncLock
  End Sub

  Public Sub StopPlaying(id As Integer) Implements IAudioEngine.StopPlaying
    SyncLock m_lock
      StopEntry(Find(id))
    End SyncLock
  End Sub

  Public Sub StopAll() Implements IAudioEngine.StopAll
    SyncLock m_lock
      For Each entry In m_entries
        StopEntry(entry)
      Next
    End SyncLock
  End Sub

  Private Shared Sub StopEntry(entry As Entry)
    If entry Is Nothing Then Return
    entry.Looping = False
    If entry.IsStream Then
      Raylib.StopMusicStream(entry.Stream)
      entry.StreamPlaying = False
    Else
      For Each voice In entry.Voices
        Raylib.StopSound(voice)
      Next
    End If
  End Sub

  Private Function Find(id As Integer) As Entry
    Return If(id >= 1 AndAlso id <= m_entries.Count, m_entries(id - 1), Nothing)
  End Function

  ' Runs on a thread of its own: feeds the music Raylib is playing, and starts a sound again when it has finished and is to loop
  Private Sub Feed()
    While m_running
      SyncLock m_lock
        For Each entry In m_entries
          If entry.IsStream Then
            If entry.StreamPlaying Then Raylib.UpdateMusicStream(entry.Stream)
          ElseIf entry.Looping Then
            Dim playing = False
            For Each voice In entry.Voices
              If Yes(Raylib.IsSoundPlaying(voice)) Then playing = True
            Next
            If Not playing Then Raylib.PlaySound(entry.Voices(0))
          End If
        Next
      End SyncLock
      Thread.Sleep(10)
    End While
  End Sub

  Public Sub Dispose() Implements IDisposable.Dispose
    m_running = False
    m_thread?.Join()
    SyncLock m_lock
      For Each entry In m_entries
        If entry.IsStream Then
          Raylib.UnloadMusicStream(entry.Stream)
          Try
            File.Delete(entry.TempFile)
          Catch ex As IOException
            ' A temporary file that stays is only untidy
          End Try
        Else
          ' The aliases borrow the first voice's data, so they go first
          For i = entry.Voices.Count - 1 To 1 Step -1
            Raylib.UnloadSoundAlias(entry.Voices(i))
          Next
          Raylib.UnloadSound(entry.Voices(0))
        End If
      Next
      m_entries.Clear()
    End SyncLock
    Raylib.CloseAudioDevice()
  End Sub

End Class
