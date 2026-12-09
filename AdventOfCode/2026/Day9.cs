using AdventOfCode.Common;

namespace AdventOfCode._2026
{
    public static class Day9
    {
        // Direction bits
        private const int Up = 1, Right = 2, Down = 4, Left = 8;

        private static readonly (char Tile, int Mask, long Time)[] Shapes =
        [
            ('|', Up | Down, 2),
            ('-', Left | Right, 3),
            ('F', Down | Right, 5),
            ('7', Down | Left, 7),
            ('L', Up | Right, 11),
            ('J', Up | Left, 13),
        ];

        public static void Run()
        {
            var input = InputReader.ReadInput("Day9.txt", "2026");
            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine($"Part 1: {Part1(lines)}");
            Console.WriteLine($"Part 2: {Part2(lines)}");
        }

        private static long Part1(string[] lines)
        {
            var grid = Deduce(lines);
            return PrintTime(grid);
        }

        private static long Part2(string[] lines)
        {
            var solver = new LoopSolver(lines);
            var grid = solver.Solve();
            if (grid == null)
            {
                throw new InvalidOperationException("No single loop found");
            }
            return PrintTime(grid);
        }

        // Fills every non-# cell with a trace so that all traces form one closed loop.
        private class LoopSolver
        {
            private const sbyte Unknown = 0, Yes = 1, No = 2;
            private static readonly int[] Dr = [-1, 0, 1, 0]; // Up, Right, Down, Left
            private static readonly int[] Dc = [0, 1, 0, -1];

            private readonly string[] _lines;
            private readonly int _rows, _cols, _traceCells;
            private readonly bool[] _blocked;

            private class State
            {
                public sbyte[] Edge;   // cell * 4 + dir
                public int[] Partner;  // for a path endpoint: the other end of its fragment
                public int YesEdges;
                public bool Closed;

                public State Clone()
                {
                    return new State
                    {
                        Edge = (sbyte[])Edge.Clone(),
                        Partner = (int[])Partner.Clone(),
                        YesEdges = YesEdges,
                        Closed = Closed,
                    };
                }
            }

            public LoopSolver(string[] lines)
            {
                _lines = lines;
                _rows = lines.Length;
                _cols = lines[0].Length;
                _blocked = new bool[_rows * _cols];
                for (int id = 0; id < _blocked.Length; id++)
                {
                    _blocked[id] = lines[id / _cols][id % _cols] == '#';
                }
                _traceCells = _blocked.Count(b => !b);
            }

            public char[][] Solve()
            {
                var state = new State
                {
                    Edge = new sbyte[_rows * _cols * 4],
                    Partner = Enumerable.Range(0, _rows * _cols).ToArray(),
                };
                var pending = new Stack<(int Id, int Dir, sbyte Value)>();

                for (int id = 0; id < _blocked.Length; id++)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        int nb = Neighbor(id, d);
                        if (_blocked[id] || nb < 0 || _blocked[nb])
                        {
                            state.Edge[id * 4 + d] = No;
                        }
                    }
                }

                for (int id = 0; id < _blocked.Length; id++)
                {
                    var tile = _lines[id / _cols][id % _cols];
                    var shape = Shapes.FirstOrDefault(s => s.Tile == tile);
                    if (shape.Tile == '\0')
                    {
                        continue;
                    }
                    for (int d = 0; d < 4; d++)
                    {
                        pending.Push((id, d, (shape.Mask & (1 << d)) != 0 ? Yes : No));
                    }
                }

                var solved = Search(state, pending, Enumerable.Range(0, _rows * _cols));
                return solved == null ? null : ToGrid(solved);
            }

