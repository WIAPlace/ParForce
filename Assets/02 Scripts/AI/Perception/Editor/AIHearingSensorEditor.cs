#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.AI.Perception.Editor
{
    [CustomEditor(typeof(AIHearingSensor))]
    public sealed class AIHearingSensorEditor : UnityEditor.Editor
    {
        private void OnEnable() => EditorApplication.update += RepaintWhilePlaying;
        private void OnDisable() => EditorApplication.update -= RepaintWhilePlaying;

        private void RepaintWhilePlaying()
        {
            if (Application.isPlaying && target != null) Repaint();
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var sensor = (AIHearingSensor)target;

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Hearing Runtime Debug", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("State", sensor.IsReceiverActive ? "Active / Registered" : "Inactive");
            EditorGUILayout.LabelField("Stimuli Received", sensor.StimuliReceived.ToString());
            EditorGUILayout.LabelField("Accepted Stimuli", sensor.AcceptedStimuli.ToString());
            EditorGUILayout.LabelField("Recent Debug Entries", sensor.DebugResults.Count.ToString());

            for (int i = sensor.DebugResults.Count - 1; i >= 0; i--)
            {
                var info = sensor.DebugResults[i];
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(info.SourceName,
                        info.WasAccepted ? "HEARD" : info.WasObstructed ? "MUFFLED / BLOCKED" : "BELOW THRESHOLD",
                        EditorStyles.boldLabel);
                    EditorGUILayout.LabelField("Distance", $"{info.Distance:F1} m");
                    EditorGUILayout.LabelField("Raw Intensity", $"{info.RawIntensity:P0}");
                    EditorGUILayout.LabelField("Confidence", $"{info.Confidence:P0}");
                    EditorGUILayout.LabelField("Obstructed", info.WasObstructed ? "Yes" : "No");
                }
            }

            if (!Application.isPlaying)
                EditorGUILayout.HelpBox("Enter Play Mode and emit a sound to see live stimulus results.", MessageType.Info);
        }
    }
}
#endif
