Imports System.Collections.Concurrent
Imports System.Threading

' The only thing the windows share. Everything else in a window is its own.

''' <summary>What the windows share: how many are open, and a list of what they have reported. Plain shared objects, safe to use from any thread.</summary>
Friend Module Hub

  Friend Const MaxLog As Integer = 9

  Private s_open As Integer
  Private s_nextId As Integer
  Private ReadOnly s_log As New ConcurrentQueue(Of String)

  Friend ReadOnly Property OpenWindows As Integer
    Get
      Return Volatile.Read(s_open)
    End Get
  End Property

  Private s_closing As Integer

  ''' <summary>True once the program is closing: every window ends at its next frame.</summary>
  Friend ReadOnly Property Closing As Boolean
    Get
      Return Volatile.Read(s_closing) <> 0
    End Get
  End Property

  ''' <summary>Asks every window to close, then waits (up to <paramref name="timeoutMs"/>) until they all have, so each one gets to run its OnUserDestroy.</summary>
  Friend Sub CloseAll(timeoutMs As Integer)
    Volatile.Write(s_closing, 1)
    Dim waited = Stopwatch.StartNew()
    While OpenWindows > 0 AndAlso waited.ElapsedMilliseconds < timeoutMs
      Thread.Sleep(10)
    End While
    If OpenWindows > 0 Then Report($"{OpenWindows} window(s) did not close in time")
  End Sub

  Friend Function NextId() As Integer
    Return Interlocked.Increment(s_nextId)
  End Function

  Friend Sub Opened()
    Interlocked.Increment(s_open)
  End Sub

  Friend Sub Closed()
    Interlocked.Decrement(s_open)
  End Sub

  Friend Sub Report(text As String)
    s_log.Enqueue(text)
    Dim discard As String = Nothing
    While s_log.Count > MaxLog
      s_log.TryDequeue(discard)
    End While
    Console.WriteLine(text)
  End Sub

  Friend Function Recent() As String()
    Return s_log.ToArray()
  End Function

End Module
