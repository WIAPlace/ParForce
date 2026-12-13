using UnityEngine;

namespace Game.AI.Perception.Tests
{
    /// <summary>
    /// Lightweight play-mode test harness. Assign a sensor and target, then call RunManualChecks
    /// from the context menu. It validates geometric FOV/range expectations and reports sensor observations.
    /// </summary>
    public sealed class AISightSensorTestRunner : MonoBehaviour
    {
        [SerializeField] private AISightSensor sensor;
        [SerializeField] private Transform testTarget;
        [SerializeField] private float expectedVisibleDistance = 5f;
        [SerializeField] private float expectedOutsideRangeDistance = 100f;

        private int _observations;

        private void OnEnable()
        {
            if (sensor != null) sensor.ObservationProduced += OnObservation;
        }

        private void OnDisable()
        {
            if (sensor != null) sensor.ObservationProduced -= OnObservation;
        }

        private void OnObservation(PerceptionObservation observation)
        {
            _observations++;
            Debug.Log($"[Sight Test] Detected {observation.SourceId} | confidence={observation.Confidence:F2} | pos={observation.Position}", this);
        }

        [ContextMenu("Run Sight Sensor Checks")]
        public void RunManualChecks()
        {
            if (sensor == null || sensor.Config == null)
            {
                Debug.LogError("[Sight Test] Assign an AISightSensor with a SightSensorConfig.", this);
                return;
            }

            int passed = 0;
            int total = 0;

            Vector3 forward = sensor.transform.forward;
            Vector3 right = sensor.transform.right;
            float primaryHalfAngle = sensor.Config.primaryFieldOfView * 0.5f;
            float peripheralHalfAngle = sensor.Config.peripheralFieldOfView * 0.5f;

            Check("Primary FOV contains forward direction", Vector3.Angle(forward, forward) <= primaryHalfAngle, ref passed, ref total);
            Check("Primary FOV rejects directly-behind direction", Vector3.Angle(forward, -forward) > primaryHalfAngle, ref passed, ref total);
            Check("Primary range accepts configured test distance", expectedVisibleDistance <= sensor.Config.primaryRange, ref passed, ref total);
            Check("Primary range rejects far test distance", expectedOutsideRangeDistance > sensor.Config.primaryRange, ref passed, ref total);
            Check("Peripheral FOV is wider than primary FOV",
                !sensor.Config.usePeripheralVision || peripheralHalfAngle >= primaryHalfAngle, ref passed, ref total);
            Check("Peripheral sensitivity is within 0..1",
                sensor.Config.peripheralSensitivity >= 0f && sensor.Config.peripheralSensitivity <= 1f, ref passed, ref total);

            if (testTarget != null)
                Debug.Log($"[Sight Test] Target assigned: {testTarget.name}. Move it into the green FOV, then behind an obstruction to verify live detection/LOS.", testTarget);

            Debug.Log($"[Sight Test] Geometry checks: {passed}/{total} passed. Live observations received since runner enabled: {_observations}.", this);
        }

        private static void Check(string label, bool condition, ref int passed, ref int total)
        {
            total++;
            if (condition) passed++;
            Debug.Log($"[Sight Test] {(condition ? "PASS" : "FAIL")}: {label}");
        }
    }
}
