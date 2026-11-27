namespace JoojLib.Core

open System

type VideoRef =
    { Url: string
      Id: string }

type ClipPlan =
    { Source: VideoRef
      Start: Timestamp option
      End: Timestamp option }

module Sources =
    let private idFromUrl (url: string) =
        let uri = Uri url

        let segment =
            uri.AbsolutePath.Split('/')
            |> Array.filter (not << String.IsNullOrWhiteSpace)
            |> Array.last

        if String.IsNullOrWhiteSpace segment then "source" else segment

    let youtube (url: string) : ClipPlan =
        { Source = { Url = url; Id = idFromUrl url }
          Start = None
          End = None }

module Media =
    let crop (from: Timestamp) (until: Timestamp) (clip: ClipPlan) : ClipPlan =
        { clip with Start = Some from; End = Some until }
