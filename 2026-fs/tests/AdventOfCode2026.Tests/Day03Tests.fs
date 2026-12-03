module Day03Tests

open Xunit
open TestHelpers

// Maps are written as one string with \n between rows.
// Part 1: count grid-aligned squares whose four corners are trees.

[<Theory>]
[<InlineData("#...#\n.....\n.....\n.....\n#...#", 1)>]
[<InlineData(".#..#\n.....\n.....\n.#..#\n.....", 1)>]
[<InlineData(".....\n.....\n.##..\n.##..\n.....", 1)>]
[<InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)>]
[<InlineData("#..#\n.##.\n.##.\n#..#", 2)>]
[<InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", 2)>]
[<InlineData("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)>]
[<InlineData(".##..\n.##.#\n.....\n#.##.\n..##.", 2)>]
[<InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)>]
[<InlineData("#####\n#####\n#####\n#####\n#####", 30)>]
let ``day 03 part 1 - examples`` (map: string) (expected: int) =
    assertAnswer (string expected) (Day03.part1 (lines map))

// Part 2: count grid-aligned and rotated squares whose four corners are trees.

[<Theory>]
[<InlineData("#...#\n.....\n.....\n.....\n#...#", 1)>]
[<InlineData(".#...\n....#\n.....\n#....\n...#.", 1)>]
[<InlineData("..#..\n.....\n#...#\n.....\n..#..", 1)>]
[<InlineData("....#..\n.......\n#......\n.......\n......#\n.......\n..#....", 1)>]
[<InlineData("#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", 6)>]
[<InlineData("..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", 6)>]
[<InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 5)>]
[<InlineData("#######\n#######\n#######\n#######\n#######\n#######\n#######", 196)>]
let ``day 03 part 2 - examples`` (map: string) (expected: int) =
    assertAnswer (string expected) (Day03.part2 (lines map))
