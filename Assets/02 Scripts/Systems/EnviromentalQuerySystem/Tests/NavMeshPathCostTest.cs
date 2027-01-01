using EQS;
using EQS.Tests;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "EQS/Tests/NavMeshPathCostTest", fileName = "Test_NavMeshPathCostTest")]
public class NavMeshPathCostTest : EQSTestBase
{
    public enum ScoringMode
    {
        PathLength,
        DetourRatio,
        WeightedAreaCost
    }

    [Header("Pathing Settings")]
    [SerializeField] private ScoringMode scoringMode = ScoringMode.DetourRatio;
    [SerializeField] private bool rejectUnreachable = true;
    [SerializeField] private float maxPathLength = 25f;
    [SerializeField] private float maxDetourRatio = 2.5f;
    [SerializeField] private int areaMask = NavMesh.AllAreas;

    private static NavMeshPath _sharedPath;

    public override float Evaluate(in QueryPoint point, in EQSContext context)
    {
        _sharedPath ??= new NavMeshPath();

        // Snap the querier's starting position to the NavMesh
        if (!NavMesh.SamplePosition(context.QuerierPosition, out NavMeshHit startHit, 2.0f, areaMask))
            return 0f;

        // Calculate NavMesh path to this candidate point
        bool hasPath = NavMesh.CalculatePath(startHit.position, point.Position, areaMask, _sharedPath);

        // Reject unreachable or partial paths (e.g., across a steep forest ravine)
        if (!hasPath || _sharedPath.status != NavMeshPathStatus.PathComplete)
            return rejectUnreachable ? 0f : 0.001f;

        // Measure path distance or NavMesh area-weighted cost
        float pathMetric = scoringMode == ScoringMode.WeightedAreaCost
            ? CalculateWeightedPathCost(_sharedPath)
            : CalculatePathLength(_sharedPath);

        if (pathMetric > maxPathLength)
            return rejectUnreachable ? 0f : 0.001f;

        // Return normalized multiplier in (0, 1] 
        switch (scoringMode)
        {
            case ScoringMode.PathLength:
            case ScoringMode.WeightedAreaCost:
                return Mathf.Clamp01(1f - (pathMetric / Mathf.Max(0.01f, maxPathLength)));

            case ScoringMode.DetourRatio:
                float directDist = Mathf.Max(0.1f, Vector3.Distance(startHit.position, point.Position));
                float ratio = pathMetric / directDist; // 1.0 = straight line, > 1.0 = detour

                if (rejectUnreachable && ratio > maxDetourRatio)
                    return 0f;

                float normalized = 1f - Mathf.Clamp01((ratio - 1f) / Mathf.Max(0.01f, maxDetourRatio - 1f));
                return Mathf.Max(0.001f, normalized);

            default:
                return 1f;
        }
    }

    private static float CalculatePathLength(NavMeshPath path)
    {
        Vector3[] corners = path.corners;
        if (corners == null || corners.Length < 2)
            return 0f;

        float total = 0f;
        for (int i = 1; i < corners.Length; i++)
        {
            total += Vector3.Distance(corners[i - 1], corners[i]);
        }
        return total;
    }

    private static float CalculateWeightedPathCost(NavMeshPath path)
    {
        Vector3[] corners = path.corners;
        if (corners == null || corners.Length < 2)
            return 0f;

        float totalCost = 0f;
        for (int i = 1; i < corners.Length; i++)
        {
            Vector3 segStart = corners[i - 1];
            Vector3 segEnd = corners[i];
            float dist = Vector3.Distance(segStart, segEnd);

            Vector3 mid = (segStart + segEnd) * 0.5f;
            float areaMultiplier = 1f;
            if (NavMesh.SamplePosition(mid, out NavMeshHit hit, 0.5f, NavMesh.AllAreas))
            {
                int areaIndex = Mathf.RoundToInt(Mathf.Log(hit.mask, 2));
                areaMultiplier = NavMesh.GetAreaCost(areaIndex);
            }

            totalCost += dist * areaMultiplier;
        }
        return totalCost;
    }
}
