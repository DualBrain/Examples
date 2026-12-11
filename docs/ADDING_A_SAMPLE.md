# Adding a sample

A sample is one folder, `technology/Name` or `technology/category/Name`, that builds and runs on its own.

```
console/
  learning/
    HelloWorld/
      HelloWorld.vbproj
      Program.vb
      README.md
```

## Rules

1. **Self-contained.** It builds with `dotnet run` and nothing else. Libraries come from NuGet with a version
   (`PackageReference`), never a `ProjectReference` or a path outside the folder, and no native DLLs are committed:
   use the library's runtime NuGet package instead.
2. **One project per folder.** The folder that holds the `.vbproj` is the sample. (Samples made of several projects will
   be supported when the first one arrives.)
3. **Everything is in the `.vbproj`.** A sample is copied out of the repository on its own, so nothing is inherited from a
   parent folder. The project sets `<TargetFramework>net10.0</TargetFramework>` (`net10.0-windows` for a Windows-only
   sample), `<LangVersion>latest</LangVersion>` so the newest language features are available, `<OptionExplicit>`,
   `<OptionStrict>` and `<OptionInfer>` all `On`, `<OptionCompare>Binary</OptionCompare>`,
   `<UseWindowsForms>false</UseWindowsForms>` (`true` only for a Windows Forms sample),
   `<TreatWarningsAsErrors>false</TreatWarningsAsErrors>` and `<RemoveIntegerChecks>false</RemoveIntegerChecks>`. Overflow
   is checked; a port of C# code that relies on wraparound may set the last one `true`, with a comment saying why.
   The Native AOT settings (`PublishAot`, `InvariantGlobalization`, `OptimizationPreference`, `StackTraceSupport`) are
   written out with their default values so they are easy to find and change; they do not change how the sample builds
   or runs until one is changed. The checker requires all of them.
4. **Option Strict On** unless a sample must turn it off. Then set `<OptionStrict>Off</OptionStrict>` and say why in a
   comment next to it.
5. **The top-level folder is the technology** (`console`, `winforms`, `quickvb`, `vbpge`, `audio`, `roslyn`): what a person
   chose to build with. A second folder is an optional category (`games`, `tools`, `learning`). Add a technology only
   when several samples need it, and add it to the README table.
6. **A README.md** in the shape below.

## The README

```markdown
# Hello, World

The smallest complete Visual Basic program: print a line, ask for a name and greet the person.

**Level:** 101

## Run it
...
```

- The first line is the title, which becomes the sample's name in the picker.
- The first paragraph after it is the description: one or two sentences.
- A `**Level:**` line holds a course-style number: **101** beginner, **201** intermediate, **301** advanced, or **401**
  for the ones that make you wonder why they are even in this list.
  This repository is for 101, 201 and 301. A 401 is a project that has outgrown a sample: it gets its own repository,
  and 401 stays in the scale for that reason.
- Everything else is yours: what it demonstrates, controls, screenshots, links.

Nothing else is written down. **Platforms** come from the target framework (`-windows` means Windows only, `-android` means Android, a
WebAssembly SDK means a browser; a `Web` or `Android` folder inside the sample, with a project of its own, adds that platform; a project that is only a library takes the platforms of those folders) and the
**libraries it needs** come from the `PackageReference` list in the `.vbproj`.

When the project cannot say where the sample runs (a Windows-only renderer in an ordinary `net10.0` project, say), add a
`**Runs on:** Windows` line next to `**Level:**`: platforms are Windows, Linux, macOS, WebAssembly and Android, separated by commas.

## Check it

```
dotnet run --project ci-tools/Indexer -- build --allow-stale    # validate every sample and build what supports this OS
```

Do not touch `index.json` or `INDEX.md`. They list what has been released, so a new sample is not in them until the next
release, which regenerates them (the *release* workflow in the Actions tab; locally, `-- index` does the same). CI runs
the build on Linux and Windows and fails if a README is missing a part or a sample targets older than .NET 10.
