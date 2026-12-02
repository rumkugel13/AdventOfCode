module Day02Tests

open Xunit
open TestHelpers

[<Theory>]
[<InlineData("obbvb", "16")>]
[<InlineData("roygbv", "11")>]
[<InlineData("vbgyor", "30")>]
[<InlineData("vvvvvv", "35")>]
let ``day 02 part 1 - examples`` (program: string) (expected: string) =
    assertAnswer expected (Day02.part1 program)

[<Theory>]
[<InlineData("rybryb", "32")>]
[<InlineData("vrvbvg", "33")>]
[<InlineData("groovyyoyo", "55")>]
[<InlineData("roygbvroygbvroygbv", "103")>]
let ``day 02 part 2 - examples`` (program: string) (expected: string) =
    assertAnswer expected (Day02.part2 program)