            private State Search(State state, Stack<(int Id, int Dir, sbyte Value)> pending, IEnumerable<int> cellsToCheck)
            {
                while (true)
                {
                    if (!Propagate(state, pending, cellsToCheck))
                    {
                        return null;
                    }

                    // Pick the undecided cell with the fewest unknown edges
                    int bestCell = -1, bestUnknown = int.MaxValue;
                    for (int id = 0; id < _blocked.Length && bestUnknown > 2; id++)
                    {
                        if (_blocked[id])
                        {
                            continue;
                        }
                        int unknown = 0;
                        for (int d = 0; d < 4; d++)
                        {
                            if (state.Edge[id * 4 + d] == Unknown)
                            {
                                unknown++;
                            }
                        }
                        if (unknown > 0 && unknown < bestUnknown)
                        {
                            bestCell = id;
                            bestUnknown = unknown;
                        }
                    }

                    if (bestCell < 0)
                    {
                        return state.Closed ? state : null;
                    }

                    int dir = Enumerable.Range(0, 4).First(d => state.Edge[bestCell * 4 + d] == Unknown);

                    // Try "yes" on a copy; if that fails, the edge must be "no" and we continue in place
                    var attempt = state.Clone();
                    var attemptPending = new Stack<(int Id, int Dir, sbyte Value)>();
                    attemptPending.Push((bestCell, dir, Yes));
                    var result = Search(attempt, attemptPending, []);
                    if (result != null)
                    {
                        return result;
                    }

                    pending.Push((bestCell, dir, No));
                    cellsToCheck = [];
                }
            }

            private bool Propagate(State state, Stack<(int Id, int Dir, sbyte Value)> pending, IEnumerable<int> cellsToCheck)
            {
                var cells = new Stack<int>(cellsToCheck);

                while (pending.Count > 0 || cells.Count > 0)
                {
                    if (pending.Count > 0)
                    {
                        var (id, dir, value) = pending.Pop();
                        if (!SetEdge(state, id, dir, value, pending, cells))
                        {
                            return false;
                        }
                        continue;
                    }

                    var cell = cells.Pop();
                    if (_blocked[cell])
                    {
                        continue;
                    }

                    int yes = 0, unknown = 0;
                    for (int d = 0; d < 4; d++)
                    {
                        var e = state.Edge[cell * 4 + d];
                        if (e == Yes)
                        {
                            yes++;
                        }
                        else if (e == Unknown)
                        {
                            unknown++;
                        }
                    }

                    if (yes > 2 || yes + unknown < 2)
                    {
                        return false;
                    }

                    if (unknown > 0 && (yes == 2 || yes + unknown == 2))
                    {
                        var value = yes == 2 ? No : Yes;
                        for (int d = 0; d < 4; d++)
                        {
                            if (state.Edge[cell * 4 + d] == Unknown)
                            {
                                pending.Push((cell, d, value));
                            }
                        }
                    }
                }

                return true;
            }

