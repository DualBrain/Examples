Imports System.Threading
Imports VbPixelGameEngine

''' <summary>Starts a window on a thread of its own, the way any program would start one.</summary>
Friend Module WindowStarter

  Friend Sub Launch(make As Func(Of PixelGameEngine), width As Integer, height As Integer, pixel As Integer)
    Dim t As New Thread(Sub()
                          Dim w = make()
                          If w.Construct(width, height, pixel, pixel) Then
                            Dim rc = w.Start()
                            Hub.Report($"A window finished: {rc}")
                          Else
                            Hub.Report("A window could not be constructed")
                          End If
                        End Sub)
    t.IsBackground = True
    t.Start()
  End Sub

End Module
