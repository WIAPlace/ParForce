#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.AI.Perception.Editor
{
    [CustomEditor(typeof(AISmellSensor))]
    public sealed class AISmellSensorEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            AISmellSensor sensor = (AISmellSensor)target;
            if (!Application.isPlaying) return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Runtime Smell Diagnostics", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Initialized", sensor.IsInitialized.ToString());
            EditorGUILayout.LabelField("Sensor Enabled", sensor.IsEnabled.ToString());
            EditorGUILayout.LabelField("Samples Processed", sensor.SamplesProcessed.ToString());
            EditorGUILayout.LabelField("Accepted Samples", sensor.AcceptedSamples.ToString());
            EditorGUILayout.LabelField("Strongest Confidence", sensor.StrongestConfidence.ToString("F3"));
            EditorGUILayout.LabelField("Strongest Sample Age", sensor.StrongestAge.ToString("F1") + " s");
            EditorGUILayout.LabelField("Strongest Freshness", sensor.StrongestFreshness.ToString("P0"));
            if (sensor.StrongestPoint != null)
            {
                EditorGUILayout.LabelField("Scent ID", sensor.StrongestPoint.Profile != null ? sensor.StrongestPoint.Profile.scentId : "Missing profile");
                EditorGUILayout.LabelField("Source", sensor.StrongestPoint.Source != null ? sensor.StrongestPoint.Source.name : "Environmental / unknown");
                EditorGUILayout.LabelField("Sample Position", sensor.StrongestPoint.Position.ToString("F2"));
                EditorGUILayout.LabelField("Trail Direction", sensor.StrongestDirection.ToString("F2"));
            }
            else EditorGUILayout.LabelField("Strongest Scent", "None currently detected");
        }
    }
}
#endif
