using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day7
    {
        // One linear equation: sum(coef * location) = (X, Y)
        private class Equation
        {
            public Dictionary<string, decimal> Coefs = new();
            public decimal X, Y;
        }

        public static void Run()
        {
            var input = InputReader.ReadInput("Day7.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Part 1: {Part1(lines)}");
            Console.WriteLine($"Part 2: {Part2(lines)}");
        }

        private static string Part1(string[] lines) => Locate("SHOVEL", lines);

        private static string Part2(string[] lines) => Locate("X", lines);

        private static string Locate(string name, string[] lines)
        {
            var pivots = Solve(Parse(lines));
            if (!pivots.TryGetValue(name, out var eq) || eq.Coefs.Count != 1)
            {
                return "undetermined";
            }

            return $"{Math.Round(eq.X)},{Math.Round(eq.Y)}";
        }

        // Names can be defined more than once and a definition can be used "backwards"
        // (e.g. X from "BH is between X and QDFJQ"), so treat every line as a linear equation.
        private static List<Equation> Parse(string[] lines)
        {
            var equations = new List<Equation>();
            foreach (var line in lines)
            {
                var parts = line.Split(' ');
                var eq = new Equation();

                if (parts[2] == "at")
                {
                    // A = (x, y)
                    var xy = parts[3].Split(',');
                    Add(eq, parts[0], 1);
                    eq.X = decimal.Parse(xy[0]);
                    eq.Y = decimal.Parse(xy[1]);
                }
                else if (parts[2] == "between")
                {
                    // 2Z - A - B = 0
                    Add(eq, parts[0], 2);
                    Add(eq, parts[3], -1);
                    Add(eq, parts[5], -1);
                }
                else
                {
                    // Y - X = (dx, dy)
                    var xy = parts[2].Split(',');
                    Add(eq, parts[0], 1);
                    Add(eq, parts[4], -1);
                    eq.X = decimal.Parse(xy[0]);
                    eq.Y = decimal.Parse(xy[1]);
                }
                equations.Add(eq);
            }
            return equations;
        }

        private static void Add(Equation eq, string name, decimal coef)
        {
            var value = eq.Coefs.GetValueOrDefault(name) + coef;
            if (Math.Abs(value) < 1e-18m)
            {
                eq.Coefs.Remove(name); // absorb decimal rounding noise
            }
            else
            {
                eq.Coefs[name] = value;
            }
        }

        // Gauss-Jordan elimination on sparse rows. Returns pivot variable -> its reduced row;
        // a variable is fully determined when its row contains only itself.
        private static Dictionary<string, Equation> Solve(List<Equation> equations)
        {
            var pivots = new Dictionary<string, Equation>();

            foreach (var eq in equations)
            {
                // Eliminate existing pivot variables from the new row
                string hit;
                while ((hit = eq.Coefs.Keys.FirstOrDefault(pivots.ContainsKey)) != null)
                {
                    Subtract(eq, pivots[hit], eq.Coefs[hit]);
                }

                if (eq.Coefs.Count == 0)
                {
                    continue; // redundant (consistent duplicate)
                }

                // Normalize on a new pivot variable
                var pivot = eq.Coefs.Keys.First();
                var c = eq.Coefs[pivot];
                foreach (var key in eq.Coefs.Keys.ToList())
                {
                    eq.Coefs[key] /= c;
                }

                eq.X /= c;
                eq.Y /= c;

                // Eliminate the new pivot from all existing rows
                foreach (var other in pivots.Values)
                {
                    if (other.Coefs.TryGetValue(pivot, out var k))
                    {
                        Subtract(other, eq, k);
                    }
                }

                pivots[pivot] = eq;
            }

            return pivots;
        }

        // target -= factor * source
        private static void Subtract(Equation target, Equation source, decimal factor)
        {
            foreach (var (name, coef) in source.Coefs)
            {
                Add(target, name, -factor * coef);
            }

            target.X -= factor * source.X;
            target.Y -= factor * source.Y;
        }
    }
}
