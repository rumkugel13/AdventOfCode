# Advent of Code 2026

Solutions to [Advent of Code 2026](https://adventofcode.com/2026) in F#.

## Usage

```sh
# Run every day that is implemented
dotnet run

# Run a single day
dotnet run -- 1

# Run the tests for all days
dotnet test
```

Place puzzle inputs in `input/day01.txt`, `input/day02.txt`, and so on. The
`input/` directory is git-ignored, only the folder itself is committed.

## Tests

The test project in `tests/AdventOfCode2026.Tests` contains the examples from
the puzzle statements. Add a `DayXXTests.fs` file as each puzzle is unlocked,
and add it to the test project's `<Compile>` items.

Each day lives in `DayXX.fs` and exposes two functions plus a `run` entry point:

```fsharp
module Day01

let part1 (input: string array) =
    failwith "Day 01 Part 1 not implemented yet."

let part2 (input: string array) =
    failwith "Day 01 Part 2 not implemented yet."

let run () =
    let lines = Utils.readLines 1
    printfn "Day 01 Part 1: %O" (part1 lines)
    printfn "Day 01 Part 2: %O" (part2 lines)
```

Replace the `failwith` bodies with your solution. The return type is inferred, so
`part1`/`part2` can return `int`, `int64`, `string`, or anything else that
`printf "%O"` can format. `Utils` also provides `readText`, `splitLines`, and
`parseInts` helpers.

## Progress

| Day | Part 1 | Part 2 |
| --- | ------ | ------ |
| 1   | ✅     | ✅     |
| 2   | ✅     | ✅     |
| 3   | ?      | ?      |
| 4   | ?      | ?      |
| 5   | ?      | ?      |
| 6   | ?      | ?      |
| 7   | ?      | ?      |
| 8   | ?      | ?      |
| 9   | ?      | ?      |
| 10  | ?      | ?      |
| 11  | ?      | ?      |
| 12  | ?      | ?      |

## AI disclaimer

The project scaffold, build setup, and test harness were created with AI
assistance. The puzzle solutions themselves are implemented by hand.
