using System.Collections.Generic;
using EQS;
using EQS.Generators;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "EQS/Generators/NavMeshDonut", fileName = "Gen_NavMeshDonut")]
public class NavMeshDonutGenerator : EQSGeneratorBase 
{
    [Header("Ring Settings")]
    [Tooltip("Inner deadzone radius (leave > 0 for a donut shape to avoid crowding the center).")]
    public float innerRadius = 2.0f;

    [Tooltip("Outer maximum search radius.")]
    public float outerRadius = 10.0f;

    [Tooltip("Number of concentric rings between inner and outer radius.")]
    public int ringCount = 3;

    [Tooltip("Number of points along the innermost ring (outer rings scale automatically if enabled).")]
    public int pointsPerRing = 8;

    [Tooltip("Scales point count on outer rings so spacing stays uniform across the forest floor.")]
    public bool uniformArcSpacing = true;

    [Header("Organic Forest Adjustments")]
    [Range(0f, 1f)]
    [Tooltip("Adds organic radial and angular jitter so AI doesn't move in rigid circles.")]
    public float organicNoise = 0.25f;

    [Tooltip("Rotates every second ring by half an angle step to stagger points (better tree cover coverage).")]
    public bool staggerRings = true;

    [Tooltip("Projects generated points onto the NavMesh to handle forest hills and slopes.")]
    public bool projectToNavMesh = true;
    public float navMeshSampleRadius = 2.0f;


    public override IReadOnlyList<QueryPoint> Generate(EQSContext context)
    {
        var points = new List<QueryPoint>();
        Vector3 center = context.QuerierPosition; // Swap to TargetPosition if generating flanking rings around an enemy

        if (ringCount <= 0 || pointsPerRing <= 0)
            return points;

        float radialStep = ringCount > 1 ? (outerRadius - innerRadius) / (ringCount - 1) : 0f;

        for (int r = 0; r < ringCount; r++)
        {
            float currentRadius = ringCount == 1 
                ? (innerRadius + outerRadius) * 0.5f 
                : innerRadius + (r * radialStep);

            // Scale points on outer rings so points don't get too sparse far away
            int countInThisRing = pointsPerRing;
            if (uniformArcSpacing && innerRadius > 0.01f)
            {
                countInThisRing = Mathf.Max(pointsPerRing, Mathf.RoundToInt(pointsPerRing * (currentRadius / innerRadius)));
            }

            float angleStep = (Mathf.PI * 2f) / countInThisRing;
            float staggerOffset = (staggerRings && r % 2 == 1) ? angleStep * 0.5f : 0f;

            for (int p = 0; p < countInThisRing; p++)
            {
                float angle = (p * angleStep) + staggerOffset;
                float radius = currentRadius;

                // Apply organic noise to break up circular patterns
                if (organicNoise > 0f)
                {
                    angle += (Random.value - 0.5f) * angleStep * organicNoise;
                    radius += (Random.value - 0.5f) * radialStep * organicNoise;
                }

                Vector3 offset = new Vector3(
                    Mathf.Cos(angle) * radius,
                    0f,
                    Mathf.Sin(angle) * radius
                );

                Vector3 worldPos = center + offset;

                // Snap to forest terrain/NavMesh and discard unreachable spots (like inside thick tree trunks)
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
