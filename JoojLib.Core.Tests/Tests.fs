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
let ``crop builds a nested media plan`` () =
    let source = Sources.youtube "https://youtu.be/I-ckfFWC9l0"
    let verse1 = source |> Media.crop [ Sec 45; Ms 703 ] [ Sec 58; Ms 50 ]
    let split1 = verse1 |> Media.crop [] [ Sec 1; Ms 342 ]

    match split1 with
    | Crop(from, until, input) ->
        Assert.Equal<Timestamp>([], from)
        Assert.Equal<Timestamp>([ Sec 1; Ms 342 ], until)
        Assert.Equal(verse1, input)
    | Source _ -> failwith "Expected a crop"

[<Fact>]
let ``crop list builds consecutive windows`` () =
    let source = Sources.youtube "https://youtu.be/I-ckfFWC9l0"
    let boundaries = [ []; [ Sec 1; Ms 342 ]; [ Sec 4; Ms 24 ]; [ Sec 4; Ms 858 ] ]
    let expected: (Timestamp * Timestamp) list =
        [ [], [ Sec 1; Ms 342 ]
          [ Sec 1; Ms 342 ], [ Sec 4; Ms 24 ]
          [ Sec 4; Ms 24 ], [ Sec 4; Ms 858 ] ]

    let crops = source |> Media.cropList boundaries
    Assert.Equal(expected.Length, crops.Length)

    List.iter2
        (fun (expectedFrom, expectedUntil) crop ->
            match crop with
            | Crop(from, until, input) ->
                Assert.Equal<Timestamp>(expectedFrom, from)
                Assert.Equal<Timestamp>(expectedUntil, until)
                Assert.Equal(source, input)
            | Source _ -> failwith "Expected a crop")
        expected
        crops

[<Fact>]
let ``crop list rejects fewer than two boundaries`` () =
    let source = Sources.youtube "https://youtu.be/I-ckfFWC9l0"

    Assert.Throws<ArgumentException>(fun () -> source |> Media.cropList [] |> ignore)
    |> ignore

[<Fact>]
let ``rendered script materializes nested crops and concatenates the sequence`` () =
    let source = Sources.youtube "https://youtu.be/I-ckfFWC9l0"
    let verse1 = source |> Media.crop [ Sec 45; Ms 703 ] [ Sec 58; Ms 50 ]
    let split1 = verse1 |> Media.crop [] [ Sec 1; Ms 342 ]
    let word1 = verse1 |> Media.crop [ Sec 1; Ms 342 ] [ Sec 4; Ms 24 ]
    let split2 = verse1 |> Media.crop [ Sec 4; Ms 24 ] [ Sec 4; Ms 858 ]
    let script = OutputScript.renderVideo "make-narabia.ps1" [ split1; word1; split2; word1 ]

    Assert.Equal(1, countOccurrences "yt-dlp --download-archive" script)
    Assert.Equal(1, countOccurrences "ffmpeg -y -ss 00:00:45.703 -to 00:00:58.050 -i $src1Path -c copy $clip1" script)
    Assert.Equal(1, countOccurrences "ffmpeg -y -ss 00:00:00 -to 00:00:01.342 -i $clip1 -c copy $clip2" script)
    Assert.Equal(1, countOccurrences "ffmpeg -y -ss 00:00:01.342 -to 00:00:04.024 -i $clip1 -c copy $clip3" script)
    Assert.Equal(1, countOccurrences "ffmpeg -y -ss 00:00:04.024 -to 00:00:04.858 -i $clip1 -c copy $clip4" script)
    Assert.Equal(2, countOccurrences "\"file '$($clip3.Replace('\\','/'))'\"" script)
    Assert.Equal(1, countOccurrences "ffmpeg -y -f concat -safe 0 -i $concatList -c:v libx264 -c:a aac (Join-Path $PSScriptRoot 'make-narabia.mp4')" script)

[<Fact>]
let ``produce video reports file creation failure`` () =
    let path =
        Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "missing", "make-narabia.ps1")

    match OutputScript.produceVideo path [] with
    | Error(CannotCreateScriptFile _) -> ()
    | result -> failwithf "Expected a file creation failure, got %A" result
