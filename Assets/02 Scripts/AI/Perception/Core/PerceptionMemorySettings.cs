using UnityEngine;

namespace Game.AI.Perception
{
    [CreateAssetMenu(menuName = "Game/AI/Perception/Memory Settings", fileName = "PerceptionMemorySettings")]
    public sealed class PerceptionMemorySettings : ScriptableObject
    {
        [Header("Memory Lifetime")]
        [Min(0.1f)] public float memoryDuration = 20f;
        [Min(0f)] public float confidenceDecayPerSecond = 0.035f;
        [Min(0f)] public float currentDetectionGracePeriod = 0.65f;
        [Min(0f)] public float suspicionDecayPerSecond = 0.025f;

        [Header("Capacity")]
        [Min(1)] public int maximumRememberedTargets = 32;

        [Header("Awareness Thresholds")]
        [Range(0f, 1f)] public float suspiciousThreshold = 0.12f;
        [Range(0f, 1f)] public float investigatingThreshold = 0.3f;
        [Range(0f, 1f)] public float alertedThreshold = 0.58f;
        [Range(0f, 1f)] public float combatReadyThreshold = 0.86f;

        [Header("Suspicion Accumulation")]
        [Min(0f)] public float suspicionGainMultiplier = 0.45f;
        [Range(0f, 1f)] public float minimumSuspicionConfidence = 0.08f;

        [Header("Debug")]
        public bool drawMemoryGizmos = true;
        public bool drawLastKnownPosition = true;
        [Min(0.02f)] public float gizmoRadius = 0.2f;

        private void OnValidate()
        {
            investigatingThreshold = Mathf.Max(suspiciousThreshold, investigatingThreshold);
            alertedThreshold = Mathf.Max(investigatingThreshold, alertedThreshold);
            combatReadyThreshold = Mathf.Max(alertedThreshold, combatReadyThreshold);
        }
    }
}
