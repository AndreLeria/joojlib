namespace JoojLib.Core

open System

type TimeUnit =
    | Ms of int
    | Sec of int
    | Min of int

type Timestamp = TimeUnit list

module Timestamp =
    let toTimeSpan (value: Timestamp) : TimeSpan =
        value
        |> List.sumBy (function
            | Ms n -> int64 n
            | Sec n -> int64 n * 1000L
            | Min n -> int64 n * 60000L)
        |> float
        |> TimeSpan.FromMilliseconds

    let format (value: Timestamp) : string =
        let ts = toTimeSpan value

        if ts.Milliseconds = 0 then
            ts.ToString(@"hh\:mm\:ss")
        else
            ts.ToString(@"hh\:mm\:ss\.fff")
