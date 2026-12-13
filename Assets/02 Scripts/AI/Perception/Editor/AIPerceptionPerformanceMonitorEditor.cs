#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.AI.Perception.Editor
{
    [CustomEditor(typeof(AIPerceptionPerformanceMonitor))]
    public sealed class AIPerceptionPerformanceMonitorEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            var monitor = (AIPerceptionPerformanceMonitor)target;
            if (GUILayout.Button("Capture Snapshot")) monitor.Capture();
            EditorGUILayout.LabelField("AI Controllers", monitor.AIControllers.ToString());
            EditorGUILayout.LabelField("Sight Sensors", monitor.SightSensors.ToString());
            EditorGUILayout.LabelField("Smell Sensors", monitor.SmellSensors.ToString());
            EditorGUILayout.LabelField("Hearing Receivers", monitor.HearingReceivers.ToString());
            EditorGUILayout.LabelField("Memory Records", monitor.MemoryRecords.ToString());
            EditorGUILayout.LabelField("Scent Points / Cells", $"{monitor.ScentPoints} / {monitor.ScentSpatialCells}");
            EditorGUILayout.LabelField("Scent Query Candidates", monitor.ScentCandidatesLastQuery.ToString());
            EditorGUILayout.LabelField("Scent Query Time", $"{monitor.ScentQueryMilliseconds:F3} ms");
            EditorGUILayout.LabelField("Sensor Last-Run Total / Slowest", $"{monitor.TotalLastSensorMilliseconds:F3} / {monitor.SlowestSensorMilliseconds:F3} ms");
            EditorGUILayout.LabelField("Scheduler Time", $"{monitor.SchedulerMilliseconds:F3} ms");
            EditorGUILayout.LabelField("Stimulus Cells / Candidates", $"{monitor.StimulusSpatialCells} / {monitor.LastStimulusCandidates}");
            EditorGUILayout.LabelField("Stimulus Dispatch / Index Refresh", $"{monitor.StimulusDispatchMilliseconds:F3} / {monitor.StimulusIndexRefreshMilliseconds:F3} ms");
        }
    }
}
#endif
