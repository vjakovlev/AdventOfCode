using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day11
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day11.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Part 1: {Part1(lines)}");
            Console.WriteLine($"Part 2: {Part2(lines)}");
        }

        private static long Part1(string[] lines)
        {
            return Execute(lines, 2026);
        }

        // Work backwards from {2026}: for each instruction (bottom to top), replace the target set
        // with its preimage. Each preimage is a union of bounded intervals, so we never enumerate IDs.
        private static long Part2(string[] lines)
        {
            var targets = new List<(long Lo, long Hi)> { (2026, 2026) };

            for (int i = lines.Length - 1; i >= 0; i--)
            {
                targets = Merge(Preimage(lines[i], targets));
            }

            long count = 0;
            foreach (var (lo, hi) in targets)
            {
                count += hi - lo + 1;
            }

            return count;
        }

        private static List<(long Lo, long Hi)> Preimage(string line, List<(long Lo, long Hi)> targets)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var isAdd = parts[2] == "acc";
            var x = long.Parse(isAdd ? parts[4] : parts[2]);

            // Inputs where the instruction runs, and where it is skipped.
            (long Lo, long Hi) runs = (long.MinValue, long.MaxValue);
            (long Lo, long Hi) skips = (1, 0);
            if (parts.Length > 5)
            {
                var limit = long.Parse(parts[8]);
                if (parts[7] == "<")
                {
                    runs = (long.MinValue, limit - 1);
                    skips = (limit, long.MaxValue);
                }
                else
                {
                    runs = (limit + 1, long.MaxValue);
                    skips = (long.MinValue, limit);
                }
            }

            var result = new List<(long Lo, long Hi)>();
            foreach (var (lo, hi) in targets)
            {
                // Inputs that the operation maps into [lo, hi].
                var source = isAdd ? (Lo: lo - x, Hi: hi - x) : (Lo: x - hi, Hi: x - lo);
                AddIntersection(result, source, runs);
                AddIntersection(result, (lo, hi), skips);
            }

            return result;
        }

        private static void AddIntersection(List<(long Lo, long Hi)> result, (long Lo, long Hi) a, (long Lo, long Hi) b)
        {
            var lo = Math.Max(a.Lo, b.Lo);
            var hi = Math.Min(a.Hi, b.Hi);
            if (lo <= hi)
            {
                result.Add((lo, hi));
            }
        }

        private static List<(long Lo, long Hi)> Merge(List<(long Lo, long Hi)> intervals)
        {
            var merged = new List<(long Lo, long Hi)>();
            foreach (var (lo, hi) in intervals.OrderBy(r => r.Lo))
            {
                if (merged.Count > 0 && lo <= merged[^1].Hi + 1)
                {
                    merged[^1] = (merged[^1].Lo, Math.Max(merged[^1].Hi, hi));
                }
                else
                {
                    merged.Add((lo, hi));
                }
            }

            return merged;
        }

        private static long Execute(string[] lines, long acc)
        {
            foreach (var line in lines)
            {
                acc = Step(line, acc);
            }

            return acc;
        }

        // Formats: "acc = acc + X [if acc </> Y]" or "acc = X - acc [if acc </> Y]"
        private static long Step(string line, long acc)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length > 5)
            {
                var limit = long.Parse(parts[8]);
                var applies = parts[7] == "<" ? acc < limit : acc > limit;
                if (!applies)
                {
                    return acc;
                }
            }

            return checked(parts[2] == "acc"
                ? acc + long.Parse(parts[4])
                : long.Parse(parts[2]) - acc);
        }
    }
}
