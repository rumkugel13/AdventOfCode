module Day01Tests

open Xunit
open TestHelpers

let private example =
    lines
        """
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
"""

[<Fact>]
let ``day 01 part 1 - example`` () =
    assertAnswer "186276" (Day01.part1 example)

[<Fact>]
let ``day 01 part 2 - example`` () =
    assertAnswer "193050" (Day01.part2 example)
