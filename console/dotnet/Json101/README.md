# Json101

Reads JSON from a web service and works with it: how many times each release of a GitHub project has been downloaded.

**Level:** 101

It asks GitHub's public API for the releases of one or more repositories, walks the JSON that comes back, and adds up
the download counts of the files attached to each release.

## Run it

```
dotnet run
```

With no arguments it looks at a few repositories. Give your own as `owner/name`:

```
dotnet run -- OneLoneCoder/olcPixelGameEngine QB64-Phoenix-Edition/QB64pe
```

GitHub allows 60 requests an hour without signing in, so a long list can be refused with a 403 error.

## What it shows

- `HttpClient` with `async` and `Await`, and why `Main` waits for the async work (Visual Basic has no async `Main`)
- Parsing JSON with `System.Text.Json`'s `JsonDocument`, and reading values with `GetProperty` and `TryGetProperty`
- Handling a request that fails (404 for a repository that does not exist)
