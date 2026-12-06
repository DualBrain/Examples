' Maintains index.json, the catalog the VSCodeVB extension reads, from the samples themselves.
'
'   dotnet run --project ci-tools/Indexer -- index    write index.json
'   dotnet run --project ci-tools/Indexer -- check    validate every sample; fail if index.json is out of date
'   dotnet run --project ci-tools/Indexer -- build    check, then build each sample that supports this OS
'
' A sample is the folder that holds a .vbproj, inside a category folder (category/Name). What is read:
'   README.md  "# Title" (the name), the first paragraph after it (the description) and a "**Level:** Beginner" line
'   .vbproj    the target framework (a "-windows" one means Windows only) and the PackageReference list (needs)

Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Xml.Linq

Module Program

  Private ReadOnly Levels As String() = {"beginner", "intermediate", "advanced"}
  Private ReadOnly AllPlatforms As String() = {"windows", "linux", "macos"}
  Private ReadOnly SkipFolders As New HashSet(Of String) From {".git", ".github", "bin", "obj", "ci-tools", "docs"}
  Private Const DefaultTargetFramework As String = "net10.0" ' Directory.Build.props

  Private ReadOnly Errors As New List(Of String)

  Private Sub Fail(where As String, message As String)
    Errors.Add($"{where}: {message}")
  End Sub

  Class Sample
    Public Property Id As String = ""
    Public Property Category As String = ""
    Public Property Name As String = ""
    Public Property Description As String = ""
    Public Property Level As String = ""
    Public Property Project As String = ""
    Public Property Platforms As String() = {}
    Public Property Needs As String() = {}
  End Class

  Class Catalog
    Public Property Version As Integer = 1
    Public Property Samples As List(Of Sample) = New List(Of Sample)
  End Class

  Function Main(args As String()) As Integer

    Dim command = If(args.Length > 0, args(0), "")
    If command <> "index" AndAlso command <> "check" AndAlso command <> "build" Then
      Console.Error.WriteLine("usage: dotnet run --project ci-tools/Indexer -- index | check | build")
      Return 2
    End If

    Dim root = FindRoot()
    If root Is Nothing Then
      Console.Error.WriteLine("run this inside the Examples repository (no global.json found above the current folder)")
      Return 2
    End If

    Dim samples = Load(root)
    If Errors.Count > 0 Then
      Console.Error.WriteLine(String.Join(vbLf, Errors))
      Return 1
    End If

    Dim indexFile = Path.Combine(root, "index.json")
    Dim rendered = Render(samples)

    If command = "index" Then
      File.WriteAllText(indexFile, rendered)
      Console.WriteLine($"index.json: {samples.Count} sample(s)")
      Return 0
    End If

    Dim current = If(File.Exists(indexFile), File.ReadAllText(indexFile).Replace(vbCrLf, vbLf), "")
    If current <> rendered Then
      Console.Error.WriteLine("index.json is out of date: run  dotnet run --project ci-tools/Indexer -- index  and commit it.")
      Return 1
    End If
    Console.WriteLine($"{samples.Count} sample(s) valid, index.json current")

    If command = "build" Then Return BuildAll(root, samples)
    Return 0

  End Function

  Private Function FindRoot() As String
    Dim dir = New DirectoryInfo(Directory.GetCurrentDirectory())
    While dir IsNot Nothing
      If File.Exists(Path.Combine(dir.FullName, "global.json")) Then Return dir.FullName
      dir = dir.Parent
    End While
    Return Nothing
  End Function

  ' Folders that hold a .vbproj; a sample's own subfolders are not searched.
  Private Iterator Function FindSamples(dir As String, root As String) As IEnumerable(Of String)
    If dir <> root AndAlso Directory.EnumerateFiles(dir, "*.vbproj").Any() Then
      Yield dir
      Return
    End If
    For Each child In Directory.EnumerateDirectories(dir).OrderBy(Function(d) d, StringComparer.Ordinal)
      If Not SkipFolders.Contains(Path.GetFileName(child)) Then
        For Each found In FindSamples(child, root)
          Yield found
        Next
      End If
    Next
  End Function

  Private Function Load(root As String) As List(Of Sample)
    Dim samples As New List(Of Sample)
    For Each folder In FindSamples(root, root)
      Dim id = Path.GetRelativePath(root, folder).Replace("\"c, "/"c)
      Dim parts = id.Split("/"c)
      If parts.Length < 2 Then
        Fail(id, "a sample belongs in a category folder (category/Name)")
        Continue For
      End If
      Dim s As New Sample With {.Id = id, .Category = parts(0)}
      If ReadReadme(s, folder) AndAlso ReadProject(s, folder) Then samples.Add(s)
    Next
    Return samples.OrderBy(Function(x) x.Id, StringComparer.OrdinalIgnoreCase).ToList()
  End Function

  Private Function ReadReadme(s As Sample, dir As String) As Boolean

    Dim file = Path.Combine(dir, "README.md")
    If Not IO.File.Exists(file) Then
      Fail(s.Id, "README.md is missing")
      Return False
    End If

    Dim text = IO.File.ReadAllText(file).Replace(vbCrLf, vbLf)
    Dim lines = text.Split(vbLf)
    Dim i = 0
    While i < lines.Length AndAlso lines(i).Trim().Length = 0
      i += 1
    End While

    Dim title = If(i < lines.Length, Regex.Match(lines(i), "^# (.+?)\s*$"), Match.Empty)
    If Not title.Success Then
      Fail(s.Id, "README.md must start with a ""# Title"" line")
      Return False
    End If
    i += 1
    While i < lines.Length AndAlso lines(i).Trim().Length = 0
      i += 1
    End While

    Dim para As New List(Of String)
    While i < lines.Length AndAlso lines(i).Trim().Length > 0
      para.Add(lines(i).Trim())
      i += 1
    End While
    Dim description = String.Join(" ", para)

    Dim ok = True
    If description.Length = 0 OrElse Regex.IsMatch(description, "^(\*\*Level:\*\*|#)", RegexOptions.IgnoreCase) Then
      Fail(s.Id, "the first paragraph after the title must describe the sample")
      ok = False
    End If

    Dim level = Regex.Match(text, "^\*\*Level:\*\*[ \t]*(\S+)[ \t]*$", RegexOptions.IgnoreCase Or RegexOptions.Multiline)
    If Not level.Success OrElse Not Levels.Contains(level.Groups(1).Value.ToLowerInvariant()) Then
      Fail(s.Id, $"README.md needs a ""**Level:** Beginner"" line (one of {String.Join(", ", Levels)})")
      ok = False
    End If

    If ok Then
      s.Name = title.Groups(1).Value
      s.Description = description
      s.Level = level.Groups(1).Value.ToLowerInvariant()
    End If
    Return ok

  End Function

  Private Function ReadProject(s As Sample, dir As String) As Boolean

    Dim found = Directory.EnumerateFiles(dir, "*.vbproj").Select(AddressOf Path.GetFileName).ToList()
    If found.Count <> 1 Then
      Fail(s.Id, $"needs exactly one .vbproj (found {found.Count})")
      Return False
    End If

    Dim xml = XDocument.Load(Path.Combine(dir, found(0)))
    Dim ok = True

    If xml.Descendants("TargetFrameworks").Any() Then
      Fail(s.Id, "use a single <TargetFramework>")
      ok = False
    End If
    Dim tfm = xml.Descendants("TargetFramework").Select(Function(e) e.Value.Trim()).FirstOrDefault()
    If String.IsNullOrEmpty(tfm) Then tfm = DefaultTargetFramework
    If Not Regex.IsMatch(tfm, "^net1\d\.\d") Then
      Fail(s.Id, $"target framework {tfm}: samples target .NET 10 or later")
      ok = False
    End If
    If xml.Descendants("ProjectReference").Any() Then
      Fail(s.Id, "a ProjectReference breaks copying the sample out; reference a NuGet package")
      ok = False
    End If

    s.Project = found(0)
    s.Platforms = If(tfm.Contains("-windows", StringComparison.OrdinalIgnoreCase), {"windows"}, AllPlatforms)
    s.Needs = xml.Descendants("PackageReference").
      Select(Function(e) CStr(e.Attribute("Include"))).
      Where(Function(n) Not String.IsNullOrEmpty(n)).
      OrderBy(Function(n) n, StringComparer.OrdinalIgnoreCase).ToArray()
    Return ok

  End Function

  Private Function Render(samples As List(Of Sample)) As String
    Dim options As New JsonSerializerOptions With {
      .WriteIndented = True,
      .NewLine = vbLf,
      .PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
      .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    }
    Return JsonSerializer.Serialize(New Catalog With {.Samples = samples}, options) & vbLf
  End Function

  Private Function BuildAll(root As String, samples As List(Of Sample)) As Integer

    Dim os = If(RuntimeInformation.IsOSPlatform(OSPlatform.Windows), "windows",
             If(RuntimeInformation.IsOSPlatform(OSPlatform.OSX), "macos", "linux"))
    Dim mine = samples.Where(Function(x) x.Platforms.Contains(os)).ToList()
    Dim failed As New List(Of String)

    For Each s In mine
      Console.WriteLine($"build {s.Id}")
      Dim info As New ProcessStartInfo("dotnet") With {.UseShellExecute = False}
      For Each a In {"build", Path.Combine(root, s.Id, s.Project), "--nologo", "-v", "q"}
        info.ArgumentList.Add(a)
      Next
      Using p = Process.Start(info)
        p.WaitForExit()
        If p.ExitCode <> 0 Then failed.Add(s.Id)
      End Using
    Next

    Console.WriteLine($"{mine.Count - failed.Count} of {mine.Count} built on {os} ({samples.Count - mine.Count} skipped for another OS)")
    If failed.Count > 0 Then
      Console.Error.WriteLine($"failed: {String.Join(", ", failed)}")
      Return 1
    End If
    Return 0

  End Function

End Module
