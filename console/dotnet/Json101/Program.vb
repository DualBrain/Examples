Imports System.Net.Http
Imports System.Text.Json

Module Program

  ' Repositories to look at when none are given on the command line, as owner/name.
  Private ReadOnly DefaultRepositories As String() = {
    "DualBrain/vbPixelGameEngine",
    "DualBrain/Community.VisualBasic",
    "DualBrain/QB.Compatibility",
    "OneLoneCoder/olcPixelGameEngine",
    "QB64-Phoenix-Edition/QB64pe"}

  ' Visual Basic has no async Main, so Main waits for the async work to finish.
  Sub Main(args As String())
    MainAsync(args).GetAwaiter().GetResult()
  End Sub

  Private Async Function MainAsync(args As String()) As Task

    Dim repositories = If(args.Length > 0, args, DefaultRepositories)

    ' One HttpClient is shared for the whole program.
    Using client As New HttpClient()

      ' GitHub's API rejects requests that have no User-Agent.
      client.DefaultRequestHeaders.UserAgent.ParseAdd("Json101-sample")

      For Each repository In repositories
        Await ShowDownloadsAsync(client, repository)
      Next

    End Using

  End Function

  Private Async Function ShowDownloadsAsync(client As HttpClient, repository As String) As Task

    Console.WriteLine("*****************************************************************")
    Console.WriteLine($"* {repository}")
    Console.WriteLine("*****************************************************************")

    Using response = Await client.GetAsync($"https://api.github.com/repos/{repository}/releases")

      If Not response.IsSuccessStatusCode Then
        Console.WriteLine($"Error: {CInt(response.StatusCode)} {response.StatusCode}")
        Console.WriteLine()
        Return
      End If

      ' Parse the JSON text into a document that can be walked.
      Dim json = Await response.Content.ReadAsStringAsync()
      Using document = JsonDocument.Parse(json)

        Dim combined = 0
        Dim releaseCount = 0

        For Each release In document.RootElement.EnumerateArray()

          releaseCount += 1

          Dim tagName = release.GetProperty("tag_name").GetString()
          Dim publishedAt = release.GetProperty("created_at").GetDateTime()

          ' Add up how many times each file attached to the release was downloaded.
          Dim total = 0
          Dim assets As JsonElement = Nothing
          If release.TryGetProperty("assets", assets) Then
            For Each asset In assets.EnumerateArray()
              total += asset.GetProperty("download_count").GetInt32()
            Next
          End If

          Console.WriteLine($"{tagName} ({publishedAt:d}): {total}")
          combined += total

        Next

        If releaseCount = 0 Then
          Console.WriteLine("No releases.")
        ElseIf releaseCount > 1 AndAlso combined > 0 Then
          Console.WriteLine($"(combined: {combined})")
        End If

      End Using

    End Using

    Console.WriteLine()

  End Function

End Module
