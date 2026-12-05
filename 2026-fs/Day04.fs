module Day04

let private valid (barcode: string) (printer: char list) =
    let mutable result = true

    for i in 0 .. barcode.Length - 1 do
        if barcode.[i] <> '?' && barcode.[i] <> printer.[i % List.length printer] then
            result <- false

    result

let private colors = "roygbv"

let private findSmallest (barcode: string) =
    let queue = System.Collections.Generic.Queue<_>()

    if barcode.[0] = '?' then
        for ch in colors do
            queue.Enqueue [ ch ]
    else
        queue.Enqueue [ barcode.[0] ]

    let mutable found = 0

    while queue.Count > 0 && found = 0 do
        let check = queue.Dequeue()
        let checkLen = List.length check

        if valid barcode check then
            found <- checkLen
        else if barcode.[checkLen] <> '?' then
            queue.Enqueue(check @ [ barcode.[checkLen] ])
        else
            for ch in colors do
                queue.Enqueue(check @ [ ch ])


    found

let part1 (input: string array) =
    Array.fold (fun total barcode -> total + findSmallest barcode) 0 input

let private find (barcode: string) =
    [ 1 .. barcode.Length ]
    |> List.find (fun substringlength ->
        [ 0 .. barcode.Length - 1 ]
        |> List.forall (fun i ->
            barcode.[i] = '?'
            || barcode.[i % substringlength] = '?'
            || barcode.[i] = barcode.[i % substringlength]))

let part2 (input: string array) =
    let fullInput = String.concat "" input
    find fullInput

let run () =
    let lines = Utils.readLines 4
    printfn "Day 04 Part 1: %O" (part1 lines)
    printfn "Day 04 Part 2: %O" (part2 lines)
