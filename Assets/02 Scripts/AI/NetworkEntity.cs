using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using Game.AI.Perception;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class NetworkEntity : NetworkBehaviour
{
    private NetworkThreatEntity networkThreat;
    private AIFaction faction;
    

    public EntityData Data;
    public int baseHealth;
    public int team => faction.FactionId;
    public int currentHealth => Data.Health;
    public float baseThreat; 

    [Header("Threat Entity")]
    [Header("Shape & Vision Settings")]
    public DetectionShape shape = DetectionShape.Sphere;
    public float detectionRadius = 10f;
    [Range(0f, 360f)] public float coneAngle = 90f;
    public float eyeHeightOffset = 1.5f;

    [Header("Threat Memory")]
    [Tooltip("How many seconds a unit's threat effect lingers after breaking line of sight.")]
    public float memoryDuration = 3f;

    public Dictionary<ulong, ThreatMemoryEntry> threatMemory => networkThreat.threatMemory;

    [Header("Editor Debugging")]
    public bool showSightlinesInEditor = true;
    public bool showThreatLabel = true;
    public bool showShape=true;
    public float labelHeightOffset = 2.2f;
    public int labelFontSize = 12;

    public Vector3 EyePosition => transform.position + Vector3.up * eyeHeightOffset;

    public Vector3 CurrentTarget;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            faction = GetComponent<AIFaction>();
            Data = new EntityData(transform,team,baseHealth,baseThreat,this);
            EntityRegistry.Instance.RegisterEntity(gameObject, Data);
            networkThreat = new NetworkThreatEntity((int)team,this);
            networkThreat.OnSpawn();
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
        {
            EntityRegistry.Instance.UnregisterEntity(gameObject);
            networkThreat.OnDespawn();
        }
    }


#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!showThreatLabel) return;
        if(!IsSpawned) return;

        Vector3 labelPos = transform.position + Vector3.up * labelHeightOffset;

        Color textColor = Color.white;
        if (Application.isPlaying && IsSpawned)
        {
            if (Data.CurrentThreat > baseThreat + 0.1f) textColor = Color.green;
            else if (Data.CurrentThreat < baseThreat - 0.1f) textColor = new Color(1f, 0.4f, 0.4f);
        }

        GUIStyle style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = labelFontSize
        };
        style.normal.textColor = textColor;
        float displayValue = 0;
        if(this != null) displayValue = Application.isPlaying ? Data.CurrentThreat : baseHealth;
        Handles.Label(labelPos, $"Team {team}\nThreat: {displayValue:F1}", style);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 eyePos = EyePosition;
        Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.35f);
        
        if(showShape){
            if (shape == DetectionShape.Sphere)
                Gizmos.DrawWireSphere(eyePos, detectionRadius);
            else if (shape == DetectionShape.Cone)
                DrawVisionCone(eyePos);
        }
        if (!showSightlinesInEditor) return;

        // 1. Draw Live Sightlines (Edit & Play Mode)
        NetworkEntity[] allEntities = FindObjectsByType<NetworkEntity>(FindObjectsSortMode.None);
        LayerMask obstacleMask = GlobalThreatManager.Instance != null 
            ? GlobalThreatManager.Instance.obstacleLayer 
            : Physics.DefaultRaycastLayers;

        foreach (NetworkEntity other in allEntities)
        {
            if (other == this) continue;

            Vector3 otherEye = other.EyePosition;
            Vector3 toOther = otherEye - eyePos;
            float dist = toOther.magnitude;

            if (dist > detectionRadius) continue;

            if (shape == DetectionShape.Cone)
            {
                Vector3 flatDir = new Vector3(toOther.x, 0f, toOther.z);
                if (Vector3.Angle(transform.forward, flatDir) > coneAngle * 0.5f) continue;
            }

            if (Physics.Linecast(eyePos, otherEye, out RaycastHit hit, obstacleMask))
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(eyePos, hit.point);
                Gizmos.DrawSphere(hit.point, 0.15f);
            }
            else if(networkThreat != null)
            {
                Gizmos.color = (other.networkThreat.teamId == networkThreat.teamId) ? Color.green : new Color(1f, 0.5f, 0f);
                Gizmos.DrawLine(eyePos, otherEye);
            }
        }

        // 2. Draw Dashed Yellow Lines for Remembered-But-Hidden Enemies (Play Mode)
        if (!Application.isPlaying) return;
        if(networkThreat==null) return;

        float now = Time.time;
        // Account for time-slicing delay so actively seen units don't flicker as "remembered"
        float activeSeenThreshold = 0.2f; 
        
        foreach (var kvp in networkThreat.threatMemory)
        {
            ThreatMemoryEntry entry = kvp.Value;

            // Only draw for enemies (negative modifier) that are no longer actively seen
            if (entry.modifierValue >= 0f) continue;

            float elapsed = now - entry.lastSeenTime;
            if (elapsed > activeSeenThreshold && elapsed < memoryDuration)
            {
                // Fade line transparency as the memory decays
                float alpha = 1f - (elapsed / memoryDuration);
                Handles.color = new Color(1f, 0.92f, 0.016f, alpha);

                // Draw dotted line to the enemy's last known position (4f = dash screen size)
                Handles.DrawDottedLine(eyePos, entry.lastKnownPosition, 4f);

                // Draw a small wire sphere ghost marker where they were last seen
                Gizmos.color = new Color(1f, 0.92f, 0.016f, alpha);
                Gizmos.DrawWireSphere(entry.lastKnownPosition, 0.25f);
            }
        }
    }

    private void DrawVisionCone(Vector3 origin)
    {
        float halfAngle = coneAngle * 0.5f;
        int segments = 24;
        float step = coneAngle / segments;

        Vector3 leftEdge = Quaternion.Euler(0f, -halfAngle, 0f) * transform.forward * detectionRadius;
        Vector3 rightEdge = Quaternion.Euler(0f, halfAngle, 0f) * transform.forward * detectionRadius;

        Gizmos.DrawLine(origin, origin + leftEdge);
        Gizmos.DrawLine(origin, origin + rightEdge);

        Vector3 prevPoint = origin + leftEdge;
        for (int i = 1; i <= segments; i++)
        {
            float currentAngle = -halfAngle + (step * i);
            Vector3 nextDir = Quaternion.Euler(0f, currentAngle, 0f) * transform.forward * detectionRadius;
            Vector3 nextPoint = origin + nextDir;

            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }
#endif
}
