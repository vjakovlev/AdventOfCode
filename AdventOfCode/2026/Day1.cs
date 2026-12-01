using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day1
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day1.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Part 1: {Part1(lines)}");
            Console.WriteLine($"Part 2: {Part2(lines)}");
        }

        // Multiply together the three IDs that appear most often.
        private static long Part1(string[] lines)
        {
            var mostCommon = CountIds(lines).OrderByDescending(entry => entry.Count).ToList();
            return MultiplyFirstThree(mostCommon, "Most common");
        }

        // Multiply together the three IDs that appear least often.
        private static long Part2(string[] lines)
        {
            var leastCommon = CountIds(lines).OrderBy(entry => entry.Count).ToList();
            return MultiplyFirstThree(leastCommon, "Least common");
        }

        private static IEnumerable<(int Id, int Count)> CountIds(string[] lines)
        {
            return lines
                .Select(line => int.Parse(line.Trim()))
                .GroupBy(id => id)
                .Select(group => (Id: group.Key, Count: group.Count()));
        }

        private static long MultiplyFirstThree(List<(int Id, int Count)> ranked, string label)
        {
            Console.WriteLine($"{label} IDs (id x count): {string.Join(", ", ranked.Take(4).Select(e => $"{e.Id} x{e.Count}"))}");

            // Only the 3rd/4th boundary matters: if they share a count, a different ID could equally be "3rd".
            if (ranked.Count > 3 && ranked[2].Count == ranked[3].Count)
            {
                Console.WriteLine($"Warning: tie for 3rd place ({label.ToLower()}), answer is ambiguous!");
            }

            return ranked.Take(3).Aggregate(1L, (product, entry) => product * entry.Id);
        }
    }
}
