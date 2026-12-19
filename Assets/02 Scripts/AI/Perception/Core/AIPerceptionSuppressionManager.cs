using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>
    /// Coordinates target-specific cross-sensor suppression. Sight is the authoritative
    /// observation for suppression; other senses continue operating for all other targets.
    /// Add beside AIPerceptionController.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionSuppressionManager : MonoBehaviour
    {
        [Header("Rules")]
        [SerializeField] private bool suppressSmellWhenVisible = true;
        [SerializeField] private bool suppressHearingWhenVisible = false;
        [Min(0f)]
        [SerializeField] private float resumeDelay = 0.75f;

        [Header("Debug")]
        [SerializeField] private bool debugEnabled = true;
        [SerializeField] private bool drawSuppressionLines = true;

        private readonly Dictionary<int, float> lastSightedByTarget = new Dictionary<int, float>();
        private readonly List<int> staleKeys = new List<int>();
        private AIPerceptionController owner;
        private AISightSensor sightSensor;
        private bool initialized;

        public bool SuppressSmellWhenVisible => suppressSmellWhenVisible;
        public bool SuppressHearingWhenVisible => suppressHearingWhenVisible;
        public float ResumeDelay => resumeDelay;
        public int SuppressedTargetCount
        {
            get
            {
                int count = 0;
                foreach (KeyValuePair<int, float> pair in lastSightedByTarget)
                    if (Time.time - pair.Value <= resumeDelay) count++;
                return count;
            }
        }

        public void Initialize(AIPerceptionController perceptionOwner)
        {
            if (initialized) return;
            owner = perceptionOwner;
            sightSensor = owner != null ? owner.GetComponent<AISightSensor>() : null;
            lastSightedByTarget.Clear();
            initialized = true;

            if (sightSensor == null)
                Debug.LogWarning($"[{nameof(AIPerceptionSuppressionManager)}] No {nameof(AISightSensor)} found beside '{name}'. Suppression will remain inactive until one is added.", this);
        }

        private void Update()
        {
            if (!initialized || !isActiveAndEnabled || sightSensor == null || !sightSensor.IsInitialized || !sightSensor.IsEnabled)
                return;

            IReadOnlyList<SightDetectionDebugInfo> visible = sightSensor.DetectedResults;
            float now = Time.time;
            for (int i = 0; i < visible.Count; i++)
            {
                SightDetectionDebugInfo result = visible[i];
                if (!result.IsDetected || result.Target == null) continue;

                int key = ResolveTargetKey(result.Target.transform, result.Target.GetInstanceID());
                if (key == 0) continue;

                lastSightedByTarget[key] = now;
#if UNITY_EDITOR
                if (debugEnabled && drawSuppressionLines &&
                    (AIPerceptionDebugSettings.Instance == null || AIPerceptionDebugSettings.Instance.DebugEnabled))
                {
                    Debug.DrawLine(transform.position, result.Position, new Color(0.2f, 0.85f, 1f, 0.9f), 0.12f);
                }
#endif
            }

            // Prune expired entries so this stays bounded even in long-running sessions.
            staleKeys.Clear();
            foreach (KeyValuePair<int, float> pair in lastSightedByTarget)
                if (now - pair.Value > Mathf.Max(2f, resumeDelay + 1f))
                    staleKeys.Add(pair.Key);
            for (int i = 0; i < staleKeys.Count; i++)
                lastSightedByTarget.Remove(staleKeys[i]);
        }

        /// <summary>Returns true when this target is currently suppressed for the requesting sense.</summary>
        public bool IsTargetSuppressed(PerceptionType requestingSense, Transform source, int sourceId)
        {
            if (!initialized || !isActiveAndEnabled) return false;
            if (requestingSense == PerceptionType.Smell && !suppressSmellWhenVisible) return false;
            if (requestingSense == PerceptionType.Hearing && !suppressHearingWhenVisible) return false;
            if (requestingSense != PerceptionType.Smell && requestingSense != PerceptionType.Hearing) return false;

            int key = ResolveTargetKey(source, sourceId);
            if (key == 0 || !lastSightedByTarget.TryGetValue(key, out float lastSeen)) return false;
            return Time.time - lastSeen <= resumeDelay;
        }

        private int ResolveTargetKey(Transform source, int sourceId)
        {
            if (source != null)
            {
                AIPerceptionTarget target = AIPerceptionManager.Instance != null
                    ? AIPerceptionManager.Instance.GetTarget(source.gameObject)
                    : source.GetComponentInParent<AIPerceptionTarget>();

                if (target != null) return target.GetInstanceID();
                return source.GetInstanceID();
            }
            return sourceId;
        }

        public void ClearSuppression()
        {
            lastSightedByTarget.Clear();
        }

        public void Shutdown()
        {
            lastSightedByTarget.Clear();
            staleKeys.Clear();
            sightSensor = null;
            owner = null;
            initialized = false;
        }

    }
}
