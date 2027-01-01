using System.Collections.Generic;
using EQS;
using EQS.Generators;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "EQS/Generators/NavMeshBlueNoise", fileName = "Gen_NavMeshBlueNoise")]
public class DeterministicJitteredDonutGenerator : EQSGeneratorBase
{
    [Header("Grid & Donut Settings")]
    [Tooltip("Base cell size in meters.")]
    [Min(.8f)]
    public float cellSize = 1.5f;

    [Tooltip("Inner deadzone radius (set > 0 for a donut shape).")]
    public float innerRadius = 2.0f;

    [Tooltip("Outer maximum search radius.")]
    public float outerRadius = 10.0f;

    [Header("Organic Blue-Noise Jitter")]
    [Range(0f, 1f)]
    [Tooltip("0.85 - 1.0 gives a very organic blue-noise feel while keeping minimum spacing.")]
    public float jitterStrength = 0.9f;

    [Tooltip("Optional world seed to shift the pattern globally.")]
    public int worldSeed = 1337;

    [Header("Forest Terrain Settings")]
    [Tooltip("Projects points onto the NavMesh and discards points inside tree trunks.")]
    public bool projectToNavMesh = true;
    public float navMeshSampleRadius = 1.5f;

    public override IReadOnlyList<QueryPoint> Generate(EQSContext context)
    {
        var points = new List<QueryPoint>();
        Vector3 center = context.QuerierPosition; // Or context.TargetPosition for flanking around an enemy

        if (cellSize <= 0.05f || outerRadius <= 0f)
            return points;

        // Pad bounds by 1 cell so jittered edge points don't pop in/out prematurely
        int minX = Mathf.FloorToInt((center.x - outerRadius) / cellSize) - 1;
        int maxX = Mathf.CeilToInt((center.x + outerRadius) / cellSize) + 1;
        int minZ = Mathf.FloorToInt((center.z - outerRadius) / cellSize) - 1;
        int maxZ = Mathf.CeilToInt((center.z + outerRadius) / cellSize) + 1;

        float innerSq = innerRadius * innerRadius;
        float outerSq = outerRadius * outerRadius;
        float maxOffset = cellSize * 0.5f * jitterStrength;

        for (int gx = minX; gx <= maxX; gx++)
        {
            float baseWorldX = (gx + 0.5f) * cellSize;

            for (int gz = minZ; gz <= maxZ; gz++)
            {
                float baseWorldZ = (gz + 0.5f) * cellSize;

                // 1. Deterministically hash the integer grid cell coordinates into [-1, 1] offsets
                Vector2 jitter = Hash2D(gx, gz, worldSeed);
                float worldX = baseWorldX + (jitter.x * maxOffset);
                float worldZ = baseWorldZ + (jitter.y * maxOffset);

                // 2. Donut distance check
                float dx = worldX - center.x;
                float dz = worldZ - center.z;
                float distSq = (dx * dx) + (dz * dz);

                if (distSq < innerSq || distSq > outerSq)
                    continue;

                Vector3 worldPos = new Vector3(worldX, center.y, worldZ);

                // 3. Snap to forest floor and discard points inside tree trunks/rocks
                if (projectToNavMesh)
                {
                    if (NavMesh.SamplePosition(worldPos, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas))
                    {
                        points.Add(new QueryPoint(hit.position));
                    }
                }
                else
                {
                    points.Add(new QueryPoint(worldPos));
                }
            }
        }

        return points;
    }

    /// <summary>
    /// Fast, allocation-free integer hash returning two deterministic floats in [-1, 1].
    /// Works identically for positive and negative world coordinates.
    /// </summary>
    private static Vector2 Hash2D(int x, int z, int seed)
    {
        unchecked
        {
            uint h = (uint)seed;
            h ^= (uint)x * 374761393u;
            h = (h << 13) | (h >> 19);
            h ^= (uint)z * 668265263u;
            h *= 1274126177u;
            h ^= h >> 16;

            // Extract two independent 16-bit values and map to [-1f, 1f]
            float jx = ((h & 0xFFFFu) / 32767.5f) - 1.0f;
            float jz = (((h >> 16) & 0xFFFFu) / 32767.5f) - 1.0f;

            return new Vector2(jx, jz);
        }
    }
}
