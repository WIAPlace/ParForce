using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Owns persistent scent samples. Kept separate from AIStimulusManager's one-shot event dispatch.
    /// Place one in the authoritative world.
    /// </summary>
    [DefaultExecutionOrder(-85)]
    public sealed class AIPersistentScentManager : MonoBehaviour
    {
        public static AIPersistentScentManager Instance { get; private set; }

        [Header("Environment")]
        [SerializeField] private Vector3 windDirection = Vector3.zero;
        [SerializeField, Range(0f, 1f)] private float windStrength;
        [SerializeField, Range(0f, 1f)] private float rainIntensity;

        [Header("Debug")]
        [SerializeField] private bool debugEnabled = true;
        [SerializeField] private bool drawTrailPoints = true;
        [SerializeField] private bool drawWind = true;
        [Header("Performance")]
        [SerializeField, Min(1f)] private float spatialCellSize = 8f;

        private readonly List<AIScentTrailPoint> points = new List<AIScentTrailPoint>(256);
        private readonly List<AIScentTrailPoint> queryCandidates = new List<AIScentTrailPoint>(128);
        private ScentSpatialGrid spatialGrid;
        private readonly Dictionary<long, List<AIScentTrailPoint>> pointsBySourceProfile = new Dictionary<long, List<AIScentTrailPoint>>();
        public int LastQueryCandidateCount { get; private set; }
        public int TotalQueryCandidateCount { get; private set; }
        public float LastQueryMilliseconds { get; private set; }
        public int SpatialCellCount => spatialGrid != null ? spatialGrid.CellCount : 0;

        public IReadOnlyList<AIScentTrailPoint> Points => points;
        public int ActivePointCount => points.Count;
        public Vector3 WindDirection => windDirection.sqrMagnitude > 0.001f ? windDirection.normalized : Vector3.zero;
        public float WindStrength => windStrength;
        public float RainIntensity => rainIntensity;
        public bool DebugEnabled => debugEnabled;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError($"Multiple {nameof(AIPersistentScentManager)} instances found.", this);
                enabled = false;
                return;
            }
            Instance = this;
            spatialGrid = new ScentSpatialGrid(spatialCellSize);
        }

        public void AddScentPoint(Transform source, AIScentProfile profile, Vector3 position, int faction,
            float intensityMultiplier = 1f)
        {
            if (!isActiveAndEnabled || profile == null || profile.intensity <= 0f) return;

            int sourceId = source != null ? source.GetInstanceID() : 0;
            float intensity = Mathf.Clamp01(profile.intensity * Mathf.Max(0f, intensityMultiplier));
            if (intensity <= 0f) return;

            Vector3 displacedPosition = position;
            Vector3 wind = WindDirection;
            if (wind.sqrMagnitude > 0f)
                displacedPosition += wind * (windStrength * profile.windInfluence * 0.5f);

            var addedPoint = new AIScentTrailPoint(sourceId, source, profile, displacedPosition,
                intensity, profile.detectionRadius, Time.time, profile.trailLifetime,faction);
            points.Add(addedPoint);
            spatialGrid?.Add(addedPoint);

            long groupKey = GetSourceProfileKey(sourceId, profile);
            if (!pointsBySourceProfile.TryGetValue(groupKey, out List<AIScentTrailPoint> sourcePoints))
            {
                sourcePoints = new List<AIScentTrailPoint>(Mathf.Max(1, profile.maxTrailPoints));
                pointsBySourceProfile.Add(groupKey, sourcePoints);
            }
            sourcePoints.Add(addedPoint);
            int maxPoints = Mathf.Max(1, profile.maxTrailPoints);
            while (sourcePoints.Count > maxPoints)
                RemovePoint(sourcePoints[0]);
        }

        public void Query(Vector3 position, float range, List<AIScentTrailPoint> results, string scentIdFilter = null,
            float maximumAge = 0f, float preferredAge = 0f, float freshnessFalloff = 1f, float minimumFreshness = 0f)
        {
            if (results == null) return;
            results.Clear();
            float now = Time.time;
            if (spatialGrid == null) return;
            float queryStart = Time.realtimeSinceStartup;
            spatialGrid.Query(position, range, queryCandidates);
            LastQueryCandidateCount = queryCandidates.Count;
            TotalQueryCandidateCount += queryCandidates.Count;
            for (int i = 0; i < queryCandidates.Count; i++)
            {
                AIScentTrailPoint point = queryCandidates[i];
                if (point == null || point.Profile == null || point.ExpiresAt <= now) continue;
                if (!string.IsNullOrEmpty(scentIdFilter) && point.Profile.scentId != scentIdFilter) continue;
                if (maximumAge > 0f && point.Age(now) > maximumAge) continue;
                if (minimumFreshness > 0f && point.EvaluateFreshness(now, maximumAge, preferredAge, freshnessFalloff) < minimumFreshness) continue;
                float effectiveRange = Mathf.Min(range, point.Radius);
                if ((point.Position - position).sqrMagnitude <= effectiveRange * effectiveRange)
                    results.Add(point);
            }
            LastQueryMilliseconds = (Time.realtimeSinceStartup - queryStart) * 1000f;
        }

        public void ClearAllScentPoints() { points.Clear(); pointsBySourceProfile.Clear(); queryCandidates.Clear(); spatialGrid = new ScentSpatialGrid(spatialCellSize); }

        /// <summary>Samples the local scent field for one source, used to estimate trail gradient.</summary>
        public float SampleFieldStrength(Vector3 position, int sourceId, float maxRange,
            float maximumAge = 0f, float preferredAge = 0f, float freshnessFalloff = 1f,
            float freshnessPriority = 0f, float minimumFreshness = 0f)
        {
            float total = 0f;
            float now = Time.time;
            if (spatialGrid == null) return 0f;
            float queryStart = Time.realtimeSinceStartup;
            spatialGrid.Query(position, maxRange, queryCandidates);
            LastQueryCandidateCount = queryCandidates.Count;
            TotalQueryCandidateCount += queryCandidates.Count;
            for (int i = 0; i < queryCandidates.Count; i++)
            {
                AIScentTrailPoint point = queryCandidates[i];
                if (point == null || point.Profile == null || point.SourceId != sourceId || point.ExpiresAt <= now)
                    continue;
                if (maximumAge > 0f && point.Age(now) > maximumAge) continue;
                float freshness = point.EvaluateFreshness(now, maximumAge, preferredAge, freshnessFalloff);
                if (minimumFreshness > 0f && freshness < minimumFreshness) continue;

                float distance = Vector3.Distance(position, point.Position);
                if (distance > Mathf.Min(maxRange, point.Radius)) continue;
                float distanceFalloff = 1f - Mathf.Clamp01(distance / Mathf.Max(0.1f, point.Radius));
                Vector3 wind = WindDirection;
                float downwind = wind.sqrMagnitude > 0f
                    ? Mathf.Max(0f, Vector3.Dot((position - point.Position).normalized, wind))
                    : 0f;
                float windFactor = 1f + downwind * windStrength * point.Profile.windInfluence;
                float freshnessWeight = Mathf.Lerp(1f, freshness, Mathf.Clamp01(freshnessPriority));
                total += point.EvaluateStrength(now, rainIntensity) * freshnessWeight * distanceFalloff * windFactor;
            }
            LastQueryMilliseconds = (Time.realtimeSinceStartup - queryStart) * 1000f;
            return Mathf.Clamp01(total);
        }

        public float SampleStrength(AIScentTrailPoint point, Vector3 listenerPosition)
        {
            if (point == null) return 0f;
            Vector3 wind = WindDirection;
            float downwind = wind.sqrMagnitude > 0f
                ? Mathf.Max(0f, Vector3.Dot((listenerPosition - point.Position).normalized, wind))
                : 0f;
            float windFactor = 1f + downwind * windStrength * (point.Profile != null ? point.Profile.windInfluence : 0f);
            return point.EvaluateStrength(Time.time, rainIntensity) * windFactor;
        }

        public void SetEnvironment(Vector3 newWindDirection, float newWindStrength, float newRainIntensity)
        {
            windDirection = newWindDirection.sqrMagnitude > 0.001f ? newWindDirection.normalized : Vector3.zero;
            windStrength = Mathf.Clamp01(newWindStrength);
            rainIntensity = Mathf.Clamp01(newRainIntensity);
        }

        private void Update()
        {
            for (int i = points.Count - 1; i >= 0; i--)
                if (points[i] == null || points[i].ExpiresAt <= Time.time || points[i].Profile == null)
                {
                    if (points[i] != null) RemovePoint(points[i], false);
                    points.RemoveAt(i);
                }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!debugEnabled || !drawTrailPoints ||
                (AIPerceptionDebugSettings.Instance != null && !AIPerceptionDebugSettings.Instance.DebugEnabled)) return;

            for (int i = 0; i < points.Count; i++)
            {
                AIScentTrailPoint point = points[i];
                if (point == null) continue;
                float strength = point.EvaluateStrength(Time.time, rainIntensity);
                Gizmos.color = new Color(0.25f, 0.85f, 0.35f, Mathf.Clamp01(strength));
                Gizmos.DrawSphere(point.Position, 0.08f + strength * 0.12f);
                Gizmos.DrawWireSphere(point.Position, point.Radius * 0.12f);
            }

            if (drawWind && WindDirection.sqrMagnitude > 0f)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawRay(transform.position, WindDirection * (2f + windStrength * 4f));
            }
        }
#endif

        private static long GetSourceProfileKey(int sourceId, AIScentProfile profile)
        {
            unchecked { return ((long)sourceId << 32) ^ (uint)(profile != null ? profile.GetInstanceID() : 0); }
        }

        private void RemovePoint(AIScentTrailPoint point, bool removeFromMasterList = true)
        {
            if (point == null) return;
            spatialGrid?.Remove(point);
            if (removeFromMasterList) points.Remove(point);
            long key = GetSourceProfileKey(point.SourceId, point.Profile);
            if (pointsBySourceProfile.TryGetValue(key, out List<AIScentTrailPoint> group))
            {
                group.Remove(point);
                if (group.Count == 0) pointsBySourceProfile.Remove(key);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            points.Clear(); queryCandidates.Clear(); pointsBySourceProfile.Clear(); spatialGrid = null;
        }
    }
}
