Imports Microsoft.AspNetCore.Components
Imports Microsoft.AspNetCore.Components.Rendering
Imports OpenSilver.WebAssembly

Namespace Pages

  ' The one page: it shows nothing of its own, and starts the OpenSilver application (BackendOpenSilver.App), which puts its
  ' own content in the page.
  <Route("/")>
  Public Class Index
    Inherits ComponentBase

    Protected Overrides Sub BuildRenderTree(builder As RenderTreeBuilder)
    End Sub

    Protected Overrides Async Function OnInitializedAsync() As Task
      Await MyBase.OnInitializedAsync()
      Await Runner.RunApplicationAsync(Of BackendOpenSilver.App)()
    End Function

  End Class

End Namespace
