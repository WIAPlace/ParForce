#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.AI.Perception.Editor
{
    [CustomEditor(typeof(AIPersistentScentManager))]
    public sealed class AIPersistentScentManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            AIPersistentScentManager manager = (AIPersistentScentManager)target;
            if (!Application.isPlaying) return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Runtime Scent Diagnostics", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Active Trail Points", manager.ActivePointCount.ToString());
            EditorGUILayout.LabelField("Wind Direction", manager.WindDirection.ToString("F2"));
            EditorGUILayout.LabelField("Wind Strength", manager.WindStrength.ToString("F2"));
            EditorGUILayout.LabelField("Rain Intensity", manager.RainIntensity.ToString("F2"));
            if (GUILayout.Button("Clear All Scent Trails"))
            {
                Undo.RecordObject(manager, "Clear Scent Trails");
                manager.ClearAllScentPoints();
                EditorUtility.SetDirty(manager);
            }
        }
    }
}
#endif
