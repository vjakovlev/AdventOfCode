using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day10
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day10.txt", "2026");

            Console.WriteLine($"Part 1: {Part1(input)}");
            Console.WriteLine($"Part 2: {Part2(input)}");
        }

        private static long Part1(string input)
        {
            var regions = input.ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
            long product = 1;
            foreach (var region in regions)
            {
                var grid = region.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                product *= MinInstructions(grid);
            }
            return product;
        }

        private static long Part2(string input)
        {
            var regions = input.ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
            long product = 1;
            foreach (var region in regions)
            {
                var grid = region.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                product *= MinBroadcastInstructions(grid);
            }
            return product;
        }

        // Each robot lives in its own walled-off compartment, so robots never block each other.
        // State = every robot's cell index within its compartment, packed into a long; BFS over broadcasts.
        private static long MinBroadcastInstructions(string[] grid)
        {
            int rows = grid.Length;
            int cols = grid[0].Length;
            int[] dr = [-1, 1, 0, 0];
            int[] dc = [0, 0, -1, 1];

            var robots = new List<(int R, int C)>();
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (grid[r][c] == '@')
                    {
                        robots.Add((r, c));
                    }
                }
            }

            var moves = new List<int[][]>();      // moves[robot][cell][dir] -> cell
            var isShelter = new List<bool[]>();
            var shelterDist = new List<int[]>();  // distance from each cell to the nearest shelter
            var shifts = new List<int>();
            var masks = new List<long>();
            var signatures = new HashSet<string>();
            int totalBits = 0;
            long start = 0;

            foreach (var robot in robots)
            {
                // Flood-fill the robot's compartment and index its cells.
                var index = new Dictionary<(int, int), int>();
                var cells = new List<(int R, int C)>();
                var queue = new Queue<(int R, int C)>();
                index[robot] = 0;
                cells.Add(robot);
                queue.Enqueue(robot);
                while (queue.Count > 0)
                {
                    var (r, c) = queue.Dequeue();
                    for (int k = 0; k < 4; k++)
                    {
                        var nb = (r + dr[k], c + dc[k]);
                        if (nb.Item1 < 0 || nb.Item2 < 0 || nb.Item1 >= rows || nb.Item2 >= cols
                            || grid[nb.Item1][nb.Item2] == '#' || index.ContainsKey(nb))
                        {
                            continue;
                        }
                        if (grid[nb.Item1][nb.Item2] == '@')
                        {
                            throw new InvalidOperationException("Robots share a compartment; collisions not handled.");
                        }
                        index[nb] = cells.Count;
                        cells.Add(nb);
                        queue.Enqueue(nb);
                    }
                }

                // Robots in identically shaped compartments always move in lockstep; keep only one.
                var signature = string.Join(";", cells.Select(p => $"{p.R - robot.R},{p.C - robot.C},{grid[p.R][p.C]}"));
                if (!signatures.Add(signature))
                {
                    continue;
                }

                var m = new int[cells.Count][];
                var shelter = new bool[cells.Count];
                for (int j = 0; j < cells.Count; j++)
                {
                    var (r, c) = cells[j];
                    shelter[j] = grid[r][c] == 'S';
                    m[j] = new int[4];
                    for (int k = 0; k < 4; k++)
                    {
                        m[j][k] = index.TryGetValue((r + dr[k], c + dc[k]), out int t) ? t : j;
                    }
                }

                // Multi-source BFS from shelters (moves are symmetric between open cells).
                var sd = Enumerable.Repeat(-1, cells.Count).ToArray();
                var bq = new Queue<int>();
                for (int j = 0; j < cells.Count; j++)
                {
                    if (shelter[j])
                    {
                        sd[j] = 0;
                        bq.Enqueue(j);
                    }
                }
                while (bq.Count > 0)
                {
                    int j = bq.Dequeue();
                    foreach (int t in m[j])
                    {
                        if (sd[t] < 0)
                        {
                            sd[t] = sd[j] + 1;
                            bq.Enqueue(t);
                        }
                    }
                }

                int bits = Math.Max(1, (int)Math.Ceiling(Math.Log2(cells.Count)));
                moves.Add(m);
                isShelter.Add(shelter);
                shelterDist.Add(sd);
                shifts.Add(totalBits);
                masks.Add((1L << bits) - 1);
                totalBits += bits;
                // start cell index is 0 for every robot, so start stays 0
            }

            if (totalBits > 63)
            {
                throw new InvalidOperationException($"State needs {totalBits} bits.");
            }

            int n = moves.Count;

            // Admissible, consistent heuristic: the furthest robot still needs at least its own shelter distance.
            int Heuristic(long state)
            {
                int h = 0;
                for (int i = 0; i < n; i++)
                {
                    h = Math.Max(h, shelterDist[i][(int)((state >> shifts[i]) & masks[i])]);
                }
                return h;
            }

            // A* with a bucket queue (unit edge costs).
            var best = new Dictionary<long, int> { [start] = 0 };
            var buckets = new List<List<long>>();
            void Push(long state, int f)
            {
                while (buckets.Count <= f)
                {
                    buckets.Add([]);
                }
                buckets[f].Add(state);
            }
            Push(start, Heuristic(start));

            for (int f = 0; f < buckets.Count; f++)
            {
                // Bucket f can grow while we iterate (h can drop by 1 with g +1), so index by position.
                for (int b = 0; b < buckets[f].Count; b++)
                {
                    long state = buckets[f][b];
                    int g = best[state];
                    int h = Heuristic(state);
                    if (g + h != f)
                    {
                        continue; // stale entry
                    }
                    if (h == 0)
                    {
                        return g; // every robot is on a shelter
                    }
                    for (int k = 0; k < 4; k++)
                    {
                        long ns = 0;
                        for (int i = 0; i < n; i++)
                        {
                            int cell = (int)((state >> shifts[i]) & masks[i]);
                            ns |= (long)moves[i][cell][k] << shifts[i];
                        }
                        if (!best.TryGetValue(ns, out int old) || g + 1 < old)
                        {
                            best[ns] = g + 1;
                            Push(ns, g + 1 + Heuristic(ns));
                        }
                    }
                }
                buckets[f].Clear();
            }
            return -1;
        }

        // Unlabeled robots: the min-cost robot→shelter matching on shortest-path distances is always
        // achievable collision-free (robots that would collide can swap targets), so it is the answer.
        private static long MinInstructions(string[] grid)
        {
            var robots = new List<(int R, int C)>();
            var shelters = new List<(int R, int C)>();
            for (int r = 0; r < grid.Length; r++)
            {
                for (int c = 0; c < grid[r].Length; c++)
                {
                    if (grid[r][c] == '@')
                    {
                        robots.Add((r, c));
                    }
                    else if (grid[r][c] == 'S')
                    {
                        shelters.Add((r, c));
                    }
                }
            }

            var dist = new long[robots.Count][];
            for (int i = 0; i < robots.Count; i++)
            {
                var d = Bfs(grid, robots[i]);
                dist[i] = shelters.Select(s => (long)d[s.R, s.C]).ToArray();
            }

            // dp[mask] = min cost assigning the first popcount(mask) robots to the shelters in mask
            int n = shelters.Count;
            var dp = new long[1 << n];
            Array.Fill(dp, long.MaxValue);
            dp[0] = 0;
            for (int mask = 0; mask < (1 << n); mask++)
            {
                if (dp[mask] == long.MaxValue)
                {
                    continue;
                }
                int robot = System.Numerics.BitOperations.PopCount((uint)mask);
                if (robot >= robots.Count)
                {
                    continue;
                }
                for (int s = 0; s < n; s++)
                {
                    if ((mask & (1 << s)) != 0 || dist[robot][s] < 0)
                    {
                        continue;
                    }
                    int next = mask | (1 << s);
                    dp[next] = Math.Min(dp[next], dp[mask] + dist[robot][s]);
                }
            }

            long best = long.MaxValue;
            for (int mask = 0; mask < (1 << n); mask++)
            {
                if (System.Numerics.BitOperations.PopCount((uint)mask) == robots.Count)
                {
                    best = Math.Min(best, dp[mask]);
                }
            }
            return best;
        }

        private static int[,] Bfs(string[] grid, (int R, int C) start)
        {
            int rows = grid.Length;
            int cols = grid[0].Length;
            var d = new int[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    d[r, c] = -1;
                }
            }

            var queue = new Queue<(int R, int C)>();
            d[start.R, start.C] = 0;
            queue.Enqueue(start);
            int[] dr = [-1, 1, 0, 0];
            int[] dc = [0, 0, -1, 1];
            while (queue.Count > 0)
            {
                var (r, c) = queue.Dequeue();
                for (int k = 0; k < 4; k++)
                {
                    int nr = r + dr[k];
                    int nc = c + dc[k];
                    if (nr < 0 || nc < 0 || nr >= rows || nc >= cols || grid[nr][nc] == '#' || d[nr, nc] >= 0)
                    {
                        continue;
                    }
                    d[nr, nc] = d[r, c] + 1;
                    queue.Enqueue((nr, nc));
                }
            }
            return d;
        }
    }
}
