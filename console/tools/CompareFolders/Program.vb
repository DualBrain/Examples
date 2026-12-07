Imports System.IO

Module Program

  ' Files that folders collect on their own and that are not worth comparing.
  Private ReadOnly Ignored As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
    "desktop.ini", "thumbs.db", ".ds_store"}

  Function Main(args As String()) As Integer

    If args.Length <> 2 Then
      Console.WriteLine("Usage: CompareFolders <first folder> <second folder>")
      Console.WriteLine("Lists the files only one folder has, and the files whose size differs.")
      Return 2
    End If

    Dim first = Path.GetFullPath(args(0))
    Dim second = Path.GetFullPath(args(1))

    For Each folder In {first, second}
      If Not Directory.Exists(folder) Then
        Console.WriteLine($"Folder not found: {folder}")
        Return 2
      End If
    Next

    Dim firstFiles = ListFiles(first)
    Dim secondFiles = ListFiles(second)
    Dim differences = 0

    ' Every file the first folder has: is it in the second, and is it the same size?
    For Each entry In firstFiles.OrderBy(Function(e) e.Key, StringComparer.OrdinalIgnoreCase)
      Dim other As FileInfo = Nothing
      If Not secondFiles.TryGetValue(entry.Key, other) Then
        Console.WriteLine($"ONLY IN FIRST:  {entry.Key}")
        differences += 1
      ElseIf other.Length <> entry.Value.Length Then
        Console.WriteLine($"DIFFERENT SIZE: {entry.Key} ({entry.Value.Length:N0} and {other.Length:N0} bytes)")
        differences += 1
      End If
    Next

    ' Then the files only the second folder has.
    For Each name In secondFiles.Keys.OrderBy(Function(k) k, StringComparer.OrdinalIgnoreCase)
      If Not firstFiles.ContainsKey(name) Then
        Console.WriteLine($"ONLY IN SECOND: {name}")
        differences += 1
      End If
    Next

    Console.WriteLine()
    Console.WriteLine($"{firstFiles.Count:N0} files in the first folder, {secondFiles.Count:N0} in the second, {differences:N0} differences.")
    Return If(differences = 0, 0, 1)

  End Function

  ' Every file under a folder, keyed by its path relative to that folder.
  Private Function ListFiles(root As String) As Dictionary(Of String, FileInfo)

    Dim files As New Dictionary(Of String, FileInfo)(StringComparer.OrdinalIgnoreCase)
    Dim options As New EnumerationOptions With {.RecurseSubdirectories = True, .IgnoreInaccessible = True}

    For Each path In Directory.EnumerateFiles(root, "*", options)
      If Ignored.Contains(IO.Path.GetFileName(path)) Then Continue For
      files(IO.Path.GetRelativePath(root, path).Replace("\"c, "/"c)) = New FileInfo(path)
    Next

    Return files

  End Function

End Module
