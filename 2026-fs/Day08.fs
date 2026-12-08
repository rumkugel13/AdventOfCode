module Day08

let part1 (input: string array) =
    let seed = (input.[0].Split ": ").[1]
    let start = int (input.[1].Split ": ").[1]
    let length = int (input.[2].Split ": ").[1]

    let mutable result = Seq.toList seed

    for i in 0 .. (start + length) do
        if List.length result < start + length then
            let startindex = i
            let amount = i + 1

            let slice = result[startindex .. startindex + amount - 1] |> List.rev
            result <- result @ slice

    result[start - 1 .. start + length - 2]
    |> List.ofSeq
    |> List.toArray
    |> System.String

let part2 (input: string array) =
    failwith "Day 08 Part 2 not implemented yet."

let run () =
    let lines = Utils.readLines 8
    printfn "Day 08 Part 1: %O" (part1 lines)
    printfn "Day 08 Part 2: %O" (part2 lines)
