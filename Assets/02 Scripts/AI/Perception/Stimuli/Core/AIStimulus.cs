using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Immutable-in-practice event payload distributed by AIStimulusManager.</summary>
    public struct AIStimulus
    {
        public AIStimulusType Type;
        public int SourceId;
        public Transform Source;
        public Vector3 Position;
        public float Intensity;
        public float Radius;
        public float Timestamp;
        public int Faction;

        public AIStimulus(
            AIStimulusType type, int sourceId, Transform source,
            Vector3 position, float intensity, float radius, float timestamp,int faction)
        {
            Type = type;
            SourceId = sourceId;
            Source = source;
            Position = position;
            Intensity = Mathf.Clamp01(intensity);
            Radius = Mathf.Max(0f, radius);
            Timestamp = timestamp;
            Faction = faction;
        }
    }
}
