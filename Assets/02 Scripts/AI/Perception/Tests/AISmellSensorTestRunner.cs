using UnityEngine;

namespace Game.AI.Perception.Tests
{
    /// <summary>Manual Play Mode tests for scent emission, trail accumulation and environment changes.</summary>
    public sealed class AISmellSensorTestRunner : MonoBehaviour
    {
        [SerializeField] private AIScentProfile testProfile;
        [SerializeField] private Transform emissionPoint;
        [SerializeField, Range(0f, 2f)] private float intensityMultiplier = 1f;
        [SerializeField] private Vector3 testWindDirection = Vector3.right;
        [SerializeField, Range(0f, 1f)] private float testWindStrength;
        [SerializeField, Range(0f, 1f)] private float testRainIntensity;

        [ContextMenu("Emit Test Scent Point")]
        public void EmitTestScent()
        {
            AIPersistentScentManager manager = AIPersistentScentManager.Instance;
            if (manager == null || testProfile == null)
            {
                Debug.LogError("[Smell Test] Assign a scent profile and add AIPersistentScentManager to the scene.", this);
                return;
            }
            Vector3 position = emissionPoint != null ? emissionPoint.position : transform.position;
            manager.AddScentPoint(transform, testProfile, position, 0,intensityMultiplier);
            Debug.Log($"[Smell Test] Added '{testProfile.scentId}' scent point at {position}. Active points: {manager.ActivePointCount}.", this);
        }

        [ContextMenu("Apply Test Wind and Rain")]
        public void ApplyTestEnvironment()
        {
            AIPersistentScentManager manager = AIPersistentScentManager.Instance;
            if (manager == null) return;
            manager.SetEnvironment(testWindDirection, testWindStrength, testRainIntensity);
            Debug.Log($"[Smell Test] Environment updated. Wind: {testWindDirection.normalized} ({testWindStrength:F2}), rain: {testRainIntensity:F2}.", this);
        }

        [ContextMenu("Log Smell Sensor Setup")]
        public void LogSetup()
        {
            AISmellSensor[] sensors = FindObjectsByType<AISmellSensor>(FindObjectsSortMode.None);
            AIPersistentScentManager manager = AIPersistentScentManager.Instance;
            Debug.Log($"[Smell Test] Manager: {manager != null}; trail points: {(manager != null ? manager.ActivePointCount : 0)}; sensors: {sensors.Length}.", this);
            for (int i = 0; i < sensors.Length; i++)
                Debug.Log($"Sensor '{sensors[i].name}': initialized={sensors[i].IsInitialized}, enabled={sensors[i].IsEnabled}, samples={sensors[i].SamplesProcessed}, accepted={sensors[i].AcceptedSamples}.", sensors[i]);
        }

        [ContextMenu("Clear All Scent Trails")]
        public void ClearTrails()
        {
            AIPersistentScentManager manager = AIPersistentScentManager.Instance;
            if (manager == null) return;
            manager.ClearAllScentPoints();
        }
    }
}
