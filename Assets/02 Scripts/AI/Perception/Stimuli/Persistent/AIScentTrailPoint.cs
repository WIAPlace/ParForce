using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>One persistent sample in a scent trail.</summary>
    public sealed class AIScentTrailPoint
    {
        public int SourceId { get; }
        public Transform Source { get; }
        public AIScentProfile Profile { get; }
        public Vector3 Position { get; }
        public float BaseIntensity { get; }
        public float Radius { get; }
        public float CreatedAt { get; }
        public float ExpiresAt { get; }
        public int Faction {get; }

        public AIScentTrailPoint(int sourceId, Transform source, AIScentProfile profile,
            Vector3 position, float intensity, float radius, float createdAt, float lifetime, int faction)
        {
            SourceId = sourceId;
            Source = source;
            Profile = profile;
            Position = position;
            BaseIntensity = Mathf.Clamp01(intensity);
            Radius = Mathf.Max(0.1f, radius);
            CreatedAt = createdAt;
            ExpiresAt = createdAt + Mathf.Max(0.1f, lifetime);
            Faction = faction;
        }

        public float Age(float now) => Mathf.Max(0f, now - CreatedAt);

        /// <summary>Returns 1 for preferred-new samples and fades toward 0 at the age limit.</summary>
        public float EvaluateFreshness(float now, float maximumAge, float preferredAge, float falloff)
        {
            float age = Age(now);
            float ageLimit = maximumAge > 0f ? maximumAge : Mathf.Max(0.1f, ExpiresAt - CreatedAt);
            float preferred = Mathf.Clamp(preferredAge, 0f, ageLimit);
            if (age <= preferred) return 1f;
            float span = Mathf.Max(0.01f, ageLimit - preferred);
            float remaining = Mathf.Clamp01(1f - ((age - preferred) / span));
            return Mathf.Pow(remaining, Mathf.Max(0.1f, falloff));
        }

        public float EvaluateStrength(float now, float rainIntensity)
        {
            float lifetime = Mathf.Max(0.01f, ExpiresAt - CreatedAt);
            float remaining = Mathf.Clamp01((ExpiresAt - now) / lifetime);
            // A smooth decay gives trails a readable fading tail.
            float ageFactor = remaining * remaining;
            float rainFactor = 1f - Mathf.Clamp01(rainIntensity) * 0.75f;
            return BaseIntensity * ageFactor * rainFactor;
        }
    }
}
