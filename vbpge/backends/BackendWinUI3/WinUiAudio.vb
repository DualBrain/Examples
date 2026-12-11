Imports Windows.Media.Core
Imports Windows.Media.Playback
Imports Windows.Storage.Streams
Imports VbPixelGameEngine

' The Windows App SDK's own audio, as a sound engine for the library's Sound extension. WinUI 3 has the Windows.Media.Playback
' MediaPlayer, which plays a sound through Windows' media pipeline (WAV, MP3, OGG, FLAC and what else Windows knows) and mixes whatever
' plays, so nothing is mixed here: this class only hands the sounds over. The game does not know the difference, it calls
' Sound.LoadAudioSample, Sound.PlaySample and the rest, and chooses the engine with one line: Sound.InitialiseAudio(WinUiAudio.Backend).
'
' Unlike WPF's MediaPlayer, this one can play from memory (a MediaSource made from a stream), so no temporary files are needed. One
' MediaPlayer is one playing, so playing a sound again before it has finished is another player, with a stream of its own (a
' source can only be used by one player). A player tells when it is done from a thread of the pool, not the game's thread, so the
' lists of players are locked.

''' <summary>The Windows media player as an <see cref="IAudioEngine"/>. Choose it with <c>Sound.InitialiseAudio(WinUiAudio.Backend)</c>.</summary>
Friend NotInheritable Class WinUiAudio
  Implements IAudioEngine

  ''' <summary>The engine to give to <c>Sound.InitialiseAudio</c>.</summary>
  Public Shared ReadOnly Property Backend As New AudioBackend("WinUI audio (MediaPlayer)", Function() New WinUiAudio)

  ' One sound that has been loaded, and the players that are playing it
  Private NotInheritable Class Entry
    Public Data As Byte()
    Public ContentType As String
    Public ReadOnly Players As New List(Of MediaPlayer)
  End Class

  Private ReadOnly m_entries As New List(Of Entry)
  Private ReadOnly m_lock As New Object

  Public Function Open(settings As AudioSettings) As Boolean Implements IAudioEngine.Open
    Return True
  End Function

  ' A stream has no file name to tell the format from, so the player is told, from what the file starts with
  Private Shared Function ContentType(data As Byte()) As String
    If data.Length >= 4 AndAlso data(0) = AscW("O"c) AndAlso data(1) = AscW("g"c) AndAlso data(2) = AscW("g"c) Then Return "audio/ogg"
    If data.Length >= 4 AndAlso data(0) = AscW("f"c) AndAlso data(1) = AscW("L"c) AndAlso data(2) = AscW("a"c) Then Return "audio/flac"
    If data.Length >= 3 AndAlso data(0) = AscW("I"c) AndAlso data(1) = AscW("D"c) AndAlso data(2) = AscW("3"c) Then Return "audio/mpeg"
    If data.Length >= 2 AndAlso data(0) = &HFF AndAlso (data(1) And &HE0) = &HE0 Then Return "audio/mpeg"
    Return "audio/wav"
  End Function

  Public Function LoadSample(data As Byte()) As Integer Implements IAudioEngine.LoadSample
    If data Is Nothing OrElse data.Length = 0 Then Return -1
    SyncLock m_lock
      m_entries.Add(New Entry With {.Data = data, .ContentType = ContentType(data)})
      Return m_entries.Count
    End SyncLock
  End Function

  ' The player reads the stream as it plays, so music is loaded the same way
  Public Function LoadMusic(data As Byte()) As Integer Implements IAudioEngine.LoadMusic
    Return LoadSample(data)
  End Function

  Public Sub Play(id As Integer, looping As Boolean, volume As Single) Implements IAudioEngine.Play
    Dim entry = Find(id)
    If entry Is Nothing Then Return

    ' A stream of its own, made from the bytes
    Dim stream As New InMemoryRandomAccessStream
    Dim writer As New DataWriter(stream)
    writer.WriteBytes(entry.Data)
    writer.StoreAsync().AsTask().GetAwaiter().GetResult()
    writer.DetachStream()
    stream.Seek(0)

    Dim player As New MediaPlayer
    player.Volume = Math.Clamp(volume, 0.0F, 1.0F)
    player.IsLoopingEnabled = looping
    ' When a sound that does not loop ends, its player is let go
    AddHandler player.MediaEnded,
      Sub(sender, e)
        SyncLock m_lock
          entry.Players.Remove(player)
        End SyncLock
        player.Dispose()
        stream.Dispose()
      End Sub
    player.Source = MediaSource.CreateFromStream(stream, entry.ContentType)
    SyncLock m_lock
      entry.Players.Add(player)
    End SyncLock
    player.Play()
  End Sub

  Public Sub StopPlaying(id As Integer) Implements IAudioEngine.StopPlaying
    Dim entry = Find(id)
    If entry Is Nothing Then Return
    Dim player As MediaPlayer = Nothing
    SyncLock m_lock
      If entry.Players.Count > 0 Then
        player = entry.Players(0)
        entry.Players.RemoveAt(0)
      End If
    End SyncLock
    player?.Dispose()
  End Sub

  Public Sub StopAll() Implements IAudioEngine.StopAll
    Dim all As New List(Of MediaPlayer)
    SyncLock m_lock
      For Each entry In m_entries
        all.AddRange(entry.Players)
        entry.Players.Clear()
      Next
    End SyncLock
    For Each player In all
      player.Dispose()
    Next
  End Sub

  Private Function Find(id As Integer) As Entry
    SyncLock m_lock
      Return If(id >= 1 AndAlso id <= m_entries.Count, m_entries(id - 1), Nothing)
    End SyncLock
  End Function

  Public Sub Dispose() Implements IDisposable.Dispose
    StopAll()
    SyncLock m_lock
      m_entries.Clear()
    End SyncLock
  End Sub

End Class
