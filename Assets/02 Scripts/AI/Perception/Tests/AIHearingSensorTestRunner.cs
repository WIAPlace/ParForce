using UnityEngine;

namespace Game.AI.Perception.Tests
{
    /// <summary>Manual Play Mode harness for sending a test sound to nearby hearing receivers.</summary>
    public sealed class AIHearingSensorTestRunner : MonoBehaviour
    {
        [SerializeField] private Transform emissionPoint;
        [SerializeField, Range(0f, 1f)] private float testIntensity = 1f;
        [SerializeField, Min(0.1f)] private float testRadius = 20f;

        [ContextMenu("Emit Test Sound")]
        public void EmitTestSound()
        {
            AIStimulusManager manager = AIStimulusManager.Instance;
            if (manager == null)
            {
                Debug.LogError("[Hearing Test] No AIStimulusManager exists in the scene.", this);
                return;
            }

            Vector3 position = emissionPoint != null ? emissionPoint.position : transform.position;
            int notified = manager.Emit(new AIStimulusRequest(
                AIStimulusType.Sound, transform, position, testIntensity, testRadius,0));

            Debug.Log($"[Hearing Test] Emitted test sound. Receivers notified: {notified}.", this);
        }

        [ContextMenu("Log Hearing Test Setup")]
        public void LogSetup()
        {
            AIStimulusManager manager = AIStimulusManager.Instance;
            Debug.Log($"[Hearing Test] Manager present: {manager != null}; registered receivers: " +
                      $"{(manager != null ? manager.RegisteredReceiverCount : 0)}; " +
                      $"intensity: {testIntensity:F2}; radius: {testRadius:F1}m.", this);
        }
    }
}
