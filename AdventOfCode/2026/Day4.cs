using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day4
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day4.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Part 1: {Part1(lines)}");
            Console.WriteLine($"Part 2: {Part2(lines)}");
        }

        private static long Part1(string[] lines)
        {
            return lines.Sum(l => (long)MinPeriod(l.Trim()));
        }

        // Smallest p where every residue class mod p has at most one known color.
        private static int MinPeriod(string code)
        {
            for (var p = 1; p < code.Length; p++)
            {
                var slots = new char[p];
                var ok = true;
                for (var i = 0; i < code.Length && ok; i++)
                {
                    var c = code[i];
                    if (c == '?')
                    {
                        continue;
                    }

                    var s = i % p;
                    if (slots[s] == '\0')
                    {
                        slots[s] = c;
                    }
                    else if (slots[s] != c)
                    {
                        ok = false;
                    }
                }
                if (ok)
                {
                    return p;
                }
            }
            return code.Length;
        }

        private static long Part2(string[] lines)
        {
            return MinPeriod(string.Concat(lines.Select(l => l.Trim())));
        }
    }
}
