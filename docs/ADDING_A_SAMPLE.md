# Adding a sample

A sample is one folder, `category/Name`, that builds and runs on its own.

```
console/
  HelloWorld/
    HelloWorld.vbproj
    Program.vb
    README.md
```

## Rules

1. **Self-contained.** It builds with `dotnet run` and nothing else. Libraries come from NuGet with a version
   (`PackageReference`), never a `ProjectReference` or a path outside the folder, and no native DLLs are committed:
   use the library's runtime NuGet package instead.
2. **One project per folder.** The folder that holds the `.vbproj` is the sample.
3. **Target .NET 10.** `Directory.Build.props` sets `net10.0`. A Windows-only sample sets
   `<TargetFramework>net10.0-windows</TargetFramework>` in its own `.vbproj`.
4. **Option Strict On** is the default here. Say so in a comment if a sample must turn it off, and why.
5. **A category is the top-level folder** (`console`, `winforms`, `games`, `qb-compatibility`, `audio`, `compilers`, `tools`).
   Add a new one only when several samples need it, and add it to the README table.
6. **A README.md** in the shape below.

## The README

```markdown
# Hello, World

The smallest complete Visual Basic program: print a line, ask for a name and greet the person.

**Level:** Beginner

## Run it
...
```

- The first line is the title, which becomes the sample's name in the picker.
- The first paragraph after it is the description: one or two sentences.
- A `**Level:**` line holds `Beginner`, `Intermediate` or `Advanced`.
- Everything else is yours: what it demonstrates, controls, screenshots, links.

Nothing else is written down. **Platforms** come from the target framework (`-windows` means Windows only) and the
**libraries it needs** come from the `PackageReference` list in the `.vbproj`.

## Check it

```
dotnet run --project ci-tools/Indexer -- index    # regenerate index.json
dotnet run --project ci-tools/Indexer -- build    # validate every sample and build what supports this OS
```

Commit the regenerated `index.json` with the sample. CI runs the same build on Linux and Windows and fails if
`index.json` is out of date, a README is missing a part, or a sample targets older than .NET 10.