            private bool SetEdge(State state, int id, int dir, sbyte value,
                Stack<(int Id, int Dir, sbyte Value)> pending, Stack<int> cells)
            {
                var current = state.Edge[id * 4 + dir];
                if (current == value)
                {
                    return true;
                }
                if (current != Unknown)
                {
                    return false;
                }

                int nb = Neighbor(id, dir);
                state.Edge[id * 4 + dir] = value;
                state.Edge[nb * 4 + (dir + 2) % 4] = value;
                cells.Push(id);
                cells.Push(nb);

                if (value == No)
                {
                    return true;
                }

                if (state.Closed)
                {
                    return false;
                }

                int pa = state.Partner[id], pb = state.Partner[nb];
                state.YesEdges++;

                if (pa == nb)
                {
                    // Closing a loop: only allowed if it is the full loop over every trace cell
                    state.Closed = state.YesEdges == _traceCells;
                    return state.Closed;
                }

                state.Partner[pa] = pb;
                state.Partner[pb] = pa;

                // The two ends of the new fragment must not be joined directly (would close a sub-loop)
                if (state.YesEdges + 1 < _traceCells)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        if (Neighbor(pa, d) == pb && state.Edge[pa * 4 + d] == Unknown)
                        {
                            pending.Push((pa, d, No));
                        }
                    }
                }

                return true;
            }

            private int Neighbor(int id, int dir)
            {
                int r = id / _cols + Dr[dir], c = id % _cols + Dc[dir];
                if (r < 0 || r >= _rows || c < 0 || c >= _cols)
                {
                    return -1;
                }
                return r * _cols + c;
            }

            private char[][] ToGrid(State state)
            {
                var grid = new char[_rows][];
                for (int r = 0; r < _rows; r++)
                {
                    grid[r] = new char[_cols];
                    for (int c = 0; c < _cols; c++)
                    {
                        int id = r * _cols + c;
                        int mask = 0;
                        for (int d = 0; d < 4; d++)
                        {
                            if (state.Edge[id * 4 + d] == Yes)
                            {
                                mask |= 1 << d;
                            }
                        }
                        grid[r][c] = _blocked[id] ? '#' : Shapes.First(s => s.Mask == mask).Tile;
                    }
                }
                return grid;
            }
        }

        private static char[][] Deduce(string[] lines)
        {
            int rows = lines.Length, cols = lines[0].Length;
            var grid = lines.Select(l => l.ToCharArray()).ToArray();

            // Per cell: which directions are known to connect (yes) or known not to (no)
            var yes = new int[rows, cols];
            var no = new int[rows, cols];

            bool Blocked(int r, int c) => r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] == '#';

            // Record the state of the edge leaving (r, c) in direction dir, on both sides
            void SetEdge(int r, int c, int dir, bool connected)
            {
                var (dr, dc, opposite) = Step(dir);
                int nr = r + dr, nc = c + dc;
                if (connected)
                {
                    yes[r, c] |= dir;
                    if (!Blocked(nr, nc))
                    {
                        yes[nr, nc] |= opposite;
                    }
                }
                else
                {
                    no[r, c] |= dir;
                    if (!Blocked(nr, nc))
                    {
                        no[nr, nc] |= opposite;
                    }
                }
            }

            void FixTile(int r, int c, int mask)
            {
                foreach (var dir in new[] { Up, Right, Down, Left })
                {
                    SetEdge(r, c, dir, (mask & dir) != 0);
                }
            }

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (grid[r][c] == '#')
                    {
                        continue;
                    }

                    foreach (var dir in new[] { Up, Right, Down, Left })
                    {
                        var (dr, dc, _) = Step(dir);
                        if (Blocked(r + dr, c + dc))
                        {
                            no[r, c] |= dir;
                        }
                    }

                    var shape = Shapes.FirstOrDefault(s => s.Tile == grid[r][c]);
                    if (shape.Tile != '\0')
                    {
                        FixTile(r, c, shape.Mask);
                    }
                }
            }

            // Propagate until no damaged trace can be narrowed to a single shape
            bool changed = true;
            while (changed)
            {
                changed = false;
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        if (grid[r][c] != '.')
                        {
                            continue;
                        }

                        int y = yes[r, c], n = no[r, c];
                        var candidates = Shapes.Where(s => (s.Mask & n) == 0 && (y & ~s.Mask) == 0).ToList();
                        if (candidates.Count == 0)
                        {
                            throw new InvalidOperationException($"No shape fits at row {r}, col {c}");
                        }

                        if (candidates.Count == 1)
                        {
                            grid[r][c] = candidates[0].Tile;
                            FixTile(r, c, candidates[0].Mask);
                            changed = true;
                        }
                    }
                }
            }

            return grid;
        }

        private static (int Dr, int Dc, int Opposite) Step(int dir)
        {
            return dir switch
            {
                Up => (-1, 0, Down),
                Right => (0, 1, Left),
                Down => (1, 0, Up),
                _ => (0, -1, Right),
            };
        }

        // Position factor: 1 + row + 1000 * column
        private static long PrintTime(char[][] grid)
        {
            long total = 0;
            for (int r = 0; r < grid.Length; r++)
            {
                for (int c = 0; c < grid[r].Length; c++)
                {
                    var shape = Shapes.FirstOrDefault(s => s.Tile == grid[r][c]);
                    if (shape.Tile != '\0')
                    {
                        total += shape.Time * (1 + r + 1000L * c);
                    }
                }
            }
            return total;
        }
    }
}
