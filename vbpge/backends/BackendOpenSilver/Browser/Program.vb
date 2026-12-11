Imports Microsoft.AspNetCore.Components.WebAssembly.Hosting

' The page that hosts the OpenSilver application in a web browser: the same for every OpenSilver application. It starts .NET's
' Blazor WebAssembly host, which shows the router in Root.vb in the page's "app" element.

Public Class Program

  ' C# writes this as an async Main that awaits RunAsync. Visual Basic has no async Main, so it starts the host and returns: in a
  ' browser the program goes on running after Main returns, driven by the page's events, which is all the await was waiting for.
  Public Shared Sub Main(args As String())
    Dim builder = WebAssemblyHostBuilder.CreateDefault(args)
    builder.RootComponents.Add(Of Root)("#app")
    Dim host = builder.Build()
    Dim running = host.RunAsync()
  End Sub

End Class
