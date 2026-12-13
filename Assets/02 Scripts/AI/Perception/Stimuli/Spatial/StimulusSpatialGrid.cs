using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Rebuilt when a stimulus is emitted so moving receivers are indexed at current positions.
    /// This trades a small O(receiver count) rebuild for local-cell queries during dispatch.
    /// </summary>
    public sealed class StimulusSpatialGrid
    {
        private readonly float cellSize;
        private readonly Dictionary<Vector3Int, List<IAIPerceptionStimulusReceiver>> cells =
            new Dictionary<Vector3Int, List<IAIPerceptionStimulusReceiver>>();

        public StimulusSpatialGrid(float cellSize)
        {
            this.cellSize = Mathf.Max(1f, cellSize);
        }

        public void Rebuild(IReadOnlyList<IAIPerceptionStimulusReceiver> receivers)
        {
            cells.Clear();
            for (int i = 0; i < receivers.Count; i++)
            {
                IAIPerceptionStimulusReceiver receiver = receivers[i];
                if (receiver == null || !receiver.IsReceiverActive || receiver.ReceiverTransform == null)
                    continue;

                Vector3Int key = ToCell(receiver.ReceiverTransform.position);
                if (!cells.TryGetValue(key, out var list))
                {
                    list = new List<IAIPerceptionStimulusReceiver>(4);
                    cells.Add(key, list);
                }
                list.Add(receiver);
            }
        }

        public void Query(Vector3 position, float radius, List<IAIPerceptionStimulusReceiver> results)
        {
            results.Clear();
            int range = Mathf.CeilToInt(Mathf.Max(0f, radius) / cellSize);
            Vector3Int center = ToCell(position);

            for (int x = -range; x <= range; x++)
            for (int y = -range; y <= range; y++)
            for (int z = -range; z <= range; z++)
            {
                Vector3Int key = center + new Vector3Int(x, y, z);
                if (!cells.TryGetValue(key, out var list)) continue;
                results.AddRange(list);
            }
        }

        private Vector3Int ToCell(Vector3 position)
        {
            return new Vector3Int(
                Mathf.FloorToInt(position.x / cellSize),
                Mathf.FloorToInt(position.y / cellSize),
                Mathf.FloorToInt(position.z / cellSize));
        }
    }
}
