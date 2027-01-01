using System.Collections.Generic;
using EQS;
using EQS.Generators;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "EQS/Generators/NavMeshHex", fileName = "Gen_NavMeshHex")]
public class HexDonutEQSGenerator : EQSGeneratorBase
{
    [Header("Hex Grid & Donut Settings")]
    [Tooltip("Distance between adjacent hex centers in meters.")]
    public float hexSpacing = 1.5f;

    [Tooltip("Inner deadzone radius (set > 0 for a donut shape).")]
    public float innerRadius = 2.0f;

    [Tooltip("Outer maximum search radius.")]
    public float outerRadius = 10.0f;

    [Header("Forest Terrain Settings")]
    [Tooltip("Projects hex points onto the NavMesh and discards points inside tree trunks/obstacles.")]
    public bool projectToNavMesh = true;
    public float navMeshSampleRadius = 1.5f;

    // Precomputed constant for pointy-top hex row height: sqrt(3) / 2
    private const float Sqrt3Half = 0.8660254f;

    public override IReadOnlyList<QueryPoint> Generate(EQSContext context)
    {
        var points = new List<QueryPoint>();
        Vector3 center = context.QuerierPosition; // Or context.TargetPosition for flanking around an enemy

        if (hexSpacing <= 0.05f || outerRadius <= 0f)
            return points;

        float rowHeight = hexSpacing * Sqrt3Half;
        float innerSq = innerRadius * innerRadius;
        float outerSq = outerRadius * outerRadius;

        // 1. Determine world-space integer grid bounds that enclose the outerRadius
        int minRow = Mathf.FloorToInt((center.z - outerRadius) / rowHeight);
        int maxRow = Mathf.CeilToInt((center.z + outerRadius) / rowHeight);

        int minCol = Mathf.FloorToInt((center.x - outerRadius) / hexSpacing) - 1;
        int maxCol = Mathf.CeilToInt((center.x + outerRadius) / hexSpacing) + 1;

        // 2. Iterate through global hex coordinates
        for (int row = minRow; row <= maxRow; row++)
        {
            float worldZ = row * rowHeight;

            // Odd rows are shifted half a step right to form the interlocking hex pattern
            float rowOffsetX = (row & 1) != 0 ? hexSpacing * 0.5f : 0f;

            for (int col = minCol; col <= maxCol; col++)
            {
                float worldX = (col * hexSpacing) + rowOffsetX;

                // 3. Fast squared-distance check to carve out the donut shape
                float dx = worldX - center.x;
                float dz = worldZ - center.z;
                float distSq = (dx * dx) + (dz * dz);

                if (distSq < innerSq || distSq > outerSq)
                    continue;

                Vector3 worldPos = new Vector3(worldX, center.y, worldZ);

                // 4. Snap to forest slopes and filter out points inside tree trunks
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
}
