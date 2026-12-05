module Day05

let private buttons (input: string) =
    input.Split(" ") |> Seq.map (fun a -> a[1 .. a.Length - 2])

let private press (input: int) button =
    match button with
    | "bksp" -> if input < 10 then 0 else input / 10
    | "oct" -> int (sprintf "%o" (int input))
    | any ->
        if any.StartsWith "*" then
            input * int any[1..]
        else if any.StartsWith "/" then
            input / int any[1..]
        else if any.Contains "->" then
            let s = any.Split "->"
            int ((string input).Replace(s.[0], s.[1]))
        else if input = 0 then
            int any
        else
            input * 10 + int any

let part1 (input: string array) =
    let buttonList = buttons input.[0]
    let mutable map = System.Collections.Generic.HashSet<_>()

    let rec presses display count =
        if count < 3 then
            for button in buttonList do
                let n = press display button
                let _ = map.Add n
                presses n (count + 1)

    presses 0 0
    let mutable sum = 0

    for i in map do
        sum <- sum + i

    sum

let part2 (input: string array) =
    let buttonList = buttons input.[0]
    let mutable map = System.Collections.Generic.HashSet<_>()

    let mutable sum = 0

    let rec presses display count =
        for button in buttonList do
            let n = press display button

            if n < 10000 && map.Add n then
                sum <- sum + n
                presses n (count + 1)

    presses 0 0
    sum

let run () =
    let lines = Utils.readLines 5
    printfn "Day 05 Part 1: %O" (part1 lines)
    printfn "Day 05 Part 2: %O" (part2 lines)
