using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class NetworkEntity : NetworkBehaviour
{
    private NetworkThreatEntity networkThreat;

    public EntityData Data;
    public int baseHealth;
    public Team team;
    public int currentHealth => Data.Health;
    public float baseThreat;
    
    [Header("Sight Settings")]
    public float sightRadius = 15f;
    [Range(0f, 360f)] public float fieldOfView = 120f;

    [Header("Close-Range / Peripheral Detection")]
    [Tooltip("Radius around the AI where targets are detected 360 degrees (ignores FOV cone).")]
    public float proximityRadius = 2.5f;
    [Tooltip("If true, walls still block close-range detection.")]
    public bool proximityRequiresLineOfSight = true;

    [Header("Layers")]
    public LayerMask targetLayer;
    public LayerMask obstacleLayer;

    [Header("Priority")]
    [SerializeField] private SensorPriority currentPriority = SensorPriority.Low;
    [Tooltip("Automatically switch to High Priority when a target is spotted.")]
    [SerializeField] private bool autoPromoteOnSight = true;
    public SensorPriority Priority => currentPriority;
    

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

    private float _cosHalfFov;
    private float _proximityRadiusSqr;

    [Header("Editor Debugging")]
    public bool showSightlinesInEditor = true;
    public bool showThreatLabel = true;
    public float labelHeightOffset = 2.2f;
    public int labelFontSize = 12;

    public Vector3 EyePosition => transform.position + Vector3.up * eyeHeightOffset;

    public Transform CurrentTarget;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            RecalculateThresholds();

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

    private void RecalculateThresholds()
    {
        _cosHalfFov = Mathf.Cos(fieldOfView * 0.5f * Mathf.Deg2Rad);
        _proximityRadiusSqr = proximityRadius * proximityRadius;
    }

    // Manualy Change priority
    public void ChangePriority(SensorPriority newPriority)
    {
        if (currentPriority == newPriority) return;

        if (EntityRegistry.Instance != null && isActiveAndEnabled)
        {
            EntityRegistry.Instance.SetPriority(Data, currentPriority, newPriority);
        }

        currentPriority = newPriority;
    }


    public void EvaluateSight(Collider[] sharedBuffer)
    {
        
        int hitCount = Physics.OverlapSphereNonAlloc(EyePosition, sightRadius, sharedBuffer, targetLayer);

        Transform bestTarget = null;
        float closestDistSqr = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = sharedBuffer[i];
            if (col.transform == transform) continue;

            Vector3 targetCenter = col.bounds.center;
            Vector3 dirToTarget = targetCenter -EyePosition;
            float distSqr = dirToTarget.sqrMagnitude;

            if (distSqr >= closestDistSqr) continue;

            float dist = Mathf.Sqrt(distSqr);
            Vector3 dirNormalized = dirToTarget / dist;

            bool isWithinProximity = distSqr <= _proximityRadiusSqr;

            if (isWithinProximity)
            {
                // Close-range: Skip the FOV cone, only check walls if enabled
                if (proximityRequiresLineOfSight && 
                    Physics.Raycast(EyePosition, dirNormalized, dist, obstacleLayer, QueryTriggerInteraction.Ignore))
                {
                    continue;
                }
            }
            else
            {
                // Standard Sight: Must be inside FOV cone AND have clear Line of Sight
                if (Vector3.Dot(transform.forward, dirNormalized) < _cosHalfFov)
                    continue;

                if (Physics.Raycast(EyePosition, dirNormalized, dist, obstacleLayer, QueryTriggerInteraction.Ignore))
                    continue;
            }

            closestDistSqr = distSqr;
            bestTarget = col.transform;
        }

        CurrentTarget = bestTarget;

        if (autoPromoteOnSight)
        {
            ChangePriority(CurrentTarget != null ? SensorPriority.High : SensorPriority.Low);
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

        if (shape == DetectionShape.Sphere)
            Gizmos.DrawWireSphere(eyePos, detectionRadius);
        else if (shape == DetectionShape.Cone)
            DrawVisionCone(eyePos);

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
