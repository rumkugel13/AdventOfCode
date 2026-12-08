module Day07Tests

open Xunit
open TestHelpers

let private example =
    lines
        "A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B"

// Part 1: coordinates of the SHOVEL after resolving the instructions.

[<Fact>]
let ``day 07 part 1 - example shovel`` () =
    let x, y = Day07.part1 example
    assertAnswer "10185,13797" (sprintf "%d,%d" x y)
