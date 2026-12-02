---
name: solve-day
description: Solve an Advent of Code puzzle end-to-end in this repo - read the puzzle text, implement in C#, verify on the example, run on the real input and report the answer. Use when the user pastes an AoC puzzle or says "solve day N", "let's do part 2", etc.
argument-hint: "[year] [day]"
---

# Solve an Advent of Code day

Arguments: `$ARGUMENTS` (year then day; default to the current year / day being worked on).

## 1. Get what you need

- **Puzzle text**: must come from the user (pasted). Never fetch adventofcode.com — puzzles and inputs are behind their login.
- **Input**: `AdventOfCode/<year>/Inputs/Day<N>.txt`. If it's missing or empty, ask the user to paste it or save it there.
- If `Day<N>.cs` doesn't exist yet, follow the `new-day` skill first.

## 2. Understand before coding

- Restate the rules in 2–3 lines and note the edge cases (wrap-around, negatives, off-by-one, ties, large numbers → use `long`).
- Note the puzzle's example input and its expected answer (don't save it to a file).

## 3. Implement

- Follow the conventions in CLAUDE.md (static class, `Run()`, `Part1`/`Part2`, `InputReader`).
- Prefer clear, readable C# over code-golf; use `long` when values can grow, and avoid exceptions as control flow.
- Keep the user's existing solutions untouched.

## 4. Verify on the example first

- Temporarily call the part functions with the example input inline in `Run()` and run
  `dotnet run --project AdventOfCode`.
- The output must match the expected example answer. If it doesn't, debug before touching the real input.
- Once verified, remove the example checks so `Run()` prints only the final answers.

## 5. Run the real input

- Switch back to `Day<N>.txt`, run again, and report the answer clearly, e.g. **Part 1: 12345**.
- Do not submit it — the user submits on the AoC site. If they say it's wrong, re-read the puzzle text for missed rules.

## 6. Part 2

- Once the user pastes the Part 2 text, add it to `Part2` without breaking Part 1, re-verify on the example, then run.

## 7. Wrap up (only if the user asks)

- Commit with the message `Day <N> <year> solution added`.
