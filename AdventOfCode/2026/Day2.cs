using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day2
    {
        private const string Colors = "roygbv";

        public static void Run()
        {
            var input = InputReader.ReadInput("Day2.txt", "2026").Trim();

            Console.WriteLine($"Part 1: {Part1(input)}");
            Console.WriteLine($"Part 2: {Part2(input)}");
        }

        // Greedily rearrange the program: at each step use the remaining color that moves the robot furthest.
        private static long Part2(string program)
        {
            var remaining = new int[Colors.Length];
            foreach (var c in program)
            {
                remaining[Colors.IndexOf(c)]++;
            }

            var position = 0;
            long total = 0;

            for (var step = 0; step < program.Length; step++)
            {
                // Distance 6 is the same color, 5 is the color just behind, and so on down to 1 (the color just ahead).
                for (var distance = Colors.Length; distance >= 1; distance--)
                {
                    var target = (position + distance) % Colors.Length;
                    if (remaining[target] == 0)
                    {
                        continue;
                    }

                    remaining[target]--;
                    total += distance;
                    position = target;
                    break;
                }
            }

            return total;
        }

        // Total distance travelled when the robot, starting on red, always moves to the next waypoint of each color.
        private static long Part1(string program)
        {
            var position = 0; // index into Colors; robot starts on red
            long total = 0;

            foreach (var c in program)
            {
                var target = Colors.IndexOf(c);
                var distance = (target - position + Colors.Length) % Colors.Length;
                total += distance == 0 ? Colors.Length : distance; // same color means a full lap
                position = target;
            }

            return total;
        }
    }
}
