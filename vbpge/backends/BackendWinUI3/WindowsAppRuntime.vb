Imports System.Runtime.InteropServices

' What the Windows App SDK's own C# helper (UndockedRegFreeWinRT-AutoInitializer.cs) does for a self contained program. A Visual Basic
' project cannot compile that file, and it is only this:
'   - tell the runtime where the program is, so that it finds the copy of itself that sits next to the program;
'   - call one function in it that does nothing, so that its DLL is loaded and Windows can find the WinUI classes in it, without them
'     being registered on the computer (this is what makes the program need no installer).
Friend NotInheritable Class WindowsAppRuntime

  Private Sub New()
  End Sub

  <DllImport("Microsoft.WindowsAppRuntime.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
  Private Shared Function WindowsAppRuntime_EnsureIsLoaded() As Integer
  End Function

  ''' <summary>Call before the first WinUI object is made.</summary>
  Public Shared Sub Load()
    Environment.SetEnvironmentVariable("MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY", AppContext.BaseDirectory)
    WindowsAppRuntime_EnsureIsLoaded()
  End Sub

End Class
