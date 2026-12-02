module Program

let private days: (int * (unit -> unit)) list =
    [ 1, Day01.run
      2, Day02.run
      3, Day03.run
      4, Day04.run
      5, Day05.run
      6, Day06.run
      7, Day07.run
      8, Day08.run
      9, Day09.run
      10, Day10.run
      11, Day11.run
      12, Day12.run ]

let private runDay (day, run: unit -> unit) =
    try
        run ()
    with ex ->
        printfn "Day %02d skipped: %s" day ex.Message

[<EntryPoint>]
let main argv =
    match argv with
    | [||] ->
        for day in days do
            runDay day

        0
    | [| value |] ->
        match System.Int32.TryParse value with
        | true, day ->
            match days |> List.tryFind (fun (d, _) -> d = day) with
            | Some entry -> runDay entry
            | None -> printfn "Day %d does not exist (use 1-12)." day
        | false, _ ->
            printfn "Usage: dotnet run -- [day]"

        0
    | _ ->
        printfn "Usage: dotnet run -- [day]"
        1
