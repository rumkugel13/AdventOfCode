module Day03

let part1 (input: string array) =
    let isSquare x y w =
        if x + w >= Array.length input || y + w >= Array.length input then
            false
        else
            input.[y].[x] = '#'
            && input.[y + w].[x] = '#'
            && input.[y].[x + w] = '#'
            && input.[y + w].[x + w] = '#'

    let countSquares x y =
        Seq.fold (fun count w -> if isSquare x y w then count + 1 else count) 0 [ 1 .. (Array.length input - x) ]

    Seq.fold
        (fun sum (x, y) -> sum + countSquares x y)
        0
        (List.allPairs [ 0 .. Array.length input - 1 ] [ 0 .. Array.length input - 1 ])

let part2 (input: string array) =
    let trees =
        List.fold
            (fun set (px, py) -> if input.[py].[px] = '#' then Set.add (px, py) set else set)
            Set.empty
            (List.allPairs [ 0 .. Array.length input - 1 ] [ 0 .. Array.length input - 1 ])

    let treeList = Set.toList trees in
    let mutable count = 0

    List.iteri
        (fun i (xa, ya) ->
            List.iter
                (fun (xb, yb) ->
                    let dx, dy = xa - xb, ya - yb in
                    let rx, ry = -dy, dx in

                    if Set.contains (xa + rx, ya + ry) trees && Set.contains (xb + rx, yb + ry) trees then
                        count <- count + 1)
                (treeList[i + 1 ..]))
        treeList

    count / 2

let run () =
    let lines = Utils.readLines 3
    printfn "Day 03 Part 1: %O" (part1 lines)
    printfn "Day 03 Part 2: %O" (part2 lines)
