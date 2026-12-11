Imports System.IO

' The sound of a bounce: the clip in assets/boing.wav (a hit with its echo). The floor plays it as it is. The walls play the same clip
' with a higher sample rate written into a copy, which makes it faster and higher without touching a single sample, so one file gives
' the heavier floor hit and the lighter wall hit. A WAV file is a header that says how to play the numbers after it, so changing the
' rate in the header is all there is to it.
Friend Module BoingSounds

  ''' <summary>How much faster (and higher) the wall hit is than the floor hit.</summary>
  Private Const WallSpeed As Double = 1.5

  ''' <summary>The clip as a WAV file, or Nothing when it is not there (the demo is then silent).</summary>
  Public Function Floor() As Byte()
    Dim path = IO.Path.Combine(AppContext.BaseDirectory, "assets", "boing.wav")
    Return If(File.Exists(path), File.ReadAllBytes(path), Nothing)
  End Function

  ''' <summary>The same clip played faster: the sample rate in the "fmt " chunk is raised, and so is the bytes-per-second figure that goes with it.</summary>
  Public Function Wall(floorHit As Byte()) As Byte()
    If floorHit Is Nothing Then Return Nothing
    Dim wav = CType(floorHit.Clone(), Byte())
    Dim position = 12
    While position + 8 <= wav.Length
      Dim size = BitConverter.ToInt32(wav, position + 4)
      If wav(position) = AscW("f"c) AndAlso wav(position + 1) = AscW("m"c) AndAlso wav(position + 2) = AscW("t"c) AndAlso wav(position + 3) = AscW(" "c) Then
        Dim rate = CInt(BitConverter.ToInt32(wav, position + 12) * WallSpeed)
        Dim byteRate = CInt(BitConverter.ToInt32(wav, position + 16) * WallSpeed)
        BitConverter.GetBytes(rate).CopyTo(wav, position + 12)
        BitConverter.GetBytes(byteRate).CopyTo(wav, position + 16)
        Return wav
      End If
      position += 8 + size + (size And 1)
    End While
    Return wav
  End Function

End Module
