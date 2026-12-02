module Utils

open System
open System.IO
open System.Text.RegularExpressions

/// The project directory at compile time. Used as a fallback so inputs are
/// found no matter which directory `dotnet run` is invoked from.
let private projectDir = __SOURCE_DIRECTORY__

/// Locate `input/dayXX.txt`, preferring the current working directory.
let inputPath (day: int) =
    let fileName = sprintf "day%02d.txt" day
    let candidates =
        [ Path.Combine(Environment.CurrentDirectory, "input", fileName)
          Path.Combine(projectDir, "input", fileName) ]

    candidates
    |> List.tryFind File.Exists
    |> Option.defaultWith (fun () -> List.last candidates)

/// Read the input file for a day as an array of lines.
let readLines (day: int) : string array = File.ReadAllLines(inputPath day)

/// Read the input file for a day as one string.
let readText (day: int) : string = File.ReadAllText(inputPath day).Trim()

/// Split text into lines, handling both LF and CRLF and dropping a trailing
/// empty line.
let splitLines (text: string) : string array =
    let lines = text.Replace("\r\n", "\n").Split('\n')

    if lines.Length > 0 && lines.[lines.Length - 1] = "" then
        lines.[.. lines.Length - 2]
    else
        lines

/// Extract every integer (including negatives) from a string.
let parseInts (text: string) : int64 array =
    Regex.Matches(text, @"-?\d+")
    |> Seq.map (fun m -> Int64.Parse(m.Value))
    |> Seq.toArray
