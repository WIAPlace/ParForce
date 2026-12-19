using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Request used by gameplay systems to publish a stimulus.</summary>
    public struct AIStimulusRequest
    {
        public AIStimulusType Type;
        public Transform Source;
        public int SourceId;
        public Vector3 Position;
        [Range(0f, 1f)] public float Intensity;
        [Min(0f)] public float Radius;
        public int Faction;

        public AIStimulusRequest(
            AIStimulusType type, Transform source, Vector3 position,
            float intensity, float radius, int faction,int sourceId = 0 )
        {
            Type = type;
            Source = source;
            SourceId = source != null ? source.GetInstanceID() : sourceId;
            Position = position;
            Intensity = Mathf.Clamp01(intensity);
            Radius = Mathf.Max(0f, radius);
            Faction = faction;
        }
    }
}
