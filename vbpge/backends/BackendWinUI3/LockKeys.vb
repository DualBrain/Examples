Imports System.Runtime.InteropServices
Imports VbPixelGameEngine

' The state of the keyboard's lock keys. WinUI reports the key presses but not whether Caps Lock or Num Lock is on, so this
' asks Windows (GetKeyState): the low bit of its answer is the lock's state.
Friend NotInheritable Class LockKeys

  Private Sub New()
  End Sub

  <DllImport("user32.dll")>
  Private Shared Function GetKeyState(virtKey As Integer) As Short
  End Function

  Private Const VK_CAPITAL As Integer = &H14
  Private Const VK_NUMLOCK As Integer = &H90

  Public Shared Function TryGet(lockKey As LockKey, ByRef isOn As Boolean) As Boolean
    Dim virtualKey As Integer
    Select Case lockKey
      Case LockKey.CapsLock : virtualKey = VK_CAPITAL
      Case LockKey.NumLock : virtualKey = VK_NUMLOCK
      Case Else : Return False
    End Select
    isOn = (GetKeyState(virtualKey) And 1) <> 0
    Return True
  End Function

End Class
