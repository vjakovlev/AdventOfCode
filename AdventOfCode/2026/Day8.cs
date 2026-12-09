 using System.Text;
using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day8
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day8.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            var seed = Value(lines, "Seed");
            var start = long.Parse(Value(lines, "Password start"));
            var length = int.Parse(Value(lines, "Password length"));

            Console.WriteLine($"Part 1: {Part1(seed, start, length)}");
            Console.WriteLine($"Part 2: {Part2(seed, start, length)}");
        }

        private static string Value(string[] lines, string key) =>
            lines.First(l => l.StartsWith(key + ":")).Split(':')[1].Trim();

        private static string Part1(string seed, long start, int length) => Password(seed, start, length);

        private static string Part2(string seed, long start, int length) => Password(seed, start + 100_000_000_000_000, length);

        // start is 1-based ("60th letter")
        private static string Password(string seed, long start, int length)
        {
            var sb = new StringBuilder();
            for (long p = start - 1; p < start - 1 + length; p++)
            {
                sb.Append(LetterAt(seed, p));
            }

            return sb.ToString();
        }

        // Letter at 0-based position p, without building the string.
        // After step n the length is L0 + n(n+1)/2. Step n appends, at offset j (0..n-1) past the
        // previous length, the letter from 0-based index (2n - 2 - j). Follow that back to the seed.
        private static char LetterAt(string seed, long p)
        {
            long l0 = seed.Length;
            while (p >= l0)
            {
                // Smallest n with L0 + n(n+1)/2 > p
                long n = (long)Math.Sqrt(2.0 * (p - l0));
                while (n > 0 && LengthAfter(l0, n - 1) > p)
                {
                    n--;
                }

                while (LengthAfter(l0, n) <= p)
                {
                    n++;
                }

                long j = p - LengthAfter(l0, n - 1);
                p = 2 * n - 2 - j;
            }
            return seed[(int)p];
        }

        private static long LengthAfter(long l0, long step) => l0 + step * (step + 1) / 2;
    }
}
