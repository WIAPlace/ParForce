using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Polling sensor that samples persistent scent trails and reports the strongest source.</summary>
    [DisallowMultipleComponent]
    public sealed class AISmellSensor : AIPerceptionSensorBase, IPerceptionObservationSource
    {
        [SerializeField] private Transform nosePoint;
        [SerializeField] private bool debugEnabled = true;

        private static readonly Vector3[] GradientDirections =
        {
            Vector3.forward, Vector3.back, Vector3.right, Vector3.left, Vector3.up, Vector3.down
        };

        private readonly List<AIScentTrailPoint> nearbyPoints = new List<AIScentTrailPoint>(64);
        private SmellSensorConfig config;
        private AIScentTrailPoint strongestPoint;
        private float strongestConfidence;
        private Vector3 strongestDirection;
        private int samplesProcessed;
        private int acceptedSamples;

        public event System.Action<PerceptionObservation> ObservationProduced;
        public AIScentTrailPoint StrongestPoint => strongestPoint;
        public float StrongestConfidence => strongestConfidence;
        public float StrongestFreshness { get; private set; }
        public float StrongestAge { get; private set; }
        public Vector3 StrongestDirection => strongestDirection;
        public int SamplesProcessed => samplesProcessed;
        public int AcceptedSamples => acceptedSamples;
        public SmellSensorConfig Config => config;

        protected override void OnSensorInitialize()
        {
            config = Configuration as SmellSensorConfig;
            if (config == null)
                Debug.LogError($"[{nameof(AISmellSensor)}] Assign a {nameof(SmellSensorConfig)} to the sensor configuration on '{name}'.", this);
        }

        protected override void OnPerformDetection()
        {
            if (config == null) return;
            AIPersistentScentManager manager = AIPersistentScentManager.Instance;
            if (manager == null) return;

            Vector3 origin = nosePoint != null ? nosePoint.position : transform.position;
            manager.Query(origin, config.smellRange, nearbyPoints, config.scentIdFilter,
                config.maximumScentAge, config.preferredScentAge, config.freshnessFalloff, config.minimumFreshness);

            // remove the closest one if there are others.
            //TryRemoveClosestPoint();

            samplesProcessed += nearbyPoints.Count;

            strongestPoint = null;
            strongestConfidence = 0f;
            strongestDirection = Vector3.zero;
            StrongestFreshness = 0f;
            StrongestAge = 0f;

            for (int i = 0; i < nearbyPoints.Count; i++)
            {
                AIScentTrailPoint point = nearbyPoints[i];
                if (Owner != null && Owner.SuppressionManager != null &&
                    Owner.SuppressionManager.IsTargetSuppressed(PerceptionType.Smell, point.Source, point.SourceId))
                    continue;

                float age = point.Age(Time.time);
                float freshness = point.EvaluateFreshness(Time.time, config.maximumScentAge,
                    config.preferredScentAge, config.freshnessFalloff);
                if (config.minimumFreshness > 0f && freshness < config.minimumFreshness) continue;
                float distance = (origin - point.Position).magnitude;
                float effectiveRange = Mathf.Min(config.smellRange, point.Radius);
                float distance01 = Mathf.Clamp01(distance / Mathf.Max(0.1f, effectiveRange));
                float falloff = config.distanceFalloff != null
                    ? Mathf.Clamp01(config.distanceFalloff.Evaluate(distance01))
                    : 1f - distance01;
                float freshnessWeight = Mathf.Lerp(1f, freshness, config.freshnessPriority);
                float confidence = Mathf.Clamp01(manager.SampleStrength(point, origin) * falloff * config.sensitivity * freshnessWeight);

                if (confidence < config.minimumConfidence) continue;

                bool selectCandidate;
                if (config.sampleSelectionMode == ScentSampleSelectionMode.Freshest)
                {
                    // Freshness is the primary ordering key. Confidence only breaks an exact-age tie.
                    // This prevents a nearby, older trail segment from winning just because it is stronger.
                    selectCandidate = strongestPoint == null ||
                                      point.CreatedAt > strongestPoint.CreatedAt ||
                                      (Mathf.Approximately(point.CreatedAt, strongestPoint.CreatedAt) &&
                                       confidence > strongestConfidence);
                }
                else
                {
                    selectCandidate = confidence > strongestConfidence;
                }

                if (selectCandidate)
                {
                    strongestConfidence = confidence;
                    strongestPoint = point;
                    StrongestFreshness = freshness;
                    StrongestAge = age;
                }
            }

            if (strongestPoint == null || strongestConfidence < config.minimumConfidence)
            {
                DrawDebug(origin, Vector3.zero, false);
                return;
            }

            acceptedSamples++;
            if (config.sampleSelectionMode == ScentSampleSelectionMode.Freshest)
            {
                Vector3 toNewestSample = strongestPoint.Position - origin;
                strongestDirection = toNewestSample.sqrMagnitude > 0.0001f
                    ? toNewestSample.normalized
                    : CalculateTrailDirection(origin, strongestPoint, config.gradientProbeDistance);
            }
            else
            {
                strongestDirection = CalculateTrailDirection(origin, strongestPoint, config.gradientProbeDistance);
            }

            var observation = new PerceptionObservation(
                PerceptionType.Smell,
                strongestPoint.SourceId,
                strongestPoint.Source,
                strongestPoint.Position,
                strongestConfidence,
                Time.time,
                true,
                strongestPoint.Faction);
                
            ObservationProduced?.Invoke(observation);
            DrawDebug(origin, strongestPoint.Position, true);
        }

        private Vector3 CalculateTrailDirection(Vector3 origin, AIScentTrailPoint strongest, float probeDistance)
        {
            Vector3 toSample = strongest.Position - origin;
            if (toSample.sqrMagnitude < 0.0001f) return Vector3.zero;

            AIPersistentScentManager manager = AIPersistentScentManager.Instance;
            if (manager == null) return toSample.normalized;

            // Probe six nearby positions and follow the direction where this source's scent field
            // becomes stronger. Fall back to the strongest known trail sample if the gradient is flat.
            float bestStrength = manager.SampleFieldStrength(origin, strongest.SourceId, config.smellRange,
                config.maximumScentAge, config.preferredScentAge, config.freshnessFalloff, config.freshnessPriority,
                config.minimumFreshness);
            Vector3 bestDirection = Vector3.zero;
            for (int i = 0; i < GradientDirections.Length; i++)
            {
                float sample = manager.SampleFieldStrength(
                    origin + GradientDirections[i] * Mathf.Max(0.1f, probeDistance), strongest.SourceId, config.smellRange,
                    config.maximumScentAge, config.preferredScentAge, config.freshnessFalloff, config.freshnessPriority,
                    config.minimumFreshness);
                if (sample > bestStrength + 0.001f)
                {
                    bestStrength = sample;
                    bestDirection = GradientDirections[i];
                }
            }

            if (bestDirection.sqrMagnitude < 0.001f) bestDirection = toSample.normalized;
            Vector3 wind = manager.WindDirection;
            float windWeight = manager.WindStrength * 0.1f;
            Vector3 result = Vector3.Lerp(bestDirection, -wind, windWeight);
            return result.sqrMagnitude > 0.0001f ? result.normalized : bestDirection;
        }

        private void DrawDebug(Vector3 origin, Vector3 position, bool detected)
        {
#if UNITY_EDITOR
            if (!debugEnabled || config == null || !config.drawDebug || !config.drawDetectedScent ||
                (AIPerceptionDebugSettings.Instance != null && !AIPerceptionDebugSettings.Instance.DebugEnabled)) return;
            if (detected) Debug.DrawLine(origin, position, Color.green, UpdateInterval);
#endif
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!debugEnabled || config == null || !config.drawDebug || !config.drawSmellRange ||
                (AIPerceptionDebugSettings.Instance != null && !AIPerceptionDebugSettings.Instance.DebugEnabled)) return;

            Vector3 origin = nosePoint != null ? nosePoint.position : transform.position;
            Gizmos.color = new Color(0.25f, 0.9f, 0.35f, 0.8f);
            Gizmos.DrawWireSphere(origin, config.smellRange);
            if (Application.isPlaying && strongestPoint != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(origin, strongestPoint.Position);
                Gizmos.DrawSphere(strongestPoint.Position, 0.18f);
                if (strongestDirection.sqrMagnitude > 0.001f)
                    Gizmos.DrawRay(origin, strongestDirection * config.gradientProbeDistance);
            }
        }
#endif

        protected override void OnSensorEnabledChanged(bool enabled)
        {
            if (!enabled)
            {
                strongestPoint = null;
                strongestConfidence = 0f;
                StrongestFreshness = 0f;
                StrongestAge = 0f;
                strongestDirection = Vector3.zero;
            }
        }

        protected override void OnSensorShutdown()
        {
            nearbyPoints.Clear();
            strongestPoint = null;
        }

        // remove the closest point
        private void TryRemoveClosestPoint()
        {
            // if there is only one return
            if(nearbyPoints.Count<2) return;

            AIScentTrailPoint closestPoint = null;
            float nearestDistance = 1000;
            Vector3 origin = nosePoint != null ? nosePoint.position : transform.position;

            foreach(AIScentTrailPoint point in nearbyPoints)
            {
                float distance = (origin - point.Position).magnitude;  
                if(distance < nearestDistance)
                {
                    nearestDistance = distance;
                    closestPoint = point;
                }
            }
            nearbyPoints.Remove(closestPoint);
        }
    }
}
