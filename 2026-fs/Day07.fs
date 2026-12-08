module Day07

type Instr =
    | At of int * int
    | Delta of int * int * string
    | Between of string * string

let private parse (input: string array) =
    Array.fold
        (fun map (line: string) ->
            if line.Contains "at" then
                let parts = line.Split " is at "
                let coords = parts.[1].Split ","
                Map.add parts.[0] (At(int coords.[0], int coords.[1])) map
            else if line.Contains "between" then
                let parts = line.Split " is between "
                let parts2 = parts.[1].Split " and "
                Map.add parts.[0] (Between(parts2.[0], parts2.[1])) map
            else
                let parts = line.Split " is "
                let parts2 = parts.[1].Split " from "
                let parts3 = parts2.[0].Split ","
                Map.add parts.[0] (Delta(int parts3.[0], int parts3.[1], parts2.[1])) map)
        Map.empty
        input


let rec private findCoords part map =
    match part with
    | At(x, y) -> (x, y)
    | Delta(dx, dy, target) ->
        let targetCoords = findCoords (Map.find target map) map
        fst targetCoords + dx, snd targetCoords + dy
    | Between(a, b) ->
        let aCoords = findCoords (Map.find a map) map
        let bCoords = findCoords (Map.find b map) map
        (fst aCoords + fst bCoords) / 2, (snd aCoords + snd bCoords) / 2

let part1 (input: string array) =
    let parsed = parse input
    let shovel = Map.find "SHOVEL" parsed

    findCoords shovel parsed

let private parse2 (input: string array) =
    Array.fold
        (fun list (line: string) ->
            if line.Contains "at" then
                let parts = line.Split " is at "
                let coords = parts.[1].Split ","
                (parts.[0], At(int coords.[0], int coords.[1])) :: list
            else if line.Contains "between" then
                let parts = line.Split " is between "
                let parts2 = parts.[1].Split " and "
                (parts.[0], Between(parts2.[0], parts2.[1])) :: list
            else
                let parts = line.Split " is "
                let parts2 = parts.[1].Split " from "
                let parts3 = parts2.[0].Split ","
                (parts.[0], Delta(int parts3.[0], int parts3.[1], parts2.[1])) :: list)
        List.empty
        input

let part2 (input: string array) =
    failwith "Not finishing"
    let mutable queue = parse2 input
    let mutable result = (0, 0)
    let mutable known = Map.empty

    while List.length queue > 0 && result = (0, 0) do
        let next, instr = queue.Head
        queue <- queue.Tail
        printfn "%O" (List.length queue)

        match instr with
        | At(x, y) -> known <- Map.add next (x, y) known
        | Delta(dx, dy, target) ->
            if Map.containsKey target known then
                let tx, ty = Map.find target known
                let nx, ny = tx + dx, ty + dy
                known <- Map.add next (nx, ny) known
            else if Map.containsKey next known then
                let nx, ny = Map.find next known
                let tx, ty = nx - dx, ny - dy
                known <- Map.add target (tx, ty) known
            else
                queue <- queue @ [ (next, instr) ]
        | Between(a, b) ->
            if Map.containsKey a known && Map.containsKey b known then
                let ax, ay = Map.find a known
                let bx, by = Map.find b known
                let nx, ny = (ax + bx) / 2, (ay + by) / 2
                known <- Map.add next (nx, ny) known
            else if Map.containsKey next known && Map.containsKey a known then
                let ax, ay = Map.find a known
                let nx, ny = Map.find next known
                let bx, by = nx * 2 - ax, ny * 2 - ay
                known <- Map.add b (bx, by) known
            else if Map.containsKey next known && Map.containsKey b known then
                let bx, by = Map.find b known
                let nx, ny = Map.find next known
                let ax, ay = nx * 2 - bx, ny * 2 - by
                known <- Map.add a (ax, ay) known
            else
                queue <- queue @ [ (next, instr) ]

    result

let run () =
    let lines = Utils.readLines 7
    let x, y = part1 lines
    printfn "Day 07 Part 1: %d,%d" x y

    let x, y = part2 lines
    printfn "Day 07 Part 2: %d,%d" x y
