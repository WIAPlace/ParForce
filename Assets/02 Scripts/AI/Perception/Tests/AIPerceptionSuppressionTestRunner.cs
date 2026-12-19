using UnityEngine;

namespace Game.AI.Perception
{
    /// <summary>Small runtime validation helper for target-specific sensor suppression.</summary>
    [DisallowMultipleComponent]
    public sealed class AIPerceptionSuppressionTestRunner : MonoBehaviour
    {
        [SerializeField] private AIPerceptionController controller;
        [SerializeField] private Transform testTarget;

        [ContextMenu("Log Suppression Setup")]
        public void LogSuppressionSetup()
        {
            if (controller == null) controller = GetComponent<AIPerceptionController>();
            if (controller == null)
            {
                Debug.LogError($"[{nameof(AIPerceptionSuppressionTestRunner)}] Missing {nameof(AIPerceptionController)}.", this);
                return;
            }

            AIPerceptionSuppressionManager manager = controller.SuppressionManager;
            if (manager == null)
            {
                Debug.LogWarning($"[{nameof(AIPerceptionSuppressionTestRunner)}] Add {nameof(AIPerceptionSuppressionManager)} beside the controller.", this);
                return;
            }

            Debug.Log(
                $"[{nameof(AIPerceptionSuppressionTestRunner)}] Initialized={controller.IsInitialized}, " +
                $"Sight={controller.GetComponent<AISightSensor>() != null}, " +
                $"SmellRule={manager.SuppressSmellWhenVisible}, " +
                $"HearingRule={manager.SuppressHearingWhenVisible}, " +
                $"ResumeDelay={manager.ResumeDelay:0.00}s, " +
                $"CurrentlySuppressedTargets={manager.SuppressedTargetCount}.", this);
        }

        [ContextMenu("Test Selected Target Suppression")]
        public void TestSelectedTargetSuppression()
        {
            if (controller == null) controller = GetComponent<AIPerceptionController>();
            if (controller == null || controller.SuppressionManager == null || testTarget == null)
            {
                Debug.LogWarning($"[{nameof(AIPerceptionSuppressionTestRunner)}] Assign a controller, initialize it, and assign a test target.", this);
                return;
            }

            int targetId = testTarget.GetInstanceID();
            bool smell = controller.SuppressionManager.IsTargetSuppressed(PerceptionType.Smell, testTarget, targetId);
            bool hearing = controller.SuppressionManager.IsTargetSuppressed(PerceptionType.Hearing, testTarget, targetId);
            Debug.Log($"[{nameof(AIPerceptionSuppressionTestRunner)}] Target '{testTarget.name}': SmellSuppressed={smell}, HearingSuppressed={hearing}.", this);
        }

        [ContextMenu("Clear Suppression State")]
        public void ClearSuppressionState()
        {
            if (controller == null) controller = GetComponent<AIPerceptionController>();
            if (controller != null && controller.SuppressionManager != null)
            {
                controller.SuppressionManager.ClearSuppression();
                Debug.Log($"[{nameof(AIPerceptionSuppressionTestRunner)}] Cleared suppression state.", this);
            }
        }
    }
}
