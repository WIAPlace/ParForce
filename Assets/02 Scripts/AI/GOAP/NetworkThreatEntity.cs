using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public enum DetectionShape { Sphere, Cone }

public struct ThreatMemoryEntry
{
    public float modifierValue;      // Positive for ally bonus, negative for enemy penalty
    public float lastSeenTime;
    public Vector3 lastKnownPosition; // Where the entity was last spotted
}

public class NetworkThreatEntity
{
    public NetworkEntity networkEntity {get;private set;}
    public int teamId;
    public float baseThreat => networkEntity.Data.BaseThreat;
    public float currentThreat => networkEntity.Data.CurrentThreat;

    public DetectionShape shape => networkEntity.shape;
    public float detectionRadius => networkEntity.detectionRadius;
    [Range(0f, 360f)] public float coneAngle => networkEntity.coneAngle;
    public float eyeHeightOffset => networkEntity.eyeHeightOffset;

    public float memoryDuration => networkEntity.memoryDuration;

    public readonly Dictionary<ulong, ThreatMemoryEntry> threatMemory = new Dictionary<ulong, ThreatMemoryEntry>();

    public Vector3 EyePosition => networkEntity.EyePosition;

    public NetworkThreatEntity(int teamId, NetworkEntity networkEntity)
    {
        this.networkEntity = networkEntity;
        this.teamId = teamId;
    }

    public void OnSpawn()
    {
        SetCurrentThreat(baseThreat);
        GlobalThreatManager.Instance?.Register(this);
    }

    public void OnDespawn()
    {
        threatMemory.Clear();
        GlobalThreatManager.Instance?.Unregister(this);
    }

    public void SetCurrentThreat(float threat) // Setter for current threat
    {
        networkEntity.Data.CurrentThreat = threat;
    }
}
