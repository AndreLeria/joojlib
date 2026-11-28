# JoojLib

F# library for a media-processing DSL. `JoojLib.Core` builds an execution plan and exports a PowerShell script; F# does not do media processing itself. The script handles file management and invokes `yt-dlp`/`ffmpeg`. A PowerShell companion runtime for shared operations is expected but does not exist yet.

## Build / layout

- `JoojLib.slnx` (XML solution file, not `.sln`) contains only `JoojLib.Core` and `JoojLib.Core.Tests`; use it explicitly: `dotnet build JoojLib.slnx` / `dotnet test JoojLib.slnx`.
- All projects target `net11.0`; .NET SDK 11.0.100 is installed (10.0.204 is also present).
- F# source files are listed explicitly via `<Compile Include="..." />` in each `.fsproj`. New files must be added there in dependency order, or they will not be compiled.
- `JoojLib.Sample.Narabia` is intentionally local-only: ignored by `.git/info/exclude` (`JoojLib.Sample*`) and absent from the solution. Run it directly with `dotnet run --project JoojLib.Sample.Narabia`. The exclude file is local to this clone, so fresh clones will not inherit it.
- The user edits `JoojLib.Sample.Narabia/Program.fs` directly and frequently; never overwrite it unless the task requires it.
- Always warn the user when identifying anti-patterns and bad practices when you can suggest better solutions.

## Code style

- Functions over classes; plain data over service abstractions. No DI; no interfaces unless multiple implementations exist; no factories unless construction is genuinely complex.
- No generic frameworks or reusable infrastructure without an immediate use case. Keep features self-contained, prefer the F#/.NET standard library, and keep generated output lean.
- Keep plan/script generation pure and deterministic; side effects belong in the emitted PowerShell.

## Tests

- Test meaningful behavior, especially pure plan/command generation. Use only a few integration tests for actual process invocation.
- Skip trivial accessors and one-line wrappers; do not add mocking infrastructure for this CLI-oriented app.
