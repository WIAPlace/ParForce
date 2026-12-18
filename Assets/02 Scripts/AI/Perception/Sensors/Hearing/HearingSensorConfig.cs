using UnityEngine;

namespace Game.AI.Perception
{
    [CreateAssetMenu(menuName = "AI/Perception/Sensors/Hearing Sensor Config", fileName = "HearingSensorConfig")]
    public sealed class HearingSensorConfig : AIPerceptionConfig
    {
        [Header("Hearing")]
        [Min(0.1f)] public float hearingRange = 30f;
        [Range(0f, 1f)] public float sensitivity = 1f;
        [Range(0f, 1f)] public float minimumConfidence = 0.08f;
        public AnimationCurve distanceFalloff = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        [Header("Occlusion")]
        public LayerMask obstructionLayers = ~0;
        [Range(0f, 1f)] public float obstructedSoundMultiplier = 0.25f;
        public QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

        [Header("Debug")]
        public bool drawDebug = true;
        public bool drawHearingRange = true;
        public bool drawReceivedStimuli = true;
    }
}
