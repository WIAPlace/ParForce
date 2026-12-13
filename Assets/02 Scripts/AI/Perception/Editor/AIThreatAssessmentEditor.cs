#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.AI.Perception.Editor
{
    [CustomEditor(typeof(AIThreatAssessment))]
    public sealed class AIThreatAssessmentEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            AIThreatAssessment assessment = (AIThreatAssessment)target;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Runtime Threat", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.FloatField("Base Threat", assessment.BaseThreat);
                EditorGUILayout.FloatField("Actual Threat", assessment.ActualThreat);
                EditorGUILayout.FloatField("Ally Support", assessment.AllySupport);
                EditorGUILayout.FloatField("Enemy Pressure", assessment.EnemyPressure);
                EditorGUILayout.IntField("Nearby Allies", assessment.NearbyAllies);
                EditorGUILayout.IntField("Nearby Enemies", assessment.NearbyEnemies);
            }
            if (GUILayout.Button("Log Threat Assessment"))
                Debug.Log($"{assessment.name}: Base={assessment.BaseThreat:F2}, Actual={assessment.ActualThreat:F2}, Support={assessment.AllySupport:F2}, Pressure={assessment.EnemyPressure:F2}, Allies={assessment.NearbyAllies}, Enemies={assessment.NearbyEnemies}", assessment);
            if (GUILayout.Button("Force World Reassessment")) AIThreatWorldManager.Instance?.RequestReassessment();
        }
    }
}
#endif
