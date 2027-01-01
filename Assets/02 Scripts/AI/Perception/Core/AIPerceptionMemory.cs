using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Stores what this AI has perceived independently from sensors, GOAP and networking.
    /// Add beside AIPerceptionController on the same GameObject.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionMemory : MonoBehaviour
    {
        [SerializeField] private PerceptionMemorySettings settings;
        [SerializeField] private bool debugEnabled = true;
        [SerializeField] private bool drawLastKnownPositions = true;

        private readonly Dictionary<int, PerceptionMemoryRecord> recordsByKey =
            new Dictionary<int, PerceptionMemoryRecord>();
        private readonly List<PerceptionMemoryRecord> records = new List<PerceptionMemoryRecord>(); // short term memory.
        private readonly List<LongTermMemoryRecord> longTermRecords = new List<LongTermMemoryRecord>(); // long term, these dont expire
        private readonly List<IPerceptionObservationSource> observationSources =
            new List<IPerceptionObservationSource>();
        private bool initialized;

        public PerceptionMemorySettings Settings => settings;
        public IReadOnlyList<PerceptionMemoryRecord> Records => records;
        public IReadOnlyList<LongTermMemoryRecord> LongTermRecords => longTermRecords; 
        public int TrackedTargetCount => records.Count;
        public int CurrentlyDetectedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < records.Count; i++)
                    if (records[i].CurrentlyDetected) count++;
                return count;
            }
        }
        public bool IsInitialized => initialized;

        public void Initialize(AIPerceptionController perceptionOwner, MonoBehaviour[] components)
        {
            if (initialized) return;
            recordsByKey.Clear();
            records.Clear();
            observationSources.Clear();

            if (settings == null)
                Debug.LogWarning($"[{nameof(AIPerceptionMemory)}] No memory settings assigned on '{name}'. Using built-in defaults.", this);

            if (components != null)
            {
                for (int i = 0; i < components.Length; i++)
                {
                    if (components[i] is IPerceptionObservationSource source)
                    {
                        source.ObservationProduced += HandleObservation;
                        observationSources.Add(source);
                    }
                }
            }
            initialized = true;
        }

        public bool TryGetRecord(Transform source, out PerceptionMemoryRecord record)
        {
            int key = source != null ? source.GetInstanceID() : 0;
            return recordsByKey.TryGetValue(key, out record);
        }

        public bool TryGetRecord(int sourceId, out PerceptionMemoryRecord record)
        {
            if (recordsByKey.TryGetValue(sourceId, out record)) return true;
            for (int i = 0; i < records.Count; i++)
            {
                Transform source = records[i].Source;
                if (source != null && source.GetInstanceID() == sourceId)
                {
                    record = records[i];
                    return true;
                }
            }
            record = null;
            return false;
        }

        private void HandleObservation(PerceptionObservation observation)
        {
            if (!initialized || !isActiveAndEnabled || observation.Confidence <= 0f || observation.Source.gameObject == gameObject)
                return;

            if (observation.Source != null)
            {
                //AIPerceptionTarget perceptionTarget = observation.Source.GetComponentInParent<AIPerceptionTarget>();
                AIPerceptionTarget perceptionTarget = AIPerceptionManager.Instance.GetTarget(observation.Source.gameObject);
                if (perceptionTarget != null)
                {
                    // Normalize child emitters/colliders to the target root so sight and hearing correlate.
                    observation.Source = perceptionTarget.transform;
                    observation.SourceId = perceptionTarget.GetInstanceID();
                }
            }

            int key = observation.Source != null ? observation.Source.GetInstanceID() : observation.SourceId;
            if (key == 0) return;

            PerceptionMemorySettings activeSettings = GetSettings();
            float suspicionGain = observation.Confidence >= activeSettings.minimumSuspicionConfidence
                ? observation.Confidence * activeSettings.suspicionGainMultiplier
                : 0f;

            if (!recordsByKey.TryGetValue(key, out PerceptionMemoryRecord record))
            {
                if (!EnforceCapacity(activeSettings.maximumRememberedTargets, observation.Confidence)) return;
                record = new PerceptionMemoryRecord();
                record.Initialize(key, observation);
                recordsByKey.Add(key, record);
                records.Add(record);
            }

            record.Apply(observation, suspicionGain);
            record.SetInitialAwareness(activeSettings);
        }


        private bool EnforceCapacity(int maximum, float incomingConfidence)
        {
            maximum = Mathf.Max(1, maximum);
            if (records.Count < maximum) return true;
            int weakestIndex = -1;
            float weakestScore = float.MaxValue;
            for (int i = 0; i < records.Count; i++)
            {
                PerceptionMemoryRecord candidate = records[i];
                float score = candidate.Confidence * 0.45f + candidate.Suspicion * 0.35f +
                    ((int)candidate.Awareness / 4f) * 0.2f - Mathf.Clamp01(candidate.Age / Mathf.Max(0.1f, GetSettings().memoryDuration)) * 0.15f;
                if (score < weakestScore) { weakestScore = score; weakestIndex = i; }
            }
            if (weakestIndex < 0) return false;
            PerceptionMemoryRecord weakest = records[weakestIndex];
            float incomingScore = incomingConfidence * 0.8f;
            if (incomingScore < weakestScore) return false;
            recordsByKey.Remove(weakest.SourceKey);
            records.RemoveAt(weakestIndex);
            return true;
        }

        private void Update()
        {
            if (!initialized) return;

            PerceptionMemorySettings activeSettings = GetSettings();
            float now = Time.time;
            float deltaTime = Time.deltaTime;

            for (int i = records.Count - 1; i >= 0; i--)
            {
                PerceptionMemoryRecord record = records[i];
                record.Tick(now, deltaTime, activeSettings);

                // Update for if a target is currently beeing observed or not.
                if(record.LatestPerceptionType == PerceptionType.Sight)
                {
                    AIPerceptionTarget perTarget = AIPerceptionManager.Instance.GetTarget(record.Source.gameObject);

                    if(record.CurrentlyDetected)perTarget.AddObserver(transform);
                    else perTarget.RemoveObserver(transform);
                }

                if (record.Age > activeSettings.memoryDuration)
                {
                    recordsByKey.Remove(record.SourceKey);
                    records.RemoveAt(i);
                }
            }
        }

        private PerceptionMemorySettings GetSettings()
        {
            if (settings != null) return settings;
            return RuntimeDefaults.Instance;
        }

        private static class RuntimeDefaults
        {
            private static PerceptionMemorySettings instance;
            public static PerceptionMemorySettings Instance
            {
                get
                {
                    if (instance == null)
                    {
                        instance = ScriptableObject.CreateInstance<PerceptionMemorySettings>();
                        instance.hideFlags = HideFlags.HideAndDontSave;
                    }
                    return instance;
                }
            }
        }

