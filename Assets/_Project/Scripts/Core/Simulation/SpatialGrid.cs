using System;
using System.Collections.Generic;
using IncrementalGalaxy.Core.Common;

namespace IncrementalGalaxy.Core.Simulation
{
    /// <summary>
    /// A uniform grid over the live bodies (free, in orbit, or moons), rebuilt each step, so a
    /// system can find the bodies near a point without looking at every body (Teschner et al.
    /// 2003, "Optimized Spatial Hashing"). Cells are hashed into a fixed table, so space never
    /// runs out however far the player travels. Nothing is allocated once the arrays have grown.
    /// </summary>
    internal sealed class SpatialGrid
    {
        private const int TableSize = 4096;
        private const int TableMask = TableSize - 1;
        private const int HashX = 73856093;
        private const int HashY = 19349663;

        private readonly int[] _cellStart = new int[TableSize + 1];
        private readonly int[] _cellFill = new int[TableSize];
        private int[] _items = new int[1024];
        private int[] _cellOf = new int[1024];
        private int[] _visited = new int[64];
        private float _cellSize = 1f;

        /// <summary>Puts every live body into the grid by where it is now. Indices stay valid until the store next sweeps.</summary>
        public void Build(BodyStore bodies, float cellSize)
        {
            _cellSize = Math.Max(cellSize, 0.01f);
            if (_items.Length < bodies.Count)
            {
                _items = new int[bodies.Count * 2];
                _cellOf = new int[bodies.Count * 2];
            }

            Array.Clear(_cellStart, 0, _cellStart.Length);
            for (int i = 0; i < bodies.Count; i++)
            {
                BodyPhase phase = bodies.Phase[i];
                if (phase != BodyPhase.Free && phase != BodyPhase.Orbiting && phase != BodyPhase.Moon)
                {
                    _cellOf[i] = -1;
                    continue;
                }

                int cell = CellOf(bodies.Pos[i]);
                _cellOf[i] = cell;
                _cellStart[cell + 1]++;
            }

            // Counting sort: turn the counts into start offsets, then drop each body into place.
            for (int c = 0; c < TableSize; c++)
            {
                _cellStart[c + 1] += _cellStart[c];
            }

            Array.Copy(_cellStart, _cellFill, TableSize);
            for (int i = 0; i < bodies.Count; i++)
            {
                int cell = _cellOf[i];
                if (cell >= 0)
                {
                    _items[_cellFill[cell]++] = i;
                }
            }
        }

        /// <summary>
        /// Fills "results" with the bodies in every cell within "radius" of "center". It is a
        /// coarse pass: callers still check the real distance. Bodies added since the last build
        /// are not in it.
        /// </summary>
        public void FindNear(Vec2 center, float radius, List<int> results)
        {
            results.Clear();
            int minX = (int)MathF.Floor((center.X - radius) / _cellSize);
            int maxX = (int)MathF.Floor((center.X + radius) / _cellSize);
            int minY = (int)MathF.Floor((center.Y - radius) / _cellSize);
            int maxY = (int)MathF.Floor((center.Y + radius) / _cellSize);
            int cells = (maxX - minX + 1) * (maxY - minY + 1);
            if (_visited.Length < cells)
            {
                _visited = new int[cells * 2];
            }

            int visitedCount = 0;
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    // Far-apart cells can share a hash slot. Each slot is read once per query.
                    int slot = Hash(x, y);
                    if (Array.IndexOf(_visited, slot, 0, visitedCount) >= 0)
                    {
                        continue;
                    }

                    _visited[visitedCount++] = slot;
                    for (int k = _cellStart[slot]; k < _cellStart[slot + 1]; k++)
                    {
                        results.Add(_items[k]);
                    }
                }
            }
        }

        private int CellOf(Vec2 position)
        {
            return Hash((int)MathF.Floor(position.X / _cellSize), (int)MathF.Floor(position.Y / _cellSize));
        }

        private static int Hash(int x, int y)
        {
            return ((x * HashX) ^ (y * HashY)) & TableMask;
        }
    }
}
