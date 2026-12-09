using System.Text.RegularExpressions;
using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day5
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day5.txt", "2026");
            var buttons = ParseButtons(input);

            Console.WriteLine($"Part 1: {Part1(buttons)}");
            Console.WriteLine($"Part 2: {Part2(buttons)}");
        }

        private static List<Func<long, long>> ParseButtons(string input)
        {
            return Regex.Matches(input, @"\[(.*?)\]")
                .Select(m => ParseButton(m.Groups[1].Value))
                .ToList();
        }

        private static Func<long, long> ParseButton(string label)
        {
            if (label == "oct")
            {
                return v => long.Parse(Convert.ToString(v, 8));
            }

            if (label == "bksp")
            {
                return v => v / 10;
            }

            if (label.StartsWith('*'))
            {
                var a = long.Parse(label[1..]);
                return v => v * a;
            }
            if (label.StartsWith('/'))
            {
                var a = long.Parse(label[1..]);
                return v => v / a;
            }
            if (label.Contains("->"))
            {
                var parts = label.Split("->");
                return v => long.Parse(v.ToString().Replace(parts[0], parts[1]));
            }
            return v => v == 0 ? long.Parse(label) : long.Parse(v.ToString() + label);
        }

        private static HashSet<long> Reachable(List<Func<long, long>> buttons, int maxPresses, long limit = long.MaxValue)
        {
            var seen = new HashSet<long> { 0 };
            var frontier = new HashSet<long> { 0 };
            for (var i = 0; i < maxPresses && frontier.Count > 0; i++)
            {
                var next = new HashSet<long>();
                foreach (var v in frontier)
                {
                    foreach (var b in buttons)
                    {
                        var r = b(v);
                        if (r > limit)
                        {
                            r = v;
                        }

                        if (seen.Add(r))
                        {
                            next.Add(r);
                        }
                    }
                }

                frontier = next;
            }
            return seen;
        }

        private static long Part1(List<Func<long, long>> buttons)
        {
            return Reachable(buttons, 3).Sum();
        }

        private static long Part2(List<Func<long, long>> buttons)
        {
            return Reachable(buttons, int.MaxValue, 9999).Sum();
        }
    }
}
