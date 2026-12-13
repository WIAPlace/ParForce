#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.AI.Perception.Editor
{
    [CustomEditor(typeof(AIPerceptionMemory))]
    public sealed class AIPerceptionMemoryEditor : UnityEditor.Editor
    {
        private bool showRecords = true;

        private void OnEnable() { EditorApplication.update += RepaintDuringPlay; }
        private void OnDisable() { EditorApplication.update -= RepaintDuringPlay; }
        private void RepaintDuringPlay() { if (Application.isPlaying && target != null) Repaint(); }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var memory = (AIPerceptionMemory)target;
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Perception Memory Runtime", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Initialized", memory.IsInitialized ? "Yes" : "No");
            EditorGUILayout.LabelField("Tracked Targets", memory.TrackedTargetCount.ToString());
            EditorGUILayout.LabelField("Currently Detected", memory.CurrentlyDetectedCount.ToString());

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Ping Settings") && memory.Settings != null)
                    EditorGUIUtility.PingObject(memory.Settings);
                GUI.enabled = Application.isPlaying;
                if (GUILayout.Button("Clear Memory")) memory.ClearMemory();
                GUI.enabled = true;
            }

            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter Play Mode to inspect live memory records. Add this component beside AIPerceptionController.", MessageType.Info);
                return;
            }

            showRecords = EditorGUILayout.Foldout(showRecords, $"Memory Records ({memory.Records.Count})", true);
            if (!showRecords) return;
            if (memory.Records.Count == 0)
                EditorGUILayout.HelpBox("No observations have been received yet.", MessageType.None);

            for (int i = 0; i < memory.Records.Count; i++)
            {
                PerceptionMemoryRecord record = memory.Records[i];
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(record.DisplayName, record.Awareness.ToString(), EditorStyles.boldLabel);
                    EditorGUILayout.LabelField("Current Detection", record.CurrentlyDetected ? "Yes" : "No");
                    EditorGUILayout.LabelField("Latest Sensor", record.LatestPerceptionType.ToString());
                    EditorGUILayout.LabelField("Sensor Types Correlated", record.DistinctSensorCount.ToString());
                    EditorGUILayout.LabelField("Last Known Position", record.LastKnownPosition.ToString("F2"));
                    EditorGUILayout.LabelField("Time Since Detected", record.Age.ToString("F2") + " s");
                    EditorGUILayout.LabelField("Confidence", record.Confidence.ToString("P0"));
                    Rect confidenceRect = GUILayoutUtility.GetRect(1f, 12f);
                    EditorGUI.ProgressBar(confidenceRect, record.Confidence, "Confidence");
                    EditorGUILayout.LabelField("Suspicion", record.Suspicion.ToString("P0"));
                    Rect suspicionRect = GUILayoutUtility.GetRect(1f, 12f);
                    EditorGUI.ProgressBar(suspicionRect, record.Suspicion, "Suspicion");
                    if (record.Source != null && GUILayout.Button("Select Source"))
                        Selection.activeTransform = record.Source;
                }
            }
        }
    }
}
#endif
