module Day01

let part1 (input: string array) =
    input
    |> Array.countBy int64
    |> Array.sortByDescending snd
    |> Array.take 3
    |> Array.map fst
    |> Array.reduce (*)

let part2 (input: string array) =
    input
    |> Array.countBy int64
    |> Array.sortBy snd
    |> Array.take 3
    |> Array.map fst
    |> Array.reduce (*)

let run () =
    let lines = Utils.readLines 1
    printfn "Day 01 Part 1: %O" (part1 lines)
    printfn "Day 01 Part 2: %O" (part2 lines)