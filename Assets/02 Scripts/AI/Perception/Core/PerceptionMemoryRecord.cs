using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Runtime memory for one perceived source. Not a Unity asset or network payload.</summary>
    [Serializable]
    public sealed class PerceptionMemoryRecord
    {
        [SerializeField] private int sourceKey;
        [SerializeField] private string displayName;
        [SerializeField] private int faction; // Show the General Identity of the sourse
        [SerializeField] private Transform source;
        [SerializeField] private Vector3 lastKnownPosition;
        [SerializeField] private float lastDetectedTime;
        [SerializeField, Range(0f, 1f)] private float confidence;
        [SerializeField, Range(0f, 1f)] private float suspicion;
        [SerializeField] private PerceptionType latestPerceptionType;
        [SerializeField] private PerceptionAwarenessState awareness;
        [SerializeField] private bool currentlyDetected;
        [SerializeField] private int distinctSensorCount;

        [NonSerialized] private Dictionary<PerceptionType, float> sensorLastObserved;

        public int SourceKey => sourceKey;
        public string DisplayName => source != null ? source.name : displayName;
        public int Faction => faction;
        public Transform Source => source;
        public Vector3 LastKnownPosition => lastKnownPosition;
        public float LastDetectedTime => lastDetectedTime;
        public float Confidence => confidence;
        public float Suspicion => suspicion;
        public PerceptionType LatestPerceptionType => latestPerceptionType;
        public PerceptionAwarenessState Awareness => awareness;
        public bool CurrentlyDetected => currentlyDetected;
        public int DistinctSensorCount => distinctSensorCount;
        public float Age => Mathf.Max(0f, Time.time - lastDetectedTime);

        internal void Initialize(int key, PerceptionObservation observation)
        {
            sourceKey = key;
            sensorLastObserved = new Dictionary<PerceptionType, float>();
            Apply(observation, 0f);
        }

        internal void Apply(PerceptionObservation observation, float suspicionGain)
        {
            if (sensorLastObserved == null)
                sensorLastObserved = new Dictionary<PerceptionType, float>();

            if (observation.Source != null)
            {
                source = observation.Source;
                displayName = observation.Source.name;
            }
            lastKnownPosition = observation.Position;
            lastDetectedTime = observation.Timestamp;
            confidence = Mathf.Max(confidence, observation.Confidence);
            latestPerceptionType = observation.Type;
            suspicion = Mathf.Clamp01(suspicion + suspicionGain);
            sensorLastObserved[observation.Type] = observation.Timestamp;
            distinctSensorCount = sensorLastObserved.Count;
            currentlyDetected = observation.IsCurrentlyDetected;
            faction = observation.Faction;
        }

        internal void Tick(float now, float deltaTime, PerceptionMemorySettings settings)
        {
            if (sensorLastObserved == null)
                sensorLastObserved = new Dictionary<PerceptionType, float>();

            bool active = false;
            foreach (KeyValuePair<PerceptionType, float> pair in sensorLastObserved)
            {
                if (now - pair.Value <= settings.currentDetectionGracePeriod)
                {
                    active = true;
                    break;
                }
            }
            currentlyDetected = active;

            confidence = Mathf.Clamp01(confidence - settings.confidenceDecayPerSecond * deltaTime);
            suspicion = Mathf.Clamp01(suspicion - settings.suspicionDecayPerSecond * deltaTime);
            awareness = ResolveAwareness(confidence, suspicion, settings);
        }

        internal void SetInitialAwareness(PerceptionMemorySettings settings)
        {
            awareness = ResolveAwareness(confidence, suspicion, settings);
        }

        private static PerceptionAwarenessState ResolveAwareness(
            float confidence, float suspicion, PerceptionMemorySettings settings)
        {
            float score = Mathf.Max(confidence, suspicion);
            if (score >= settings.combatReadyThreshold) return PerceptionAwarenessState.CombatReady;
            if (score >= settings.alertedThreshold) return PerceptionAwarenessState.Alerted;
            if (score >= settings.investigatingThreshold) return PerceptionAwarenessState.Investigating;
            if (score >= settings.suspiciousThreshold) return PerceptionAwarenessState.Suspicious;
            return PerceptionAwarenessState.Unaware;
        }
    }
}
