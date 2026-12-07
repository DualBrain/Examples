' Inspired by: "A Request! Then Some Terrible Code." -- @javidx9
' https://youtu.be/oJGx8cqaJLc

Imports System.Threading
Imports System.Math

Module Program

  Private Const Width As Integer = 80 ' the cave is 80 characters wide...
  Private Const Rows As Integer = 28 ' ...and keeps 28 rows of it

  Private Declare Function GetAsyncKeyState Lib "user32.dll" (virtualKeyCode As Integer) As Short

  Sub Main()

    If Console.WindowWidth < Width OrElse Console.WindowHeight < 30 Then
      Console.WriteLine("Make the console window at least 80 characters wide and 30 lines high, then run it again.")
      Return
    End If

    Dim s(Width * Rows - 1) As Char ' the cave: one row is written per frame, and the rows scroll past the player
    Array.Fill(s, " "c)

    Dim tp1 As DateTime = Now()
    Dim tp2 As DateTime = tp1

    Dim t As Single = 0.0F, f As Single = 0.0F, tt As Single = 0.0F ' Timing Variables
    Dim w As Single = 20.0F, m As Single = 40.0F, tw As Single = 20.0F, tm As Single = 40.0F ' World Shape Variables
    Dim e As Single = 1.0F, c As Single = 40.0F ' Difficulty, Player Position
    Dim r As Integer = 0, h As Integer = 1000 ' Row being written, Player Health

    Console.Clear()
    Console.CursorVisible = False

    While h > 0

      ' Timing
      Thread.Sleep(25)
      tp2 = Now()
      f = CSng((tp2 - tp1).TotalSeconds) : tp1 = tp2
      t += f : tt += f

      ' Get and Handle Input (37 is the left arrow key, 39 the right)
      If GetAsyncKeyState(37) <> 0 Then c -= 40.0F * f
      If GetAsyncKeyState(39) <> 0 Then c += 40.0F * f
      c = Max(3.0F, Min(CSng(Width - 4), c))

      ' Update World
      If t >= 1.5F Then
        t -= 1.5F : tw = CSng(Rnd() * 10 + 10) : tm = CSng(Rnd() * (76 - (CInt(tw) >> 1)) + 4)
      End If
      e += f * 0.001F : w += (tw - w) * e * f : m += (tm - m) * e * f
      Dim p = CSng(Sin(tt * e)) * m / 2.0F + 40.0F

      ' Fill Row
      For x = 0 To Width - 2
        If x + 1 < p - w / 2 OrElse x > p + w / 2 Then
          s(r * Width + x) = "."c
        ElseIf x = CInt(p - w / 2) OrElse x = CInt(p + w / 2) Then
          s(r * Width + x) = "#"c
        Else
          s(r * Width + x) = " "c
        End If
      Next
      s(r * Width + Width - 1) = " "c

      ' Scrolling Effect
      r = (r + 1) Mod Rows

      ' Draw To Screen: the whole picture is built first and written in one go, which keeps it from flickering
      Dim lines(Rows - 1) As String
      For y = 0 To Rows - 1
        lines(y) = If(y = 0, New String(" "c, Width - 1), New String(s, ((y + r) Mod Rows) * Width, Width - 1))
      Next

      ' The player is three lines of five characters, centered on the player position
      Dim at = CInt(c) - 2
      lines(2) = Overlay(lines(2), "O-V-O", at)
      lines(3) = Overlay(lines(3), " O-O ", at)
      lines(4) = Overlay(lines(4), "  V  ", at)

      ' Collision Checking & Health Update (the rock is the dot)
      If s(((4 + r) Mod Rows) * Width + CInt(c) - 2) = "."c Then h -= Max(1, CInt(f * 200.0F)) ' about 200 health a second

      ' Draw HUD
      Dim hud = $"Cave Diver - Left Arrow / Right Arrow - Survive!   Distance: {CInt(tt * 100.0F),7}   Health: {Max(h, 0),4}"

      Console.SetCursorPosition(0, 0)
      Console.Write(String.Join(Environment.NewLine, lines))
      Console.SetCursorPosition(0, Rows)
      Console.Write(New String("="c, Width - 1))
      Console.SetCursorPosition(0, Rows + 1)
      Console.Write(hud.PadRight(Width - 1))

    End While

    Console.SetCursorPosition(0, Rows + 1)
    Console.Write("Dead... press Enter to quit.".PadRight(Width - 1))
    Console.CursorVisible = True
    Console.ReadLine()

  End Sub

  ' Puts the text over a line, starting at a column.
  Private Function Overlay(line As String, text As String, column As Integer) As String
    If column < 0 OrElse column + text.Length > line.Length Then Return line
    Return line.Substring(0, column) & text & line.Substring(column + text.Length)
  End Function

End Module
