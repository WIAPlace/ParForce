using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Spatial hash for immutable scent trail points. Query work is proportional to nearby cells.</summary>
    public sealed class ScentSpatialGrid
    {
        private readonly float cellSize;
        private readonly Dictionary<Vector3Int, List<AIScentTrailPoint>> cells = new Dictionary<Vector3Int, List<AIScentTrailPoint>>();
        private readonly Dictionary<AIScentTrailPoint, Vector3Int> pointCells = new Dictionary<AIScentTrailPoint, Vector3Int>();
        public int CellCount => cells.Count;
        public ScentSpatialGrid(float cellSize) { this.cellSize = Mathf.Max(1f, cellSize); }
        public void Add(AIScentTrailPoint point)
        {
            if (point == null || pointCells.ContainsKey(point)) return;
            Vector3Int cell = ToCell(point.Position);
            if (!cells.TryGetValue(cell, out var list)) { list = new List<AIScentTrailPoint>(8); cells.Add(cell, list); }
            list.Add(point); pointCells.Add(point, cell);
        }
        public void Remove(AIScentTrailPoint point)
        {
            if (point == null || !pointCells.TryGetValue(point, out Vector3Int cell)) return;
            pointCells.Remove(point); if (!cells.TryGetValue(cell, out var list)) return;
            list.Remove(point); if (list.Count == 0) cells.Remove(cell);
        }
        public void Query(Vector3 position, float radius, List<AIScentTrailPoint> results)
        {
            results.Clear(); int range = Mathf.CeilToInt(Mathf.Max(0f, radius) / cellSize); Vector3Int center = ToCell(position);
            for (int x=-range; x<=range; x++) for (int y=-range; y<=range; y++) for (int z=-range; z<=range; z++)
                if (cells.TryGetValue(center + new Vector3Int(x,y,z), out var list)) results.AddRange(list);
        }
        private Vector3Int ToCell(Vector3 p) => new Vector3Int(Mathf.FloorToInt(p.x/cellSize), Mathf.FloorToInt(p.y/cellSize), Mathf.FloorToInt(p.z/cellSize));
    }
}
