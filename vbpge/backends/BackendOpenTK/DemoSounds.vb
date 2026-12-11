Imports System.IO

' The sounds the demo plays, made in code so that no sound files are needed: a short plucked note for each key of a scale, and a few
' seconds of music that loops. Each is a complete 16-bit PCM WAV file held in memory, which every sound engine can load.
Friend Module DemoSounds

  Private Const SampleRate As Integer = 44100

  ''' <summary>The eight notes of a C major scale, from middle C.</summary>
  Public ReadOnly Frequencies As Double() = {261.63, 293.66, 329.63, 349.23, 392.0, 440.0, 493.88, 523.25}

  ''' <summary>A plucked note: a sine and its octave, with a quick start and a fade.</summary>
  Public Function Note(frequency As Double) As Byte()
    Return Wav(Pluck(frequency, 0.6))
  End Function

  ''' <summary>Four seconds of music: a C major arpeggio going up and coming back, eight notes of half a second. Every note has faded out by its end, so the loop has no seam.</summary>
  Public Function Music() As Byte()
    Dim notes = {130.81, 164.81, 196.0, 261.63, 196.0, 164.81, 196.0, 261.63}
    Dim stepFrames = SampleRate \ 2
    Dim mix(stepFrames * notes.Length - 1) As Short
    For i = 0 To notes.Length - 1
      Dim tone = Pluck(notes(i), 0.5)
      Array.Copy(tone, 0, mix, i * stepFrames, Math.Min(tone.Length, stepFrames))
    Next
    Return Wav(mix)
  End Function

  Private Function Pluck(frequency As Double, seconds As Double) As Short()
    Dim frames = CInt(SampleRate * seconds)
    Dim samples(frames - 1) As Short
    For i = 0 To frames - 1
      Dim t = i / SampleRate
      Dim attack = Math.Min(1.0, t / 0.005)
      Dim value = (Math.Sin(2 * Math.PI * frequency * t) + 0.35 * Math.Sin(4 * Math.PI * frequency * t)) * Math.Exp(-7 * t) * attack * 0.45
      samples(i) = CShort(value * 32767)
    Next
    Return samples
  End Function

  ''' <summary>Wraps mono 16-bit samples in a WAV file.</summary>
  Private Function Wav(samples As Short()) As Byte()
    Using stream As New MemoryStream, writer As New BinaryWriter(stream)
      Dim dataBytes = samples.Length * 2
      Tag(writer, "RIFF") : writer.Write(36 + dataBytes) : Tag(writer, "WAVE")
      Tag(writer, "fmt ") : writer.Write(16) : writer.Write(CShort(1)) : writer.Write(CShort(1))
      writer.Write(SampleRate) : writer.Write(SampleRate * 2) : writer.Write(CShort(2)) : writer.Write(CShort(16))
      Tag(writer, "data") : writer.Write(dataBytes)
      For Each s In samples : writer.Write(s) : Next
      writer.Flush()
      Return stream.ToArray()
    End Using
  End Function

  Private Sub Tag(writer As BinaryWriter, text As String)
    writer.Write(System.Text.Encoding.ASCII.GetBytes(text))
  End Sub

End Module
