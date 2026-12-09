using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day3
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day3.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Part 1: {Part1(lines)}");
            Console.WriteLine($"Part 2: {Part2(lines)}");
        }

        private static long Part1(string[] lines)
        {
            int rows = lines.Length;
            long count = 0;

            for (int r = 0; r < rows; r++)
            {
                var row = lines[r];
                for (int c1 = 0; c1 < row.Length; c1++)
                {
                    if (row[c1] != '#')
                    {
                        continue;
                    }

                    for (int c2 = c1 + 1; c2 < row.Length; c2++)
                    {
                        if (row[c2] != '#')
                        {
                            continue;
                        }

                        int r2 = r + (c2 - c1);
                        if (r2 >= rows)
                        {
                            break;
                        }

                        if (lines[r2][c1] == '#' && lines[r2][c2] == '#')
                        {
                            count++;
                        }
                    }
                }
            }

            return count;
        }

        private static long Part2(string[] lines)
        {
            int rows = lines.Length;
            var trees = new List<(int X, int Y)>();
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < lines[y].Length; x++)
                {
                    if (lines[y][x] == '#')
                    {
                        trees.Add((x, y));
                    }
                }
            }

            bool IsTree(int x, int y) => y >= 0 && y < rows && x >= 0 && x < lines[y].Length && lines[y][x] == '#';

            // Each square has exactly one edge vector (dx, dy) with dx > 0 and dy >= 0;
            // the other two corners are that edge shifted by the rotated vector (-dy, dx).
            long count = 0;
            foreach (var a in trees)
            {
                foreach (var b in trees)
                {
                    int dx = b.X - a.X, dy = b.Y - a.Y;
                    if (dx <= 0 || dy < 0)
                    {
                        continue;
                    }

                    if (IsTree(a.X - dy, a.Y + dx) && IsTree(b.X - dy, b.Y + dx))
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }
}
