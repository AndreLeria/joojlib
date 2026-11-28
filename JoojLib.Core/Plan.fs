namespace JoojLib.Core

open System

type VideoRef =
    { Url: string
      Id: string }

type MediaPlan =
    | Source of VideoRef
    | Crop of from: Timestamp * until: Timestamp * input: MediaPlan

module Sources =
    let private idFromUrl (url: string) =
        let uri = Uri url

        let segment =
            uri.AbsolutePath.Split('/')
            |> Array.filter (not << String.IsNullOrWhiteSpace)
            |> Array.last

        if String.IsNullOrWhiteSpace segment then "source" else segment

    let youtube (url: string) : MediaPlan =
        Source
            { Url = url
              Id = idFromUrl url }

module Media =
    let crop (from: Timestamp) (until: Timestamp) (input: MediaPlan) : MediaPlan =
        Crop(from, until, input)

    let cropList (boundaries: Timestamp list) (input: MediaPlan) : MediaPlan list =
        if List.length boundaries < 2 then
            invalidArg (nameof boundaries) "cropList needs at least two boundaries"

        boundaries |> List.pairwise |> List.map (fun (from, until) -> crop from until input)
