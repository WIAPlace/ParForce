using System.Collections.Generic;
using UnityEngine;

namespace Game.AI.Perception.Tests
{
    /// <summary>Manual Play Mode load generator and snapshot helper. Uses existing scene managers and profiles.</summary>
    public sealed class AIPerceptionPerformanceTestRunner : MonoBehaviour
    {
        [SerializeField] private AIScentProfile scentProfile;
        [SerializeField, Min(1)] private int scentPointsToEmit = 1000;
        [SerializeField, Min(1)] private int soundEventsToEmit = 100;
        [SerializeField, Min(1f)] private float testRadius = 35f;
        [SerializeField] private bool distributePointsInVolume = true;
        private readonly List<AIScentTrailPoint> queryResults = new List<AIScentTrailPoint>(256);

        [ContextMenu("Performance Tests/Emit Scent Load")]
        public void EmitScentLoad()
        {
            var manager = AIPersistentScentManager.Instance;
            if (manager == null || scentProfile == null)
            {
                Debug.LogError("[Perception Performance] Assign a scent profile and add AIPersistentScentManager.", this);
                return;
            }
            float start = Time.realtimeSinceStartup;
            for (int i = 0; i < scentPointsToEmit; i++)
            {
                Vector3 offset = distributePointsInVolume ? Random.insideUnitSphere * testRadius : Random.insideUnitCircle * testRadius;
                manager.AddScentPoint(transform, scentProfile, transform.position + offset, 0);
            }
            float elapsed = (Time.realtimeSinceStartup - start) * 1000f;
            Debug.Log($"[Perception Performance] Emitted {scentPointsToEmit} scent points in {elapsed:F3}ms. Active points: {manager.ActivePointCount}.", this);
        }

        [ContextMenu("Performance Tests/Benchmark Local Scent Query")]
        public void BenchmarkScentQuery()
        {
            var manager = AIPersistentScentManager.Instance;
            if (manager == null) return;
            const int iterations = 100;
            float start = Time.realtimeSinceStartup;
            int totalResults = 0;
            for (int i = 0; i < iterations; i++)
            {
                Vector3 position = transform.position + Random.insideUnitSphere * testRadius;
                manager.Query(position, testRadius, queryResults);
                totalResults += queryResults.Count;
            }
            float elapsed = (Time.realtimeSinceStartup - start) * 1000f;
            Debug.Log($"[Perception Performance] {iterations} local scent queries: {elapsed:F3}ms total, {elapsed / iterations:F4}ms average, {totalResults} accepted point results. Candidates in last query: {manager.LastQueryCandidateCount}.", this);
        }

        [ContextMenu("Performance Tests/Emit Sound Burst")]
        public void EmitSoundBurst()
        {
            var manager = AIStimulusManager.Instance;
            if (manager == null) return;
            float start = Time.realtimeSinceStartup;
            for (int i = 0; i < soundEventsToEmit; i++)
                manager.EmitSound(transform, transform.position + Random.insideUnitSphere * testRadius * 0.25f, 1f, testRadius,0);
            float elapsed = (Time.realtimeSinceStartup - start) * 1000f;
            Debug.Log($"[Perception Performance] Dispatched {soundEventsToEmit} sound events in {elapsed:F3}ms. Last candidate count: {manager.LastCandidateCount}; last notified: {manager.LastDispatchReceiverCount}.", this);
        }

        [ContextMenu("Performance Tests/Log Full Snapshot")]
        public void LogSnapshot()
        {
            var monitor = FindFirstObjectByType<AIPerceptionPerformanceMonitor>();
            if (monitor == null) { Debug.LogWarning("Add AIPerceptionPerformanceMonitor to the scene.", this); return; }
            monitor.Capture();
            Debug.Log(monitor.FormatSnapshot(), monitor);
        }
    }
}
