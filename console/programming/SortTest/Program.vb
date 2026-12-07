Option Explicit On
Option Strict On
Option Infer On

Module Program

	Sub Main()
		Const count = 1000
		'Create two copies of the same list of random numbers
		Dim x1(count - 1) As Double
		Dim x2(count - 1) As Double
		Randomize()
		For i = 0 To count - 1
			x1(i) = Rnd() * count
			x2(i) = x1(i)
		Next
		Print("Exchange Sort in VB! ..............")
		Dim watch = Stopwatch.StartNew()
		ExchangeSort(x1, count)
		watch.Stop()
		Print($"Time: {watch.Elapsed.TotalMilliseconds:0.000} ms")
		Print("")
		Print("Bubble Sort in VB! ..............")
		watch.Restart()
		Bubble_Sort(x2, count)
		watch.Stop()
		Print($"Time: {watch.Elapsed.TotalMilliseconds:0.000} ms")
	End Sub

	Private Sub Print(value As String)
		Console.WriteLine(value)
	End Sub

	Sub ExchangeSort(ByRef arr() As Double, n As Integer)
		For i = 0 To n - 1
			For j = i To n - 1
				If arr(j) < arr(i) Then
					Dim temp = arr(i)
					arr(i) = arr(j)
					arr(j) = temp
				End If
			Next
		Next
	End Sub

	Sub Bubble_Sort(ByRef item() As Double, itemCount As Integer)
		Dim counter = itemCount - 1 'rcbasic arrays start at 0 so the last index will be 1 less
		'label doLoop
		Dim hasChanged As Boolean
		Do
			hasChanged = False
			Dim i = 0 'rcbasic arrays start at index 0
			While i < counter
				If item(i) > item(i + 1) Then
					Dim temp = item(i)
					item(i) = item(i + 1)
					item(i + 1) = temp
					hasChanged = True
				End If
				i += 1
			End While

			counter -= 1
		Loop While hasChanged
	End Sub

End Module