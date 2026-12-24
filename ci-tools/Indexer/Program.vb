' Maintains index.json, the catalog the VSCodeVB extension reads, from the samples themselves.
'
'   dotnet run --project ci-tools/Indexer -- index    write index.json and INDEX.md
'   dotnet run --project ci-tools/Indexer -- check    validate every sample; fail if index.json or INDEX.md is out of date
'   dotnet run --project ci-tools/Indexer -- build    check, then build each sample that supports this OS
'
' A sample is the folder that holds a .vbproj, inside a technology folder, optionally a category folder (technology/Name, technology/category/Name, or with a folder above the category that is only for organizing, such as where an idea came from: technology/origin/category/Name). What is read:
'   README.md  "# Title" (the name), the first paragraph after it (the description) and a "**Level:** Beginner" line
'
' QBasic samples (the "qbasic" technology folder: programs that run in QBasic 1.1 as well) and QBasic Pro samples ("qbasicpro": programs that need the modern dialect) have no project: a sample is a folder with a README.md and a .bas file directly in it. The same
' README lines are read; the program is the .bas file the "Run it" command names (or the only .bas), and it runs on the Windows and Linux builds
' (the win64 and elf64 targets) unless a "**Runs on:**" line says otherwise; a sample for a machine whose BASIC we do not run (apple2e, atari-xl, c64, x16) runs on that machine. A
' "--dialect ID" on the "Run it" command is written to the index, so that an editor opens the sample in that BASIC. The other technology folders under the root are not scanned for .bas.
'   .vbproj    the target framework ("-windows" means Windows only, "-android" means Android, a WebAssembly SDK means a browser) and the
'              PackageReference list (needs). A folder inside the sample with a .vbproj of its own (Web, Android) adds its platform;
'              a sample that is only a library runs on what its folders run on. A "**Runs on:** Windows" line in the README overrides all of that.

Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Text.RegularExpressions
Imports System.Xml.Linq

