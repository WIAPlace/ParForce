using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Incremental receiver index. Receiver membership changes only when its cell changes.</summary>
    public sealed class StimulusSpatialGrid
    {
        private readonly float cellSize;
        private readonly Dictionary<Vector3Int, List<IAIPerceptionStimulusReceiver>> cells = new Dictionary<Vector3Int, List<IAIPerceptionStimulusReceiver>>();
        private readonly Dictionary<IAIPerceptionStimulusReceiver, Vector3Int> receiverCells = new Dictionary<IAIPerceptionStimulusReceiver, Vector3Int>();
        public int CellCount => cells.Count;

        public StimulusSpatialGrid(float cellSize) { this.cellSize = Mathf.Max(1f, cellSize); }

        public void Register(IAIPerceptionStimulusReceiver receiver)
        {
            if (!IsAlive(receiver) || !receiver.IsReceiverActive || receiver.ReceiverTransform == null) return;
            Vector3Int cell = ToCell(receiver.ReceiverTransform.position);
            if (receiverCells.TryGetValue(receiver, out Vector3Int oldCell))
            {
                if (oldCell == cell) return;
                RemoveFromCell(receiver, oldCell);
            }
            AddToCell(receiver, cell);
        }

        public void Unregister(IAIPerceptionStimulusReceiver receiver)
        {
            if (receiver == null) return;
            if (receiverCells.TryGetValue(receiver, out Vector3Int cell)) RemoveFromCell(receiver, cell);
        }

        public void UpdateReceiver(IAIPerceptionStimulusReceiver receiver)
        {
            if (!IsAlive(receiver)) { Unregister(receiver); return; }
            if (!receiver.IsReceiverActive || receiver.ReceiverTransform == null) { Unregister(receiver); return; }
            Register(receiver);
        }

        public void Query(Vector3 position, float radius, List<IAIPerceptionStimulusReceiver> results)
        {
            results.Clear();
            int range = Mathf.CeilToInt(Mathf.Max(0f, radius) / cellSize);
            Vector3Int center = ToCell(position);
            for (int x = -range; x <= range; x++)
            for (int y = -range; y <= range; y++)
            for (int z = -range; z <= range; z++)
                if (cells.TryGetValue(center + new Vector3Int(x, y, z), out var list)) results.AddRange(list);
        }

        private void AddToCell(IAIPerceptionStimulusReceiver receiver, Vector3Int cell)
        {
            if (!cells.TryGetValue(cell, out var list)) { list = new List<IAIPerceptionStimulusReceiver>(4); cells.Add(cell, list); }
            list.Add(receiver); receiverCells[receiver] = cell;
        }

        private void RemoveFromCell(IAIPerceptionStimulusReceiver receiver, Vector3Int cell)
        {
            receiverCells.Remove(receiver);
            if (!cells.TryGetValue(cell, out var list)) return;
            list.Remove(receiver); if (list.Count == 0) cells.Remove(cell);
        }

        private static bool IsAlive(IAIPerceptionStimulusReceiver receiver)
        {
            if (ReferenceEquals(receiver, null)) return false;
            return !(receiver is UnityEngine.Object unityObject) || unityObject != null;
        }
        private Vector3Int ToCell(Vector3 p) => new Vector3Int(Mathf.FloorToInt(p.x / cellSize), Mathf.FloorToInt(p.y / cellSize), Mathf.FloorToInt(p.z / cellSize));
    }
}
