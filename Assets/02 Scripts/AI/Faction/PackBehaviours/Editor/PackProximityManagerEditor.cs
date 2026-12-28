using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PackProximityManager))]
public class PackProximityManagerEditor : Editor
{
    private PackGroup highlightedGroup;

    public override void OnInspectorGUI()
    {
        // 1. Draw the normal inspector fields (joinRadius, leaveRadius, etc.)
        DrawDefaultInspector();

        PackProximityManager manager = (PackProximityManager)target;

        EditorGUILayout.Space(12);
        EditorGUILayout.LabelField("Active Packs (Play Mode)", EditorStyles.boldLabel);

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Enter Play Mode to inspect and highlight active packs.", MessageType.Info);
            return;
        }

        List<PackGroup> activeGroups = manager.GetActiveGroupsForEditor();

        if (activeGroups.Count == 0)
        {
            EditorGUILayout.HelpBox("No active packs currently in the scene.", MessageType.None);
            return;
        }

        // Button to clear highlight
        if (highlightedGroup != null)
        {
            if (GUILayout.Button("Clear Group Highlight", GUILayout.Height(24)))
            {
                highlightedGroup = null;
                Selection.activeGameObject = manager.gameObject;
                SceneView.RepaintAll();
            }
            EditorGUILayout.Space(4);
        }

        // 2. Draw a clickable card for each active PackGroup
        for (int i = 0; i < activeGroups.Count; i++)
        {
            PackGroup group = activeGroups[i];
            if (group == null || group.Members.Count == 0) continue;

            bool isSelected = (highlightedGroup == group);
            PackMember leader = group.Leader;
            string faction = leader != null ? leader.factionTag : "Unknown";
            string leaderName = leader != null ? leader.name : "None";
            string targetName = group.CurrentTarget != null ? group.CurrentTarget.name : "None (Patrolling)";

            // Tint the box green if this group is currently highlighted
            GUI.backgroundColor = isSelected ? new Color(0.5f, 1f, 0.6f) : Color.white;
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUI.backgroundColor = Color.white;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Pack #{i + 1} [{faction}] — {group.Members.Count} Members", EditorStyles.boldLabel);

            if (GUILayout.Button(isSelected ? "Highlighted" : "Select Pack", GUILayout.Width(95)))
            {
                highlightedGroup = group;

                // Select all member GameObjects in the Unity Hierarchy & Scene View
                GameObject[] memberObjects = group.Members
                    .Where(m => m != null)
                    .Select(m => m.gameObject)
                    .ToArray();

                Selection.objects = memberObjects;
                SceneView.RepaintAll();
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.LabelField($"Alpha: {leaderName}  |  Target: {targetName}", EditorStyles.miniLabel);

            // List individual members and their current GOAP orders
            EditorGUI.indentLevel++;
            foreach (var member in group.Members)
            {
                if (member == null) continue;
                string crown = (member == leader) ? "★ " : "• ";
                EditorGUILayout.LabelField($"{crown}{member.name} (Rank {member.hierarchyRank}) → {member.CurrentOrder}", EditorStyles.miniLabel);
            }
            EditorGUI.indentLevel--;

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(3);
        }

        // Keep the inspector updating live during Play Mode
        Repaint();
    }

    // 3. Draw an extra bright highlight ring in the Scene View around the clicked pack
    private void OnSceneGUI()
    {
        if (!Application.isPlaying || highlightedGroup == null) return;

        Handles.color = new Color(0.2f, 1f, 0.4f, 0.9f);
        foreach (var member in highlightedGroup.Members)
        {
            if (member == null) continue;
            Handles.DrawWireDisc(member.transform.position + Vector3.up * 0.15f, Vector3.up, 1.3f);
            Handles.DrawWireDisc(member.transform.position + Vector3.up * 0.15f, Vector3.up, 1.45f);
        }
    }
}
