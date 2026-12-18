using UnityEngine;

namespace Game.AI.Perception
{
    [CreateAssetMenu(menuName = "AI/Perception/Sensors/Sight Sensor Config", fileName = "SightSensorConfig")]
    public sealed class SightSensorConfig : AIPerceptionConfig
    {
        [Header("Primary Vision")]
        [Min(0.1f)] public float primaryRange = 20f;
        [Range(1f, 179f)] public float primaryFieldOfView = 90f;

        [Header("Peripheral Vision")]
        public bool usePeripheralVision = true;
        [Min(0.1f)] public float peripheralRange = 30f;
        [Range(1f, 179f)] public float peripheralFieldOfView = 150f;
        [Range(0f, 1f)] public float peripheralSensitivity = 0.45f;

        [Header("Detection")]
        [Min(0f)] public float minimumConfidence = 0.05f;
        [Min(0f)] public float distanceFalloffStart = 0f;
        [Min(0.01f)] public float distanceFalloffEnd = 20f;
        public AnimationCurve distanceFalloff = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        public LayerMask targetLayers = ~0;
        public LayerMask obstructionLayers = ~0;
        [Min(0f)] public float eyeHeight = 1.6f;
        [Min(0f)] public float targetAimHeight = 1f;
        [Min(0.01f)] public float overlapBufferRadius = 0.1f;
        [Min(1)] public int maximumCandidates = 64;
        public QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

        [Header("Debug")]
        public bool drawDebug = true;
        public bool drawPeripheral = true;
        public bool drawLineOfSight = true;
        public bool drawRejectedCandidates;
    }
}
