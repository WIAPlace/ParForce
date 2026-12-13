using UnityEngine;

namespace Game.AI.Perception
{
    public enum SightDetectionZone
    {
        OutsideFieldOfView = 0,
        Primary = 1,
        Peripheral = 2
    }

    /// <summary>Read-only snapshot of one target considered during the latest sight scan.</summary>
    public struct SightDetectionDebugInfo
    {
        public AIPerceptionTarget Target { get; }
        public int InstanceId { get; }
        public string DisplayName { get; }
        public Vector3 Position { get; }
        public float Distance { get; }
        public float Confidence { get; }
        public SightDetectionZone Zone { get; }
        public bool HasLineOfSight { get; }
        public bool IsDetected { get; }

        public SightDetectionDebugInfo(
            AIPerceptionTarget target,
            Vector3 position,
            float distance,
            float confidence,
            SightDetectionZone zone,
            bool hasLineOfSight,
            bool isDetected)
        {
            Target = target;
            InstanceId = target != null ? target.GetInstanceID() : 0;
            DisplayName = target != null ? target.name : "(Destroyed Target)";
            Position = position;
            Distance = distance;
            Confidence = Mathf.Clamp01(confidence);
            Zone = zone;
            HasLineOfSight = hasLineOfSight;
            IsDetected = isDetected;
        }
    }
}
