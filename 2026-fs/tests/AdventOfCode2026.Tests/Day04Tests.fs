module Day04Tests

open Xunit
open TestHelpers

// Part 1: shortest instruction sequence that reproduces each barcode.

[<Theory>]
[<InlineData("rgbrgbrgbr", 3)>]
[<InlineData("?rv", 2)>]
[<InlineData("o??v???y", 5)>]
[<InlineData("??bg?v??", 4)>]
[<InlineData("??b?????", 1)>]
[<InlineData("???", 1)>]
let ``day 04 part 1 - individual examples`` (barcode: string) (expected: int) =
    assertAnswer (string expected) (Day04.part1 [| barcode |])

[<Fact>]
let ``day 04 part 1 - example list`` () =
    let barcodes =
        [| "rgbrgbrgbr"
           "?rv"
           "o??v???y"
           "??bg?v??"
           "??b?????"
           "???" |]

    assertAnswer "16" (Day04.part1 barcodes)

[<Theory>]
[<InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16)>]
let ``day 04 part 2 - individual examples`` (barcode: string) (expected: int) =
    assertAnswer (string expected) (Day04.part2 [| barcode |])
