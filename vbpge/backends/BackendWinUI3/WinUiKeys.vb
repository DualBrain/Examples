Imports System.Collections.Generic
Imports VbPixelGameEngine
Imports EngineKey = VbPixelGameEngine.PixelGameEngine.Key
Imports Windows.System

' WinUI's key names (the Windows virtual keys) to the engine's. They name the key by what it is labeled (the layout), so a French
' keyboard's A key is A, wherever it sits.
Friend NotInheritable Class WinUiKeys

  Private Sub New()
  End Sub

  Private Shared ReadOnly Map As Dictionary(Of VirtualKey, EngineKey) = Build()

  Public Shared Function TryMap(key As VirtualKey, ByRef mapped As EngineKey) As Boolean
    Return Map.TryGetValue(key, mapped)
  End Function

  Private Shared Function Build() As Dictionary(Of VirtualKey, EngineKey)

    Dim m As New Dictionary(Of VirtualKey, EngineKey)

    For i = 0 To 25 : m(CType(CInt(VirtualKey.A) + i, VirtualKey)) = CType(CInt(EngineKey.A) + i, EngineKey) : Next ' A-Z
    For i = 0 To 9 : m(CType(CInt(VirtualKey.Number0) + i, VirtualKey)) = CType(CInt(EngineKey.K0) + i, EngineKey) : Next ' 0-9
    For i = 0 To 11 : m(CType(CInt(VirtualKey.F1) + i, VirtualKey)) = CType(CInt(EngineKey.F1) + i, EngineKey) : Next ' F1-F12
    For i = 0 To 9 : m(CType(CInt(VirtualKey.NumberPad0) + i, VirtualKey)) = CType(CInt(EngineKey.NP0) + i, EngineKey) : Next ' keypad 0-9

    m(VirtualKey.Up) = EngineKey.UP : m(VirtualKey.Down) = EngineKey.DOWN : m(VirtualKey.Left) = EngineKey.LEFT : m(VirtualKey.Right) = EngineKey.RIGHT
    m(VirtualKey.Enter) = EngineKey.ENTER : m(VirtualKey.Escape) = EngineKey.ESCAPE : m(VirtualKey.Back) = EngineKey.BACK
    m(VirtualKey.Tab) = EngineKey.TAB : m(VirtualKey.Space) = EngineKey.SPACE : m(VirtualKey.CapitalLock) = EngineKey.CAPS_LOCK
    m(VirtualKey.Scroll) = EngineKey.SCROLL : m(VirtualKey.Pause) = EngineKey.PAUSE
    m(VirtualKey.Insert) = EngineKey.INS : m(VirtualKey.Delete) = EngineKey.DEL
    m(VirtualKey.Home) = EngineKey.HOME : m(VirtualKey.End) = EngineKey.END
    m(VirtualKey.PageUp) = EngineKey.PGUP : m(VirtualKey.PageDown) = EngineKey.PGDN

    m(VirtualKey.Multiply) = EngineKey.NP_MUL : m(VirtualKey.Divide) = EngineKey.NP_DIV : m(VirtualKey.Add) = EngineKey.NP_ADD
    m(VirtualKey.Subtract) = EngineKey.NP_SUB : m(VirtualKey.Decimal) = EngineKey.NP_DECIMAL

    ' The key that is either side's Control, Shift or Alt is reported as the one, and as the left and right ones
    m(VirtualKey.Control) = EngineKey.CTRL : m(VirtualKey.LeftControl) = EngineKey.CTRL : m(VirtualKey.RightControl) = EngineKey.CTRL
    m(VirtualKey.Shift) = EngineKey.SHIFT : m(VirtualKey.LeftShift) = EngineKey.SHIFT : m(VirtualKey.RightShift) = EngineKey.SHIFT
    m(VirtualKey.Menu) = EngineKey.ALT : m(VirtualKey.LeftMenu) = EngineKey.ALT : m(VirtualKey.RightMenu) = EngineKey.ALT

    ' The keys WinUI has no names for are the Windows virtual key codes: =, comma, minus and period, then the punctuation keys
    m(CType(&HBB, VirtualKey)) = EngineKey.EQUALS : m(CType(&HBC, VirtualKey)) = EngineKey.COMMA
    m(CType(&HBD, VirtualKey)) = EngineKey.MINUS : m(CType(&HBE, VirtualKey)) = EngineKey.PERIOD
    m(CType(&HBA, VirtualKey)) = EngineKey.OEM_1 : m(CType(&HBF, VirtualKey)) = EngineKey.OEM_2 : m(CType(&HC0, VirtualKey)) = EngineKey.OEM_3
    m(CType(&HDB, VirtualKey)) = EngineKey.OEM_4 : m(CType(&HDC, VirtualKey)) = EngineKey.OEM_5
    m(CType(&HDD, VirtualKey)) = EngineKey.OEM_6 : m(CType(&HDE, VirtualKey)) = EngineKey.OEM_7

    Return m

  End Function

End Class
