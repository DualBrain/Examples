Imports System.IO
Imports System.Windows.Media
Imports VbPixelGameEngine

' WPF's own audio, as a sound engine for the library's Sound extension. WPF has MediaPlayer, which plays a sound file through Windows'
' media pipeline (WAV, MP3 and the other formats Windows knows), mixing whatever plays, so nothing is mixed here: this class only
' hands the sounds to WPF. The game does not know the difference, it calls Sound.LoadAudioSample, Sound.PlaySample and the rest, and
' chooses the engine with one line: Sound.InitialiseAudio(WpfAudio.Backend).
'
' MediaPlayer plays a file from a path or an address, not from memory, so each loaded sound is written to a temporary file (which
' is deleted when the sound engine is closed). One MediaPlayer is one playing, so playing a sound again before it has finished is
' another MediaPlayer. They belong to the window's thread, which is the thread the game runs on, since WPF owns the main thread.

''' <summary>WPF's MediaPlayer as an <see cref="IAudioEngine"/>. Choose it with <c>Sound.InitialiseAudio(WpfAudio.Backend)</c>.</summary>
Friend NotInheritable Class WpfAudio
  Implements IAudioEngine

  ''' <summary>The engine to give to <c>Sound.InitialiseAudio</c>.</summary>
  Public Shared ReadOnly Property Backend As New AudioBackend("WPF audio (MediaPlayer)", Function() New WpfAudio)

  ' One sound that has been loaded, and the players that are playing it
  Private NotInheritable Class Entry
    Public Path As String
    Public ReadOnly Players As New List(Of MediaPlayer)
  End Class

  Private ReadOnly m_entries As New List(Of Entry)

  Public Function Open(settings As AudioSettings) As Boolean Implements IAudioEngine.Open
    Return True
  End Function

  ' MediaPlayer works out the format from the file's extension, so the extension has to be right
  Private Shared Function Extension(data As Byte()) As String
    If data.Length >= 4 AndAlso data(0) = AscW("O"c) AndAlso data(1) = AscW("g"c) AndAlso data(2) = AscW("g"c) Then Return ".ogg"
    If data.Length >= 3 AndAlso data(0) = AscW("I"c) AndAlso data(1) = AscW("D"c) AndAlso data(2) = AscW("3"c) Then Return ".mp3"
    If data.Length >= 2 AndAlso data(0) = &HFF AndAlso (data(1) And &HE0) = &HE0 Then Return ".mp3"
    Return ".wav"
  End Function

  Public Function LoadSample(data As Byte()) As Integer Implements IAudioEngine.LoadSample
    Dim file = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "pge-" & Guid.NewGuid().ToString("N") & Extension(data))
    Try
      IO.File.WriteAllBytes(file, data)
    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
      Return -1
    End Try
    m_entries.Add(New Entry With {.Path = file})
    Return m_entries.Count
  End Function

  ' MediaPlayer reads the file as it plays, so music is loaded the same way
  Public Function LoadMusic(data As Byte()) As Integer Implements IAudioEngine.LoadMusic
    Return LoadSample(data)
  End Function

  Public Sub Play(id As Integer, looping As Boolean, volume As Single) Implements IAudioEngine.Play
    Dim entry = Find(id)
    If entry Is Nothing Then Return

    Dim player As New MediaPlayer
    player.Volume = Math.Clamp(volume, 0.0F, 1.0F)
    ' When the sound ends it plays again from the start (a loop) or its player is let go
    AddHandler player.MediaEnded,
      Sub(sender, e)
        If looping Then
          player.Position = TimeSpan.Zero
          player.Play()
        Else
          player.Close()
          entry.Players.Remove(player)
        End If
      End Sub
    player.Open(New Uri(entry.Path))
    player.Play()
    entry.Players.Add(player)
  End Sub

  Public Sub StopPlaying(id As Integer) Implements IAudioEngine.StopPlaying
    Dim entry = Find(id)
    If entry Is Nothing OrElse entry.Players.Count = 0 Then Return
    Dim player = entry.Players(0)
    entry.Players.RemoveAt(0)
    player.Stop()
    player.Close()
  End Sub

  Public Sub StopAll() Implements IAudioEngine.StopAll
    For Each entry In m_entries
      For Each player In entry.Players
        player.Stop()
        player.Close()
      Next
      entry.Players.Clear()
    Next
  End Sub

  Private Function Find(id As Integer) As Entry
    Return If(id >= 1 AndAlso id <= m_entries.Count, m_entries(id - 1), Nothing)
  End Function

  Public Sub Dispose() Implements IDisposable.Dispose
    StopAll()
    For Each entry In m_entries
      Try
        IO.File.Delete(entry.Path)
      Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
        ' A temporary file that stays is only untidy
      End Try
    Next
    m_entries.Clear()
  End Sub

End Class
