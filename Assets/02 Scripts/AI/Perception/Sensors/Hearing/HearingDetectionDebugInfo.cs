using UnityEngine;

namespace Game.AI.Perception
{
    public struct HearingDetectionDebugInfo
    {
        public AIStimulusType Type { get; }
        public int SourceId { get; }
        public string SourceName { get; }
        public Vector3 Position { get; }
        public float Distance { get; }
        public float RawIntensity { get; }
        public float Confidence { get; }
        public bool WasObstructed { get; }
        public bool WasAccepted { get; }

        public HearingDetectionDebugInfo(
            AIStimulus stimulus, float distance, float confidence,
            bool obstructed, bool accepted)
        {
            Type = stimulus.Type;
            SourceId = stimulus.SourceId;
            SourceName = stimulus.Source != null ? stimulus.Source.name : "World stimulus";
            Position = stimulus.Position;
            Distance = distance;
            RawIntensity = stimulus.Intensity;
            Confidence = Mathf.Clamp01(confidence);
            WasObstructed = obstructed;
            WasAccepted = accepted;
        }
    }
}
