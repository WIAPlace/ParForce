using UnityEngine;

namespace Game.AI.Perception.Tests
{
    /// <summary>Lightweight in-scene verification helper; place on a test object and use its context menu.</summary>
    public sealed class AIThreatAssessmentTestRunner : MonoBehaviour
    {
        [SerializeField] private AIThreatAssessment subject;
        [SerializeField] private float testBaseThreat = 20f;

        [ContextMenu("Threat Tests/Log All Assessments")]
        public void LogAllAssessments()
        {
            AIThreatAssessment[] all = FindObjectsByType<AIThreatAssessment>(FindObjectsSortMode.None);
            Debug.Log($"Threat test snapshot: {all.Length} assessments, world manager={(AIThreatWorldManager.Instance != null ? "present" : "missing")}.", this);
            for (int i = 0; i < all.Length; i++)
            {
                AIThreatAssessment item = all[i];
                Debug.Log($"{item.name}: Base={item.BaseThreat:F2}, Actual={item.ActualThreat:F2}, Support={item.AllySupport:F3}, Pressure={item.EnemyPressure:F3}, Allies={item.NearbyAllies}, Enemies={item.NearbyEnemies}", item);
            }
        }

        [ContextMenu("Threat Tests/Set Subject Base Threat")]
        public void SetSubjectBaseThreat()
        {
            if (subject == null) { Debug.LogWarning("Assign a subject AIThreatAssessment first.", this); return; }
            subject.SetBaseThreat(testBaseThreat);
            Debug.Log($"Set {subject.name} Base Threat to {testBaseThreat:F2}.", subject);
        }

        [ContextMenu("Threat Tests/Force Reassessment")]
        public void ForceReassessment()
        {
            if (AIThreatWorldManager.Instance == null) { Debug.LogWarning("Add AIThreatWorldManager to the scene.", this); return; }
            AIThreatWorldManager.Instance.RequestReassessment();
            Debug.Log("Threat reassessment requested. Values update on the next manager tick.", this);
        }
    }
}
