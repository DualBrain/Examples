Imports Android.Views
Imports VbPixelGameEngine
Imports EngineKey = VbPixelGameEngine.PixelGameEngine.Key

' Android's key codes to the engine's. They name the key by what it is labeled (the layout), so a French keyboard's A key is A,
' wherever it sits. A phone has few keys, but a keyboard on an emulator, a tablet's dock or a game pad sends them all.
Friend NotInheritable Class AndroidKeys

  Private Sub New()
  End Sub

  Private Shared ReadOnly Map As Dictionary(Of Keycode, EngineKey) = Build()

  Public Shared Function TryMap(key As Keycode, ByRef mapped As EngineKey) As Boolean
    Return Map.TryGetValue(key, mapped)
  End Function

  Private Shared Function Build() As Dictionary(Of Keycode, EngineKey)

    Dim m As New Dictionary(Of Keycode, EngineKey)

    For i = 0 To 25 : m(CType(CInt(Keycode.A) + i, Keycode)) = CType(CInt(EngineKey.A) + i, EngineKey) : Next ' A-Z
    For i = 0 To 9 : m(CType(CInt(Keycode.Num0) + i, Keycode)) = CType(CInt(EngineKey.K0) + i, EngineKey) : Next ' 0-9
    For i = 0 To 11 : m(CType(CInt(Keycode.F1) + i, Keycode)) = CType(CInt(EngineKey.F1) + i, EngineKey) : Next ' F1-F12
    For i = 0 To 9 : m(CType(CInt(Keycode.Numpad0) + i, Keycode)) = CType(CInt(EngineKey.NP0) + i, EngineKey) : Next ' keypad 0-9

    m(Keycode.DpadUp) = EngineKey.UP : m(Keycode.DpadDown) = EngineKey.DOWN : m(Keycode.DpadLeft) = EngineKey.LEFT : m(Keycode.DpadRight) = EngineKey.RIGHT
    m(Keycode.Enter) = EngineKey.ENTER : m(Keycode.NumpadEnter) = EngineKey.ENTER
    m(Keycode.Escape) = EngineKey.ESCAPE
    ' The Back button (or the system's back gesture) ends the game, as Escape does on the desktop
    m(Keycode.Back) = EngineKey.ESCAPE
    m(Keycode.Del) = EngineKey.BACK ' Android calls the Backspace key Del
    m(Keycode.ForwardDel) = EngineKey.DEL
    m(Keycode.Tab) = EngineKey.TAB : m(Keycode.Space) = EngineKey.SPACE : m(Keycode.CapsLock) = EngineKey.CAPS_LOCK
    m(Keycode.ScrollLock) = EngineKey.SCROLL : m(Keycode.Break) = EngineKey.PAUSE
    m(Keycode.Insert) = EngineKey.INS
    m(Keycode.MoveHome) = EngineKey.HOME : m(Keycode.MoveEnd) = EngineKey.END
    m(Keycode.PageUp) = EngineKey.PGUP : m(Keycode.PageDown) = EngineKey.PGDN

    m(Keycode.NumpadMultiply) = EngineKey.NP_MUL : m(Keycode.NumpadDivide) = EngineKey.NP_DIV : m(Keycode.NumpadAdd) = EngineKey.NP_ADD
    m(Keycode.NumpadSubtract) = EngineKey.NP_SUB : m(Keycode.NumpadDot) = EngineKey.NP_DECIMAL

    ' Either side's Control, Shift or Alt is the one key to the engine
    m(Keycode.CtrlLeft) = EngineKey.CTRL : m(Keycode.CtrlRight) = EngineKey.CTRL
    m(Keycode.ShiftLeft) = EngineKey.SHIFT : m(Keycode.ShiftRight) = EngineKey.SHIFT
    m(Keycode.AltLeft) = EngineKey.ALT : m(Keycode.AltRight) = EngineKey.ALT

    m(Keycode.Equals) = EngineKey.EQUALS : m(Keycode.Comma) = EngineKey.COMMA
    m(Keycode.Minus) = EngineKey.MINUS : m(Keycode.Period) = EngineKey.PERIOD
    m(Keycode.Semicolon) = EngineKey.OEM_1 : m(Keycode.Slash) = EngineKey.OEM_2 : m(Keycode.Grave) = EngineKey.OEM_3
    m(Keycode.LeftBracket) = EngineKey.OEM_4 : m(Keycode.Backslash) = EngineKey.OEM_5
    m(Keycode.RightBracket) = EngineKey.OEM_6 : m(Keycode.Apostrophe) = EngineKey.OEM_7

    Return m

  End Function

End Class