Module Program

  ' Levels are numbered like course numbers: 101 is the first course, 401 the last.
  Private ReadOnly Levels As New SortedDictionary(Of Integer, String) From {
    {101, "Beginner"},
    {201, "Intermediate"},
    {301, "Advanced"},
    {401, "Why is this even in this list?"}}
  Private ReadOnly AllPlatforms As String() = {"windows", "linux", "macos"}
  ' Every platform a sample can run on, in the order they are shown, and how each is written
  Private ReadOnly PlatformNames As New Dictionary(Of String, String) From {
    {"windows", "Windows"}, {"linux", "Linux"}, {"macos", "macOS"}, {"webassembly", "WebAssembly"}, {"android", "Android"},
    {"apple2e", "Apple IIe"}, {"atari-xl", "Atari XL"}, {"c64", "Commodore 64"}, {"x16", "Commander X16"}}
  ' Technology folders whose BASIC we do not run: their samples run on the machine itself, which has the folder's name
  Private ReadOnly MachineTechnologies As New HashSet(Of String)(StringComparer.Ordinal) From {"apple2e", "atari-xl", "c64", "x16"}
  ' Technology folders whose samples are .bas programs instead of .vbproj projects
  Private ReadOnly BasicTechnologies As New HashSet(Of String)(StringComparer.Ordinal) From {"qbasic", "qbasicpro", "pdq", "gw", "basic-80", "basic-plus", "altair", "dartmouth", "2600", "trs3", "trs4", "x16", "c64", "atari-xl", "family", "apple2e", "secb", "amiga"}
  Private ReadOnly SkipFolders As New HashSet(Of String) From {".git", ".github", "bin", "obj", "ci-tools", "docs", "bbc2qb"}

  Private ReadOnly Errors As New List(Of String)

  Private Sub Fail(where As String, message As String)
    Errors.Add($"{where}: {message}")
  End Sub

  Class Sample
    Public Property Id As String = ""
    Public Property Technology As String = ""
    Public Property Category As String = ""
    Public Property Name As String = ""
    Public Property Description As String = ""
    Public Property Level As Integer
    Public Property LevelName As String = ""
    Public Property Project As String = ""
    ''' <summary>The dialect the README's "basic --run x.bas --dialect ID" line names, for a .bas sample whose line names one.</summary>
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Dialect As String = Nothing
    Public Property Platforms As String() = {}
    ''' <summary>The operating systems the build command builds this sample on (not written to index.json). A sample for Android, which
    ''' needs a workload and an SDK, is built by hand.</summary>
    <JsonIgnore>
    Public Property BuildOn As String() = {}
    ''' <summary>The platforms the README's "**Runs on:**" line names, when it has one (not written to index.json).</summary>
    <JsonIgnore>
    Public Property RunsOnDeclared As String() = Nothing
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

    ' The two generated files: the catalog the extension reads, and the one people read.
    Dim generated As New Dictionary(Of String, String) From {
      {"index.json", Render(samples)},
      {"INDEX.md", RenderCatalog(samples)}}

    If command = "index" Then
      For Each file In generated
        IO.File.WriteAllText(Path.Combine(root, file.Key), file.Value)
      Next
      Console.WriteLine($"index.json and INDEX.md: {samples.Count} sample(s)")
      Return 0
    End If

    ' --allow-stale: pull requests do not have to carry the generated files; the workflow regenerates them after the merge.
    Dim allowStale = args.Contains("--allow-stale")
    Dim outOfDate = False
    For Each file In generated
      Dim path = IO.Path.Combine(root, file.Key)
      Dim current = If(IO.File.Exists(path), IO.File.ReadAllText(path).Replace(vbCrLf, vbLf), "")
      If current <> file.Value Then
        If allowStale Then
          Console.WriteLine($"{file.Key} is out of date (allowed: it is regenerated after the merge).")
        Else
          Console.Error.WriteLine($"{file.Key} is out of date: run  dotnet run --project ci-tools/Indexer -- index  and commit it.")
          outOfDate = True
        End If
      End If
    Next
    If outOfDate Then Return 1
    Console.WriteLine($"{samples.Count} sample(s) valid")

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
    If dir <> root AndAlso IsBasicSample(dir, root) Then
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

  ' A folder inside a Basic technology folder (qbasic, qbasicpro, pdq, gw, basic-80, basic-plus, altair, dartmouth, 2600, trs3, trs4, x16, c64, atari-xl, family, apple2e, secb, amiga) with a README.md and a .bas file of its own.
  Private Function IsBasicSample(dir As String, root As String) As Boolean
    Dim relative = Path.GetRelativePath(root, dir).Replace("\"c, "/"c)
    If Not BasicTechnologies.Contains(relative.Split("/"c)(0)) OrElse relative.IndexOf("/"c) < 0 Then Return False
    Return File.Exists(Path.Combine(dir, "README.md")) AndAlso Directory.EnumerateFiles(dir, "*.bas").Any()
  End Function

  Private Function Load(root As String) As List(Of Sample)
    Dim samples As New List(Of Sample)
    For Each folder In FindSamples(root, root)
      Dim id = Path.GetRelativePath(root, folder).Replace("\"c, "/"c)
      Dim parts = id.Split("/"c)
      If parts.Length < 2 OrElse parts.Length > 4 Then
        Fail(id, "a sample is technology/Name, technology/category/Name or technology/origin/category/Name")
        Continue For
      End If
      Dim s As New Sample With {.Id = id, .Technology = parts(0), .Category = If(parts.Length >= 3, parts(parts.Length - 2), "")}
      Dim isBasic = BasicTechnologies.Contains(parts(0)) AndAlso Not Directory.EnumerateFiles(folder, "*.vbproj").Any()
      If ReadReadme(s, folder) AndAlso If(isBasic, ReadBasic(s, folder), ReadProject(s, folder)) Then samples.Add(s)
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

    Dim level = Regex.Match(text, "^\*\*Level:\*\*[ \t]*(\d+)[ \t]*$", RegexOptions.Multiline)
    Dim number As Integer
    If Not level.Success OrElse Not Integer.TryParse(level.Groups(1).Value, number) OrElse Not Levels.ContainsKey(number) Then
      Fail(s.Id, $"README.md needs a ""**Level:** 101"" line (one of {String.Join(", ", Levels.Keys)})")
      ok = False
    End If

    ' An optional "**Runs on:** Windows" line says where the sample runs when the project cannot (a Windows-only renderer in a plain
    ' net10.0 project, say). It names platforms the way the index writes them.
    Dim runsOn = Regex.Match(text, "^\*\*Runs on:\*\*[ \t]*(.+?)[ \t]*$", RegexOptions.Multiline)
    If runsOn.Success Then
      Dim declared As New List(Of String)
      For Each name In runsOn.Groups(1).Value.Split(","c).Select(Function(n) n.Trim())
        Dim key = PlatformNames.FirstOrDefault(Function(k) k.Value.Equals(name, StringComparison.OrdinalIgnoreCase)).Key
        If key Is Nothing Then
          Fail(s.Id, $"README.md ""**Runs on:**"" names {name}, which is not one of {String.Join(", ", PlatformNames.Values)}")
          ok = False
        Else
          declared.Add(key)
        End If
      Next
      s.RunsOnDeclared = declared.ToArray()
    End If

    If ok Then
      s.Name = title.Groups(1).Value
      s.Description = description
      s.Level = number
      s.LevelName = Levels(number)
    End If
    Return ok

  End Function

  ' A QBasic Pro sample: the program is what the README's "basic --build x.bas" / "basic --run x.bas" line names, else the only .bas file.
  Private Function ReadBasic(s As Sample, dir As String) As Boolean
    Dim files = Directory.EnumerateFiles(dir, "*.bas").Select(AddressOf Path.GetFileName).ToList()
    Dim text = IO.File.ReadAllText(Path.Combine(dir, "README.md"))
    Dim named = Regex.Match(text, "basic\s+--(?:build|run)\s+(\S+\.bas)", RegexOptions.IgnoreCase)
    If named.Success AndAlso files.Contains(named.Groups(1).Value, StringComparer.OrdinalIgnoreCase) Then
      s.Project = files.First(Function(f) f.Equals(named.Groups(1).Value, StringComparison.OrdinalIgnoreCase))
    ElseIf files.Count = 1 Then
      s.Project = files(0)
    Else
      Fail(s.Id, $"{files.Count} .bas files and the README's ""basic --build x.bas"" line names none of them")
      Return False
    End If
    Dim dialect = Regex.Match(text, "basic\s+--(?:build|run)\s+\S+\.bas\s+--dialect[ \t]+([A-Za-z0-9-]+)", RegexOptions.IgnoreCase)
    If dialect.Success Then s.Dialect = dialect.Groups(1).Value.ToUpperInvariant()
    Dim platforms = If(s.RunsOnDeclared, If(MachineTechnologies.Contains(s.Technology), {s.Technology}, {"windows", "linux"}))
    s.Platforms = PlatformNames.Keys.Where(Function(k) platforms.Contains(k)).ToArray()
    s.BuildOn = Array.Empty(Of String)()
    s.Needs = Array.Empty(Of String)()
    Return True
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
    If String.IsNullOrEmpty(tfm) Then
      Fail(s.Id, "the .vbproj needs a <TargetFramework> (a sample is copied out on its own, so nothing is inherited)")
      Return False
    End If
    If Not Regex.IsMatch(tfm, "^net1\d\.\d") Then
      Fail(s.Id, $"target framework {tfm}: samples target .NET 10 or later")
      ok = False
    End If
    For Each setting In {"LangVersion", "OptionExplicit", "OptionStrict", "OptionInfer", "OptionCompare", "UseWindowsForms", "TreatWarningsAsErrors", "RemoveIntegerChecks", "PublishAot", "InvariantGlobalization", "OptimizationPreference", "StackTraceSupport"}
      If Not xml.Descendants(setting).Any() Then
        Fail(s.Id, $"the .vbproj needs <{setting}> (latest, or On unless the README explains why not)")
        ok = False
      End If
    Next
    If xml.Descendants("ProjectReference").Any() Then
      Fail(s.Id, "a ProjectReference breaks copying the sample out; reference a NuGet package")
      ok = False
    End If

    s.Project = found(0)
    Dim own = TargetsOf(xml)
    ' A library cannot run by itself: where it runs is what the versions inside the sample (below) run on
    Dim isLibrary = xml.Descendants("OutputType").Any(Function(e) e.Value.Trim().Equals("Library", StringComparison.OrdinalIgnoreCase))
    Dim platforms As New List(Of String)
    If Not isLibrary Then platforms.AddRange(own)
    ' A folder inside the sample with a project of its own (Web, Android) is another version of the same sample
    For Each folder In Directory.EnumerateDirectories(dir).Where(Function(d) Not SkipFolders.Contains(Path.GetFileName(d)))
      Dim projects = Directory.EnumerateFiles(folder, "*.vbproj").ToList()
      If projects.Count <> 1 Then Continue For
      For Each p In TargetsOf(XDocument.Load(projects(0)))
        If Not platforms.Contains(p) Then platforms.Add(p)
      Next
    Next
    If platforms.Count = 0 Then platforms.AddRange(own)
    s.Platforms = PlatformNames.Keys.Where(Function(k) platforms.Contains(k)).ToArray()
    s.BuildOn = If(own.Contains("android"), Array.Empty(Of String)(), If(own.Contains("windows") AndAlso own.Length = 1, {"windows"}, AllPlatforms))
    If s.RunsOnDeclared IsNot Nothing Then
      s.Platforms = PlatformNames.Keys.Where(Function(k) s.RunsOnDeclared.Contains(k)).ToArray()
      s.BuildOn = s.BuildOn.Where(Function(k) s.RunsOnDeclared.Contains(k)).ToArray()
    End If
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

  ' INDEX.md: every sample, by technology and then category, for reading on GitHub.
  Private Function RenderCatalog(samples As List(Of Sample)) As String

    Dim text As New System.Text.StringBuilder()
    text.Append("# Index of examples").Append(vbLf).Append(vbLf)
    text.Append($"{samples.Count} samples. Open a folder to read its README, which says how to run it.").Append(vbLf).Append(vbLf)
    text.Append("Levels are numbered like courses: ")
    text.Append(String.Join(", ", Levels.Select(Function(l) $"**{l.Key}** {If(l.Key = 401, "is for the ones that make you ask why they are even in this list", l.Value.ToLowerInvariant())}")))
    text.Append(".").Append(vbLf)

    For Each technology In samples.GroupBy(Function(s) s.Technology).OrderBy(Function(g) g.Key, StringComparer.Ordinal)

      text.Append(vbLf).Append($"## {technology.Key}").Append(vbLf)

      ' Samples that sit directly in the technology folder come first, then each category.
      For Each category In technology.GroupBy(Function(s) s.Category).OrderBy(Function(g) g.Key, StringComparer.Ordinal)

        If category.Key.Length > 0 Then text.Append(vbLf).Append($"### {category.Key}").Append(vbLf)
        text.Append(vbLf)
        text.Append("| Sample | Level | Runs on | Uses | About |").Append(vbLf)
        text.Append("| --- | --- | --- | --- | --- |").Append(vbLf)

        For Each s In category.OrderBy(Function(x) x.Name, StringComparer.OrdinalIgnoreCase)
          Dim level = s.Level.ToString()
          Dim runsOn = If(s.Platforms.SequenceEqual({"windows"}), "Windows only", String.Join(", ", s.Platforms.Select(Function(k) PlatformNames(k))))
          Dim uses = String.Join(", ", s.Needs.Select(Function(n) $"[{n}](https://www.nuget.org/packages/{n})"))
          ' A package named in the description links to its NuGet page too.
          Dim about = s.Description.Replace("|", "\|")
          For Each n In s.Needs
            Dim at = about.IndexOf(n, StringComparison.Ordinal)
            If at >= 0 Then about = about.Substring(0, at) & $"[{n}](https://www.nuget.org/packages/{n})" & about.Substring(at + n.Length)
          Next
          text.Append($"| [{s.Name}]({s.Id}) | {level} | {runsOn} | {uses} | {about} |").Append(vbLf)
        Next

      Next

    Next

    text.Append(vbLf).Append("---").Append(vbLf).Append(vbLf)
    text.Append("*This file is generated from the samples by `ci-tools/Indexer`: do not edit it by hand.*").Append(vbLf)

    Return text.ToString()

  End Function

  ' What a project runs on, from its SDK and target framework: a WebAssembly SDK is a browser, "-android" is Android, "-windows" is
  ' Windows only, and any other .NET 10 project runs on Windows, Linux and macOS.
  Private Function TargetsOf(xml As XDocument) As String()
    Dim sdk = If(CStr(xml.Root?.Attribute("Sdk")), "")
    Dim tfm = xml.Descendants("TargetFramework").Select(Function(e) e.Value.Trim()).FirstOrDefault()
    If sdk.Contains("WebAssembly", StringComparison.OrdinalIgnoreCase) Then Return {"webassembly"}
    If tfm IsNot Nothing AndAlso tfm.Contains("-android", StringComparison.OrdinalIgnoreCase) Then Return {"android"}
    If tfm IsNot Nothing AndAlso tfm.Contains("-windows", StringComparison.OrdinalIgnoreCase) Then Return {"windows"}
    Return AllPlatforms
  End Function

  Private Function BuildAll(root As String, samples As List(Of Sample)) As Integer

    Dim os = If(RuntimeInformation.IsOSPlatform(OSPlatform.Windows), "windows",
             If(RuntimeInformation.IsOSPlatform(OSPlatform.OSX), "macos", "linux"))
    Dim mine = samples.Where(Function(x) x.BuildOn.Contains(os)).ToList()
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
