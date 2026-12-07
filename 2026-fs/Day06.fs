module Day06

let private parseLine (line: string) =
    let parts = line.Split "-"
    let head = int parts.[0]
    let tail = parts.[1].Split "," |> Array.toList |> List.map (fun a -> int a)
    head, tail

let private buildMap (lines: string array) =
    Array.fold
        (fun map line ->
            let head, tail = parseLine line in

            let baseMap =
                if Map.containsKey head map then
                    Map.add head (tail @ Map.find head map) map
                else
                    Map.add head tail map in

            List.fold
                (fun map v ->
                    if Map.containsKey v map then
                        Map.add v (head :: Map.find v map) map
                    else
                        Map.add v [ head ] map)
                baseMap
                tail)
        Map.empty
        lines

let rec private findCenter points =
    if Map.count points = 1 then
        fst (Map.toList points).Head
    else
        let filtered = Map.filter (fun _ value -> List.length value = 4) points in
        let keys = Map.keys filtered |> Seq.toList |> Set.ofList

        let reduced =
            Map.map (fun k v -> List.filter (fun v -> Set.contains v keys) v) filtered in

        findCenter reduced

let part1 (input: string array) =
    let baseMap = buildMap input in findCenter baseMap

let distances id map =
    let mutable distances = Map.add id 0 Map.empty
    let mutable nextList = [ (id, 0) ]

    while List.length nextList > 0 do
        let next = nextList.Head
        nextList <- nextList.Tail

        let nextId = fst next
        let nbors: int list = Map.find nextId map
        let dist = snd next

        for n in nbors do
            if not (Map.containsKey n distances) then
                distances <- Map.add n (dist + 1) distances
                nextList <- nextList @ [ (n, dist + 1) ]

    distances

let private distFromCorner corner cornerDistances point =
    Map.find point (snd (List.find (fun (n, _) -> n = corner) cornerDistances))

let private coord a b cornerDistances point w =
    let atopoint = distFromCorner a cornerDistances point
    let btopoint = distFromCorner b cornerDistances point
    let row = (atopoint + btopoint - w) / 2
    atopoint - row, row

let part2 (input: string array) (anchors: (int * int * int) array) (lightId: int) =
    let baseMap = buildMap input in

    let corners =
        Map.filter (fun _ v -> List.length v = 2) baseMap
        |> Map.toList
        |> List.map (fun (a, _) -> a)

    let cornerDistances = List.map (fun k -> k, distances k baseMap) corners

    let cornerPairs =
        List.allPairs corners corners |> List.filter (fun (a, b) -> a <> b)

    let minCorners =
        List.minBy (fun (a, b) -> distFromCorner a cornerDistances b) cornerPairs

    let width = distFromCorner (fst minCorners) cornerDistances (snd minCorners)

    let nborCorners =
        List.filter (fun (a, b) -> distFromCorner a cornerDistances b = width) cornerPairs

    let mutable result = (0, 0)

    for pair in nborCorners do
        let aId, aX, aY = anchors.[0]
        let bId, bX, bY = anchors.[1]
        let cId, cX, cY = anchors.[2]

        let matchGrid a b =
            let aInGrid = coord a b cornerDistances aId width
            let bInGrid = coord a b cornerDistances bId width
            let cInGrid = coord a b cornerDistances cId width
            let deltaA = fst aInGrid - aX, snd aInGrid - aY
            let deltaB = fst bInGrid - bX, snd bInGrid - bY
            let deltaC = fst cInGrid - cX, snd cInGrid - cY

            if deltaA = deltaB && deltaB = deltaC then
                let res = coord a b cornerDistances lightId width
                result <- fst res - fst deltaA, snd res - snd deltaA

        matchGrid (fst pair) (snd pair)
        matchGrid (snd pair) (fst pair)

    result

let run () =
    let lines = Utils.readLines 6
    printfn "Day 06 Part 1: %O" (part1 lines)

    let x, y = part2 lines [| 1, 47, 30; 2, 29, 59; 3, 56, 35 |] 2026

    printfn "Day 06 Part 2: %d,%d" x y
