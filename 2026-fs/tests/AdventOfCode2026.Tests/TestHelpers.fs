module TestHelpers

open Xunit

/// Split an example input from the puzzle statement into lines.
let lines (text: string) : string array = Utils.splitLines (text.Trim())

/// Compare a solution's answer with the answer given in the puzzle statement.
/// Answers are compared as strings so a solution can return any numeric type.
let assertAnswer (expected: string) (actual: 'a) = Assert.Equal(expected, string actual)
