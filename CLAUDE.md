# Advent of Code

Personal Advent of Code solutions (https://adventofcode.com/) in C# / .NET 10.
2026 is being solved together with Claude 🎄

## Layout

```
AdventOfCode.sln
AdventOfCode/
  AdventOfCode.csproj      # net10.0 console app, ImplicitUsings on, Nullable off
  Program.cs               # top-level statements; uncomment the day you want to run
  Common/InputReader.cs    # InputReader.ReadInput("DayN.txt", "<year>")
  <year>/DayN.cs           # one static class per day
  <year>/Inputs/DayN.txt   # puzzle input (per-user, comes from the user)
```

## Conventions

- Namespace `AdventOfCode._<year>` (leading underscore because namespaces can't start with a digit).
- Each day is `public static class DayN` with a `public static void Run()` entry point that prints the answer(s) with `Console.WriteLine`.
- Read input via `InputReader.ReadInput("DayN.txt", "<year>")`. Input files use `\r\n` line endings on Windows; prefer splitting with
  `input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)` (or `ReplaceLineEndings`) so it doesn't matter.
- Part 1 and Part 2 live in the same class (e.g. `Part1(...)` / `Part2(...)` helpers called from `Run()`), printing both.
- `Program.cs` keeps a commented-out line for every solved day, grouped by year; only the day being worked on is uncommented.
- **Always use braces** for `if` / `else` / `for` / `foreach` / `while` / `do` / `using` / `lock` bodies, even
  single statements, and never put the body on the same line as the condition. No `if (x) continue;` or
  brace-less loops:
  ```csharp
  for (long p = start; p < end; p++)
  {
      sb.Append(LetterAt(seed, p));
  }
  ```
  Enforced by `.editorconfig` (`csharp_prefer_braces`, IDE0011); fix existing violations with
  `dotnet format style AdventOfCode.sln --diagnostics IDE0011 --severity warn`.
- Don't create `DayN.example.txt` files. Verify examples by calling the part functions on the example input inline,
  and remove those checks once verified so `Run()` prints only the final answers.

## Running

```powershell
dotnet run --project AdventOfCode      # from the repo root
```

`InputReader` resolves paths from the exe location, so it works from VS or the CLI regardless of working directory.

## Working with Claude on puzzles

- Puzzle text and inputs are behind the user's AoC login — never try to fetch them; ask the user to paste them.
- Always verify against the example from the puzzle text before running the real input.
- Never submit answers — report them and let the user submit.
- Commit style: `Day N <year> solution added` (only when the user asks to commit).

## Skills

- `/new-day <year> <day>` — scaffold `DayN.cs`, input files and the `Program.cs` entry.
- `/solve-day <year> <day>` — full workflow: puzzle text → example test → real answer → part 2.
