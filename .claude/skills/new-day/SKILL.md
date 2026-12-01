---
name: new-day
description: Scaffold a new Advent of Code day in this repo - creates <year>/DayN.cs, the input files, and switches Program.cs to run it. Use when the user wants to start a new day/puzzle, e.g. "/new-day 2026 3" or "set up day 5".
argument-hint: "[year] [day]"
---

# Scaffold a new Advent of Code day

Arguments: `$ARGUMENTS` (year then day). If missing, default the year to the current year and the day to
the next unsolved day number in that year's folder. Ask only if it's genuinely ambiguous.

## Steps

1. **Check it doesn't exist.** If `AdventOfCode/<year>/Day<N>.cs` already exists, stop and tell the user — never overwrite a solution.

2. **Create `AdventOfCode/<year>/Day<N>.cs`:**

   ```csharp
   using AdventOfCode.Common;

   namespace AdventOfCode._<year>
   {
       public static class Day<N>
       {
           public static void Run()
           {
               var input = InputReader.ReadInput("Day<N>.txt", "<year>");
               var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

               Console.WriteLine($"Part 1: {Part1(lines)}");
               Console.WriteLine($"Part 2: {Part2(lines)}");
           }

           private static long Part1(string[] lines)
           {
               return 0;
           }

           private static long Part2(string[] lines)
           {
               return 0;
           }
       }
   }
   ```

3. **Create input files** in `AdventOfCode/<year>/Inputs/` (create the folder if needed):
   - `Day<N>.txt` — empty unless the user has given you their input.
   - `Day<N>.example.txt` — empty unless you have the example from the puzzle text.

4. **Update `AdventOfCode/Program.cs`:** comment out whichever `Run()` line is currently active, then add
   `AdventOfCode._<year>.Day<N>.Run();` under a `//<year>` group (create the group at the bottom if it's a new year).

5. **Build** with `dotnet build AdventOfCode.sln -nologo -v q` and confirm it compiles.

6. Tell the user what was created and remind them to paste the puzzle text and their input
   (Claude can't fetch them — they're behind the user's AoC login).
