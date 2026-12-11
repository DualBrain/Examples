Imports Microsoft.AspNetCore.Components
Imports Microsoft.AspNetCore.Components.CompilerServices
Imports Microsoft.AspNetCore.Components.Rendering
Imports Microsoft.AspNetCore.Components.Routing

' The page's root component: a router that shows the page (Pages/Index.vb) for the address, and says so when there is none.
' This is what a Razor file (App.razor) is turned into when a project builds; Visual Basic has no Razor, so it is written out by hand,
' as OpenSilver's own template does it. The numbers are the places the pieces have in the tree, which only have to be different.

Public Class Root
  Inherits ComponentBase

  Protected Overrides Sub BuildRenderTree(builder As RenderTreeBuilder)

    builder.OpenComponent(Of Router)(0)
    builder.AddAttribute(1, "AppAssembly", RuntimeHelpers.TypeCheck(GetType(Program).Assembly))
    builder.AddAttribute(3, "Found", RuntimeHelpers.TypeCheck(New RenderFragment(Of RouteData)(
      Function(routeData) Sub(builder2 As RenderTreeBuilder)
                            builder2.OpenComponent(Of RouteView)(4)
                            builder2.AddAttribute(5, "RouteData", RuntimeHelpers.TypeCheck(routeData))
                            builder2.CloseComponent()
                          End Sub)))
    builder.AddAttribute(7, "NotFound", New RenderFragment(
      Sub(builder2)
        builder2.OpenComponent(Of LayoutView)(8)
        builder2.AddAttribute(9, "ChildContent", New RenderFragment(Sub(builder3) builder3.AddMarkupContent(10, "<p>Sorry, there's nothing at this address.</p>")))
        builder2.CloseComponent()
      End Sub))
    builder.CloseComponent()

  End Sub

End Class