#if UNITY_EDITOR
        public void DebugInjectObservation(PerceptionObservation observation)
        {
            if (!initialized)
            {
                Debug.LogWarning("Initialize the AIPerceptionController before running memory tests.", this);
                return;
            }
            HandleObservation(observation);
        }
#endif

        public void ClearMemory()
        {
            recordsByKey.Clear();
            records.Clear();
        }

        public void Shutdown()
        {
            for (int i = 0; i < observationSources.Count; i++)
                observationSources[i].ObservationProduced -= HandleObservation;
            observationSources.Clear();
            ClearMemory();
            initialized = false;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            PerceptionMemorySettings activeSettings = settings;
            if (!debugEnabled || !drawLastKnownPositions || activeSettings == null ||
                !activeSettings.drawMemoryGizmos || !activeSettings.drawLastKnownPosition ||
                (AIPerceptionDebugSettings.Instance != null && !AIPerceptionDebugSettings.Instance.DebugEnabled))
                return;

            for (int i = 0; i < records.Count; i++)
            {
                PerceptionMemoryRecord record = records[i];
                Gizmos.color = GetAwarenessColor(record.Awareness, record.CurrentlyDetected);
                Gizmos.DrawWireSphere(record.LastKnownPosition, activeSettings.gizmoRadius);
                Gizmos.DrawLine(transform.position, record.LastKnownPosition);
            }
        }

        private static Color GetAwarenessColor(PerceptionAwarenessState state, bool detected)
        {
            if (detected) return Color.green;
            switch (state)
            {
                case PerceptionAwarenessState.Suspicious: return Color.yellow;
                case PerceptionAwarenessState.Investigating: return new Color(1f, 0.55f, 0f);
                case PerceptionAwarenessState.Alerted: return new Color(1f, 0.25f, 0f);
                case PerceptionAwarenessState.CombatReady: return Color.red;
                default: return Color.gray;
            }
        }
#endif
    }
}
