using System.Numerics;
using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day6
    {
        public static void Run()
        {
            var input = InputReader.ReadInput("Day6.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Part 1: {Part1(lines)}");
            Console.WriteLine($"Part 2: {Part2(lines, (47, 30), (29, 59), (56, 35), 2026)}");
        }

        private static Dictionary<int, HashSet<int>> ParseGraph(string[] lines)
        {
            var graph = new Dictionary<int, HashSet<int>>();
            void Link(int a, int b)
            {
                if (!graph.TryGetValue(a, out var set))
                {
                    graph[a] = set = [];
                }

                set.Add(b);
            }

            foreach (var line in lines)
            {
                var parts = line.Split('-');
                var id = int.Parse(parts[0]);
                foreach (var other in parts[1].Split(',').Select(int.Parse))
                {
                    Link(id, other);
                    Link(other, id);
                }
            }
            return graph;
        }

        private static Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> graph, int start)
        {
            var dist = new Dictionary<int, int> { [start] = 0 };
            var queue = new Queue<int>([start]);
            while (queue.Count > 0)
            {
                var cur = queue.Dequeue();
                foreach (var next in graph[cur])
                {
                    if (dist.TryAdd(next, dist[cur] + 1))
                    {
                        queue.Enqueue(next);
                    }
                }
            }
            return dist;
        }

        private static long Part1(string[] lines)
        {
            var graph = ParseGraph(lines);
            var side = (int)Math.Round(Math.Sqrt(graph.Count));
            var half = side / 2;

            // The middle light is the one exactly half-way (side-1)/2 + (side-1)/2 = side-1 steps from every corner.
            var corners = graph.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();
            var cornerDistances = corners.Select(c => Distances(graph, c)).ToList();

            return graph.Keys.Single(id => cornerDistances.All(d => d[id] == 2 * half));
        }

        // Lays the grid out in its own frame: one corner at (0,0), the other corners at (side-1,0), (0,side-1), (side-1,side-1).
        private static Dictionary<int, Complex> Layout(Dictionary<int, HashSet<int>> graph)
        {
            var side = (int)Math.Round(Math.Sqrt(graph.Count));
            var corners = graph.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).ToList();
            var fromA = Distances(graph, corners[0]);
            var cornerB = corners.First(c => fromA[c] == side - 1);
            var fromB = Distances(graph, cornerB);

            // dA = x + y, dB = (side-1 - x) + y
            return graph.Keys.ToDictionary(id => id, id =>
            {
                var x = (fromA[id] - fromB[id] + side - 1) / 2;
                return new Complex(x, fromA[id] - x);
            });
        }

        private static string Part2(string[] lines, (double X, double Y) p1, (double X, double Y) p2, (double X, double Y) p3, int target)
        {
            var layout = Layout(ParseGraph(lines));
            var t1 = new Complex(p1.X, p1.Y);
            var t2 = new Complex(p2.X, p2.Y);
            var t3 = new Complex(p3.X, p3.Y);

            // Try z -> a*z + b and z -> a*conj(z) + b (rotation + scale, optionally mirrored); keep the one that also places light 3 right.
            foreach (var mirror in new[] { false, true })
            {
                Complex F(Complex z) => mirror ? Complex.Conjugate(z) : z;
                var a = (t2 - t1) / (F(layout[2]) - F(layout[1]));
                var b = t1 - a * F(layout[1]);
                if (Complex.Abs(a * F(layout[3]) + b - t3) > 1e-6)
                {
                    continue;
                }

                var r = a * F(layout[target]) + b;
                if (Math.Abs(r.Real - Math.Round(r.Real)) > 1e-6 || Math.Abs(r.Imaginary - Math.Round(r.Imaginary)) > 1e-6)
                {
                    throw new InvalidOperationException($"Light {target} lands off-grid at {r}");
                }

                return $"{Math.Round(r.Real)},{Math.Round(r.Imaginary)}";
            }
            throw new InvalidOperationException("No orientation fits lights 1, 2 and 3");
        }
    }
}
