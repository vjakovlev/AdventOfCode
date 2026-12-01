using AdventOfCode.Common;

namespace AdventOfCode._2025
{
    public static class Day5
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day5.txt", "2025");

            // Two sections separated by a blank line: fresh ID ranges, then available ingredient IDs.
            var sections = input.ReplaceLineEndings("\n").Trim().Split("\n\n");
            var ranges = sections[0]
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(ParseRange)
                .ToList();
            var ingredientIds = sections[1]
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(line => long.Parse(line.Trim()))
                .ToList();

            Console.WriteLine($"Part 1: {Part1(ranges, ingredientIds)}");
            Console.WriteLine($"Part 2: {Part2(ranges, ingredientIds)}");
        }

        // Count available ingredient IDs that fall inside at least one (inclusive) fresh range.
        private static long Part1(List<(long Start, long End)> ranges, List<long> ingredientIds)
        {
            return ingredientIds.Count(id => ranges.Any(range => id >= range.Start && id <= range.End));
        }

        // Count every distinct ID covered by the ranges. The ranges are far too big to enumerate,
        // so merge overlapping ranges (sorted by start) and sum the sizes of the merged ones.
        private static long Part2(List<(long Start, long End)> ranges, List<long> ingredientIds)
        {
            var sorted = ranges.OrderBy(range => range.Start).ToList();

            long total = 0;
            var (currentStart, currentEnd) = sorted[0];

            foreach (var (start, end) in sorted.Skip(1))
            {
                if (start <= currentEnd)
                {
                    // Overlaps the current merged range: extend it if this one reaches further.
                    currentEnd = Math.Max(currentEnd, end);
                }
                else
                {
                    total += currentEnd - currentStart + 1;
                    (currentStart, currentEnd) = (start, end);
                }
            }

            total += currentEnd - currentStart + 1;
            return total;
        }

        private static (long Start, long End) ParseRange(string line)
        {
            var parts = line.Trim().Split('-');
            return (long.Parse(parts[0]), long.Parse(parts[1]));
        }
    }
}
