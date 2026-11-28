# JoojLib

Very early development — expect APIs and generated PowerShell output to change.

JoojLib is an F# media-processing DSL: it builds an execution plan and emits a PowerShell script that invokes `yt-dlp`/`ffmpeg`. `JoojLib.Sample.Narabia` is a local-only sample excluded from git and the solution.

Build/test: `dotnet build JoojLib.slnx` and `dotnet test JoojLib.slnx`.

Licensed under GPL-3.0; see [LICENSE](LICENSE).
