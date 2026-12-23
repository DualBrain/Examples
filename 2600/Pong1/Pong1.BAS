1 Hor2 = Hor2 + Key
2 If Ver1 > 90 Then Ver1 = 88
3 If Hit Then Ver1 = 9
4 Ver1 = Ver1 + If Ver1 Mod 2 Then 8 Else 92
5 Hor1 = Hor1 + 7
6 Goto 1