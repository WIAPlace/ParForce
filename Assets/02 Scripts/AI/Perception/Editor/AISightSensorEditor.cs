#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.AI.Perception.Editor
{
    [CustomEditor(typeof(AISightSensor))]
    public sealed class AISightSensorEditor : UnityEditor.Editor
    {
        private bool _showCandidates = true;

        private void OnEnable()
        {
            EditorApplication.update += RepaintWhilePlaying;
        }

        private void OnDisable()
        {
            EditorApplication.update -= RepaintWhilePlaying;
        }

        private void RepaintWhilePlaying()
        {
            if (Application.isPlaying && target != null)
                Repaint();
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var sensor = (AISightSensor)target;

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Sight Runtime Debug", EditorStyles.boldLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Select Sensor Owner"))
                    Selection.activeGameObject = sensor.gameObject;

                if (GUILayout.Button("Ping Config") && sensor.Config != null)
                    EditorGUIUtility.PingObject(sensor.Config);
            }

            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox(
                    "Enter Play Mode to view live targets, confidence, distance and LOS results. " +
                    "Select the AI in the Scene view to see its sight gizmos.",
                    MessageType.Info);
                return;
            }

            EditorGUILayout.LabelField("Sensor State",
                sensor.IsInitialized && sensor.IsEnabled && sensor.isActiveAndEnabled ? "Active" : "Inactive");
            EditorGUILayout.LabelField("Detection Passes", sensor.DetectionPassCount.ToString());
            EditorGUILayout.LabelField("Candidates In Last Scan", sensor.CandidateCountLastPass.ToString());
            EditorGUILayout.LabelField("Currently Detected", sensor.DetectedCount.ToString());
            EditorGUILayout.LabelField("Last Scan Time", sensor.LastDetectionTime.ToString("F2") + " s");

            EditorGUILayout.Space(4);
            _showCandidates = EditorGUILayout.Foldout(
                _showCandidates,
                $"Latest Candidates ({sensor.DebugResults.Count})",
                true);

            if (_showCandidates)
            {
                if (sensor.DebugResults.Count == 0)
                {
                    EditorGUILayout.HelpBox(
                        "No target candidates found. Check target colliders, Target Layers and scan range.",
                        MessageType.None);
                }

                for (int i = 0; i < sensor.DebugResults.Count; i++)
                {
                    SightDetectionDebugInfo info = sensor.DebugResults[i];
                    using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                    {
                        string state = info.IsDetected
                            ? (info.Zone == SightDetectionZone.Primary ? "DETECTED - PRIMARY" : "DETECTED - PERIPHERAL")
                            : !info.HasLineOfSight && info.Zone != SightDetectionZone.OutsideFieldOfView
                                ? "BLOCKED - NO LINE OF SIGHT"
                                : "NOT DETECTED";

                        EditorGUILayout.LabelField(info.DisplayName, state, EditorStyles.boldLabel);
                        EditorGUILayout.LabelField("Instance ID", info.InstanceId.ToString());
                        EditorGUILayout.LabelField("Vision Zone", info.Zone.ToString());
                        EditorGUILayout.LabelField("Distance", info.Distance.ToString("F2") + " m");
                        EditorGUILayout.LabelField("Line of Sight", info.HasLineOfSight ? "Clear" : "Blocked / Not checked");
                        EditorGUILayout.LabelField("Confidence", (info.Confidence * 100f).ToString("F1") + "%");

                        Rect rect = GUILayoutUtility.GetRect(1f, 14f);
                        EditorGUI.ProgressBar(rect, info.Confidence, $"{info.Confidence * 100f:F0}%");
                        if (info.Target != null && GUILayout.Button("Select Target"))
                            Selection.activeGameObject = info.Target.gameObject;
                    }
                }
            }

            EditorGUILayout.HelpBox(
                "The candidate list reflects the most recent scheduled scan. Targets that leave the overlap scan " +
                "range will no longer appear in this list. This debugger does not change AI behavior.",
                MessageType.None);
        }
    }
}
#endif
