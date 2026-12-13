using UnityEngine;

namespace Game.AI.Perception
{
    public enum ScentSampleSelectionMode
    {
        Freshest,
        Strongest
    }

    [CreateAssetMenu(menuName = "Game/AI/Perception/Sensors/Smell Sensor Config", fileName = "SmellSensorConfig")]
    public sealed class SmellSensorConfig : AIPerceptionConfig
    {
        [Header("Detection")]
        [Min(0.1f)] public float smellRange = 18f;
        [Range(0f, 2f)] public float sensitivity = 1f;
        [Range(0f, 1f)] public float minimumConfidence = 0.08f;
        [Min(0.1f)] public float gradientProbeDistance = 1.5f;
        [Tooltip("Optional scent ID filter. Leave empty to detect every scent.")]
        public string scentIdFilter = string.Empty;

        [Header("Sample Selection")]
        [Tooltip("Freshest selects the newest eligible trail sample first. Strongest selects by confidence, as in the previous behavior.")]
        public ScentSampleSelectionMode sampleSelectionMode = ScentSampleSelectionMode.Freshest;

        [Header("Scent Freshness")]
        [Tooltip("Samples older than this are ignored. Set to 0 to disable the hard age limit.")]
        [Min(0f)] public float maximumScentAge = 90f;
        [Tooltip("Samples this new or newer receive full freshness. Older samples fade toward the maximum age.")]
        [Min(0f)] public float preferredScentAge = 8f;
        [Tooltip("Controls how quickly freshness falls after the preferred age. Higher values favor very recent samples.")]
        [Min(0.1f)] public float freshnessFalloff = 1.5f;
        [Tooltip("How strongly freshness affects detection confidence. 0 uses scent strength only; 1 strongly favors fresh samples.")]
        [Range(0f, 1f)] public float freshnessPriority = 0.85f;
        [Tooltip("Samples with a freshness score below this value are ignored. Set to 0 to disable this additional filter.")]
        [Range(0f, 1f)] public float minimumFreshness = 0.05f;

        [Header("Distance Falloff")]
        public AnimationCurve distanceFalloff = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        [Header("Debug")]
        public bool drawDebug = true;
        public bool drawSmellRange = true;
        public bool drawDetectedScent = true;
    }
}
