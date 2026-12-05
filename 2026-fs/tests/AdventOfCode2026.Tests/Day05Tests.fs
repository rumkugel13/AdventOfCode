module Day05Tests

open Xunit
open TestHelpers

// Part 1: sum of every number reachable in at most three button presses
// starting from a screen showing 0.

[<Fact>]
let ``day 05 part 1 - example buttons`` () =
    let buttons = lines "[9] [*9] [/2] [1->9] [oct] [bksp]"
    assertAnswer "4268" (Day05.part1 buttons)

// Part 2: sum of every number reachable with at most 4 digits
// starting from a screen showing 0.

[<Fact>]
let ``day 05 part 2 - example buttons`` () =
    let buttons = lines "[9] [*9] [/2] [1->9] [oct] [bksp]"
    assertAnswer "35332647" (Day05.part2 buttons)