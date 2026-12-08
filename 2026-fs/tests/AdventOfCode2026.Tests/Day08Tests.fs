module Day08Tests

open Xunit
open TestHelpers

let private example =
    lines "Seed: abcde\nPassword start: 60\nPassword length: 8"

// Part 1: generate the password from the seed.

[<Fact>]
let ``day 08 part 1 - example password`` () =
    assertAnswer "dceacbed" (Day08.part1 example)

// Part 2: add its example test here once the statement is available.

[<Fact>]
let ``day 08 part 2 - example password`` () =
    assertAnswer "edebcaac" (Day08.part2 example)