module Tests

open System
open System.IO
open Xunit
open JoojLib.Core

let private countOccurrences (needle: string) (haystack: string) =
    haystack.Split(needle).Length - 1

[<Fact>]
let ``timestamp converts units to a time span`` () =
    Assert.Equal(TimeSpan.FromSeconds 79.0, Timestamp.toTimeSpan [ Min 1; Sec 19 ])
    Assert.Equal(TimeSpan.FromMilliseconds 2500.0, Timestamp.toTimeSpan [ Ms 500; Sec 2 ])

[<Fact>]
let ``timestamp formats ffmpeg time`` () =
    Assert.Equal("00:01:19", Timestamp.format [ Min 1; Sec 19 ])
    Assert.Equal("00:00:45.500", Timestamp.format [ Sec 45; Ms 500 ])

[<Fact>]
let ``crop keeps source and sets window`` () =
    let source = Sources.youtube "https://youtu.be/I-ckfFWC9l0"
    let cropped = source |> Media.crop [ Sec 45 ] [ Min 1; Sec 19 ]

    Assert.Equal(source.Source, cropped.Source)
    Assert.Equal(Some [ Sec 45 ], cropped.Start)
    Assert.Equal(Some [ Min 1; Sec 19 ], cropped.End)

[<Fact>]
let ``rendered script downloads each source once and trims each clip`` () =
    let source = Sources.youtube "https://youtu.be/I-ckfFWC9l0"
    let clip1 = source |> Media.crop [ Sec 45 ] [ Min 1; Sec 19 ]
    let clip2 = source |> Media.crop [ Min 2 ] [ Min 3 ]
    let script = OutputScript.renderVideo "make-narabia.ps1" [ clip1; clip2 ]

    Assert.Equal(1, countOccurrences "yt-dlp -o" script)
    Assert.Contains("'https://youtu.be/I-ckfFWC9l0'", script)
    Assert.Contains("-ss 00:00:45 -to 00:01:19", script)
    Assert.Contains("-ss 00:02:00 -to 00:03:00", script)
    Assert.Contains("make-narabia-01.mp4", script)
    Assert.Contains("make-narabia-02.mp4", script)

[<Fact>]
let ``produce video reports file creation failure`` () =
    let path =
        Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "missing", "make-narabia.ps1")

    match OutputScript.produceVideo path [] with
    | Error(CannotCreateScriptFile _) -> ()
    | result -> failwithf "Expected a file creation failure, got %A" result
