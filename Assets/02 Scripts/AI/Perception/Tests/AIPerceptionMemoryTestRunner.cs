#if UNITY_EDITOR
using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Editor context-menu tests for memory creation, correlation, decay and expiry.</summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionMemoryTestRunner : MonoBehaviour
    {
        [SerializeField] private AIPerceptionMemory memory;
        [SerializeField] private Transform testTarget;
        [SerializeField, Min(0.01f)] private float testConfidence = 0.8f;

        private void Reset()
        {
            memory = GetComponent<AIPerceptionMemory>();
        }

        [ContextMenu("Memory Tests/Run Observation And Correlation Test")]
        public void RunObservationAndCorrelationTest()
        {
            if (!TryPrepare()) return;
            memory.ClearMemory();
            Transform source = testTarget != null ? testTarget : transform;
            int id = source.GetInstanceID();
            Inject(source, id, PerceptionType.Sight, testConfidence);
            Inject(source, id, PerceptionType.Hearing, testConfidence * 0.6f);

            bool passed = memory.TrackedTargetCount == 1 &&
                          memory.Records[0].DistinctSensorCount == 2 &&
                          memory.Records[0].CurrentlyDetected;
            Debug.Log($"[Perception Memory Test] Multi-sensor correlation: {(passed ? "PASS" : "FAIL")} " +
                      $"(records={memory.TrackedTargetCount}, sensor types=" +
                      $"{(memory.TrackedTargetCount > 0 ? memory.Records[0].DistinctSensorCount : 0)}).", this);
        }

        [ContextMenu("Memory Tests/Inject Sight Observation")]
        public void InjectSightObservation()
        {
            if (!TryPrepare()) return;
            Transform source = testTarget != null ? testTarget : transform;
            Inject(source, source.GetInstanceID(), PerceptionType.Sight, testConfidence);
            Debug.Log($"[Perception Memory Test] Injected sight observation for '{source.name}'.", this);
        }

        [ContextMenu("Memory Tests/Log Current Memory")]
        public void LogCurrentMemory()
        {
            if (!TryPrepare()) return;
            Debug.Log($"[Perception Memory] {memory.TrackedTargetCount} tracked, " +
                      $"{memory.CurrentlyDetectedCount} currently detected.", this);
            for (int i = 0; i < memory.Records.Count; i++)
            {
                PerceptionMemoryRecord record = memory.Records[i];
                Debug.Log($"  {record.DisplayName}: awareness={record.Awareness}, " +
                          $"confidence={record.Confidence:F2}, suspicion={record.Suspicion:F2}, " +
                          $"age={record.Age:F2}s, lastKnown={record.LastKnownPosition}, " +
                          $"sensorTypes={record.DistinctSensorCount}, current={record.CurrentlyDetected}", this);
            }
        }

        [ContextMenu("Memory Tests/Clear Memory")]
        public void ClearMemory()
        {
            if (!TryPrepare()) return;
            memory.ClearMemory();
            Debug.Log("[Perception Memory Test] Memory cleared.", this);
        }

        private bool TryPrepare()
        {
            if (memory == null) memory = GetComponent<AIPerceptionMemory>();
            if (memory == null)
            {
                Debug.LogError("No AIPerceptionMemory found on this GameObject.", this);
                return false;
            }
            if (!Application.isPlaying || !memory.IsInitialized)
            {
                Debug.LogWarning("Enter Play Mode and ensure AIPerceptionController initialized before running tests.", this);
                return false;
            }
            return true;
        }

        private void Inject(Transform source, int sourceId, PerceptionType type, float confidence)
        {
            var observation = new PerceptionObservation(
                type, sourceId, source,
                testTarget != null ? testTarget.position : transform.position + transform.forward * 3f,
                confidence, Time.time, true,0);
            memory.DebugInjectObservation(observation);
        }
    }
}

#endif
