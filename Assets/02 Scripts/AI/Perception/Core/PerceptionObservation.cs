using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// A normalized result produced by a perception sensor.
    /// SourceId is an application-level identifier, not a Unity instance ID
    /// intended for network replication.
    /// </summary>
    public struct PerceptionObservation
    {
        public PerceptionType Type;
        public int SourceId;
        public Transform Source;
        public Vector3 Position;
        [Range(0f, 1f)] public float Confidence;
        public float Timestamp;
        public bool IsCurrentlyDetected;
        public int Faction;

        public PerceptionObservation(
            PerceptionType type,
            int sourceId,
            Transform source,
            Vector3 position,
            float confidence,
            float timestamp,
            bool isCurrentlyDetected,
            int faction = 0)
        {
            Type = type;
            SourceId = sourceId;
            Source = source;
            Position = position;
            Confidence = Mathf.Clamp01(confidence);
            Timestamp = timestamp;
            IsCurrentlyDetected = isCurrentlyDetected;
            Faction = faction;
        }
    }
}
