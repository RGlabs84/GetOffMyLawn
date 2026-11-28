using System.Collections.Generic;
using UnityEngine;

namespace GetOffMyLawn
{
    /// <summary>
    /// Positions of the solid objects (building pieces, trees, logs, rocks) seen in the last scan, bucketed on a 4 m grid
    /// so "is anything solid within a couple of metres of this exit?" costs a handful of lookups (0.3.4). Pivot distance
    /// only: a big stone wall's far end can still be closer than its pivot, so the clearance is generous.
    /// </summary>
    internal sealed class SolidGrid
    {
        private const float Cell = 4f;
        private readonly Dictionary<long, List<Vector3>> _cells = new Dictionary<long, List<Vector3>>();
        private readonly Stack<List<Vector3>> _pool = new Stack<List<Vector3>>();

        public void Clear()
        {
            foreach (List<Vector3> list in _cells.Values)
            {
                list.Clear();
                _pool.Push(list);
            }
            _cells.Clear();
        }

        public void Add(Vector3 p)
        {
            long key = Key(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell));
            if (!_cells.TryGetValue(key, out List<Vector3> list))
            {
                list = _pool.Count > 0 ? _pool.Pop() : new List<Vector3>();
                _cells[key] = list;
            }
            list.Add(p);
        }

        /// <summary>True when a solid object's pivot is within <paramref name="clearance"/> metres (horizontally, and within 6 m vertically).</summary>
        public bool AnyNear(Vector3 p, float clearance)
        {
            int cx = Mathf.FloorToInt(p.x / Cell);
            int cz = Mathf.FloorToInt(p.z / Cell);
            int r = Mathf.CeilToInt(clearance / Cell);
            float c2 = clearance * clearance;
            for (int x = cx - r; x <= cx + r; x++)
            {
                for (int z = cz - r; z <= cz + r; z++)
                {
                    if (!_cells.TryGetValue(Key(x, z), out List<Vector3> list))
                    {
                        continue;
                    }
                    foreach (Vector3 s in list)
                    {
                        float dx = s.x - p.x;
                        float dz = s.z - p.z;
                        if (dx * dx + dz * dz < c2 && Mathf.Abs(s.y - p.y) < 6f)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private static long Key(int x, int z) => ((long)x << 32) | ((long)z & 0xFFFFFFFFL);
    }
}
