module Day02

let private waypoints = Seq.toList "roygbv"

let waypointIdx ch =
    List.findIndex (fun c -> c = ch) waypoints

let private steps currId next =
    let nextId = waypointIdx next in

    if currId < nextId then
        nextId - currId
    else
        nextId + List.length waypoints - currId

let part1 (input: string) =
    Seq.toList input
    |> List.fold
        (fun (curr, total) next -> let dist = steps curr next in (curr + dist) % List.length waypoints, total + dist)
        (0, 0)
    |> snd

let part2 (input: string) =
    let counted = input |> Seq.countBy id |> Map.ofSeq in

    List.fold
        (fun (total, prevPosIdx) ch ->
            match Map.tryFind ch counted with
            | None -> total, prevPosIdx
            | Some amount -> total + steps prevPosIdx ch + List.length waypoints * (amount - 1), waypointIdx ch)
        (0, 0)
        (waypoints.Head :: List.rev waypoints.Tail)
    |> fst

let run () =
    let line = Utils.readText 2
    printfn "Day 02 Part 1: %O" (part1 line)
    printfn "Day 02 Part 2: %O" (part2 line)
