using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GlobalThreatManager : NetworkBehaviour
{
    public static GlobalThreatManager Instance { get; private set; }

    [Header("Performance & Physics")]
    public int updatesPerFrame = 20;
    public LayerMask obstacleLayer;

    [Header("Modifiers")]
    public float allyMultiplier = 0.2f;
    public float enemyMultiplier = 0.15f;

    private readonly List<NetworkThreatEntity> entities = new List<NetworkThreatEntity>();
    private readonly List<ulong> expiredKeysBuffer = new List<ulong>(); // Reused to avoid GC allocations
    private int currentIndex = 0;

    private void Awake() => Instance = this;

    public void Register(NetworkThreatEntity e) => entities.Add(e);
    public void Unregister(NetworkThreatEntity e) => entities.Remove(e);

    private void Update()
    {
        if (!IsServer || entities.Count == 0) return;

        int checksThisFrame = Mathf.Min(updatesPerFrame, entities.Count);

        for (int i = 0; i < checksThisFrame; i++)
        {
            if (currentIndex >= entities.Count) currentIndex = 0;

            EvaluateEntity(entities[currentIndex]);
            currentIndex++;
        }
    }

    private void EvaluateEntity(NetworkThreatEntity target) // Evaluate all entities current threats
    {
        float radiusSq = target.detectionRadius * target.detectionRadius;
        Vector3 targetEyePos = target.EyePosition;
        float now = Time.time;

        // 1. Scan visible entities and update/refresh their memory entries
        for (int i = 0; i < entities.Count; i++)
        {
            NetworkThreatEntity other = entities[i];
            if (other == target || !other.networkEntity.IsSpawned) continue;

            Vector3 otherEyePos = other.EyePosition;
            Vector3 toOther = otherEyePos - targetEyePos;
            float distSq = toOther.sqrMagnitude;

            if (distSq > radiusSq) continue;

            if (target.shape == DetectionShape.Cone)
            {
                Vector3 flatDir = new Vector3(toOther.x, 0f, toOther.z);
                if (Vector3.Angle(target.networkEntity.transform.forward, flatDir) > target.coneAngle * 0.5f) continue;
            }

            if (Physics.Linecast(targetEyePos, otherEyePos, obstacleLayer)) continue;

            // Entity is currently visible: calculate fresh modifier
            float falloff = 1f - Mathf.Clamp01(Mathf.Sqrt(distSq) / target.detectionRadius);
            float modifier = (other.teamId == target.teamId)
                ? (other.baseThreat * allyMultiplier) * falloff
                : -(other.baseThreat * enemyMultiplier) * falloff;

            target.threatMemory[other.networkEntity.NetworkObjectId] = new ThreatMemoryEntry
            {
                modifierValue = modifier,
                lastSeenTime = now,
                lastKnownPosition = otherEyePos // Save where they were seen
            };
        }

        // 2. Sum all active and decaying memory entries
        float totalModifier = 0f;
        expiredKeysBuffer.Clear();

        foreach (var kvp in target.threatMemory)
        {
            float elapsed = now - kvp.Value.lastSeenTime;

            if (elapsed >= target.memoryDuration)
            {
                // Memory expired; queue for removal
                expiredKeysBuffer.Add(kvp.Key);
            }
            else
            {
                // Decay factor: 1.0 when currently seen, smoothly fading to 0.0 over memoryDuration
                float decayFactor = target.memoryDuration > 0f
                    ? 1f - (elapsed / target.memoryDuration)
                    : (elapsed == 0f ? 1f : 0f);

                totalModifier += kvp.Value.modifierValue * decayFactor;
            }
        }

        // 3. Clean up expired memories
        for (int i = 0; i < expiredKeysBuffer.Count; i++)
        {
            target.threatMemory.Remove(expiredKeysBuffer[i]);
        }

        float currentThreat = Mathf.Max(1f, target.baseThreat + totalModifier);
        target.SetCurrentThreat(currentThreat);
    }
}
