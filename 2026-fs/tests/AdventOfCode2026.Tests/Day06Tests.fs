module Day06Tests

open Xunit
open TestHelpers

let private example =
    lines "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3"

// Part 1: ID of the light exactly in the middle of the square grid.

[<Fact>]
let ``day 06 part 1 - example manual`` () =
    assertAnswer "6" (Day06.part1 example)

// Part 2: after orienting the grid using the given light coordinates,
// find the coordinates of the requested light.

[<Fact>]
let ``day 06 part 2 - example orientation`` () =
    let anchors =
        [| 1, 11, 20
           2, 10, 22
           3, 12, 20 |]

    let x, y = Day06.part2 example anchors 7
    assertAnswer "12,22" (sprintf "%d,%d" x y)
