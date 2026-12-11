Imports System.Runtime.InteropServices

' What the C#/WinRT source generator writes for a C# class that inherits a WinUI class, written out by hand.
'
' Native AOT cannot look at a class while the program runs, so when WinUI calls back into a class of ours (OnLaunched on the
' application, MeasureOverride on a control) it needs to be told ahead of time which WinRT interfaces that class answers to. For a C#
' project the generator does it: the class is marked partial, and the generator adds the two attributes and a class like the ones
' below to it. A Visual Basic project gets no source generators, so without these the program builds and links, and then stops
' before its first window (a stowed exception in Microsoft.UI.Xaml.dll when WinUI first calls the class).
'
' It is small. For each class there is:
'   1. <WinRTRuntimeClassName("...")> and <WinRTExposedType(GetType(...))> on the class (see PgeApplication and PixelScreen), and
'   2. a class that implements IWinRTExposedTypeDetails and lists the interfaces, each as the interface's IID and the address of the
'      table of functions the C#/WinRT runtime has for it. The table comes from the projection (the ABI.* classes), and the IIDs are
'      here as plain numbers because the projection gives them as a ref return, which Visual Basic cannot read.
'
' What goes in the list depends on the class that is inherited, so it has to be done again for another base class. The C# generator
' shows it: publish a C# project that inherits the same class, with EmitCompilerGeneratedFiles on, and read the file it writes
' (*.WinRTVtable.g.cs and WinRTCCWVtable.g.cs). The IIDs can be read from the projection's IID properties by reflection.
' Classes that are only used as they are (Window, UserControl, a Grid that nothing inherits from) need none of this.

''' <summary>What the application class (<c>PgeApplication</c>, which inherits <c>Application</c>) answers to.</summary>
Friend NotInheritable Class PgeApplicationTypeDetails
  Implements WinRT.IWinRTExposedTypeDetails

  Public Function GetExposedInterfaces() As ComWrappers.ComInterfaceEntry() Implements WinRT.IWinRTExposedTypeDetails.GetExposedInterfaces
    Return {
      New ComWrappers.ComInterfaceEntry With {.IID = New Guid("a33e81ef-c665-503b-8827-d27ef1720a06"), .Vtable = ABI.Microsoft.UI.Xaml.IApplicationOverridesMethods.AbiToProjectionVftablePtr}}
  End Function

End Class

''' <summary>What the screen control (<c>PixelScreen</c>, which inherits <c>Grid</c>) answers to.</summary>
Friend NotInheritable Class PixelScreenTypeDetails
  Implements WinRT.IWinRTExposedTypeDetails

  Public Function GetExposedInterfaces() As ComWrappers.ComInterfaceEntry() Implements WinRT.IWinRTExposedTypeDetails.GetExposedInterfaces
    Return {
      New ComWrappers.ComInterfaceEntry With {.IID = New Guid("9034f41e-ab7b-59e7-8168-50de6b689dde"), .Vtable = ABI.Microsoft.UI.Xaml.IUIElementOverridesMethods.AbiToProjectionVftablePtr},
      New ComWrappers.ComInterfaceEntry With {.IID = New Guid("8f56119d-b96d-58d0-9916-d1c5e390f890"), .Vtable = ABI.Microsoft.UI.Composition.IAnimationObjectMethods.AbiToProjectionVftablePtr},
      New ComWrappers.ComInterfaceEntry With {.IID = New Guid("2180f1f5-b5d8-4bf6-920a-12006e63efef"), .Vtable = ABI.Microsoft.UI.Composition.IVisualElementMethods.AbiToProjectionVftablePtr},
      New ComWrappers.ComInterfaceEntry With {.IID = New Guid("bc950c8d-1db0-53aa-9dee-34271cd18ce6"), .Vtable = ABI.Microsoft.UI.Composition.IVisualElement2Methods.AbiToProjectionVftablePtr},
      New ComWrappers.ComInterfaceEntry With {.IID = New Guid("ffc6fd98-f38c-5904-9ce4-97a3427cf4ba"), .Vtable = ABI.Microsoft.UI.Xaml.IFrameworkElementOverridesMethods.AbiToProjectionVftablePtr}}
  End Function

End Class
