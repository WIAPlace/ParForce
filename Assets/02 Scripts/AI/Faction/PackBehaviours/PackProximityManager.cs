using System.Collections.Generic;
using UnityEngine;

public class PackProximityManager : MonoBehaviour
{
    public static PackProximityManager Instance { get; private set; }

    [Header("Proximity Settings")]
    [Tooltip("Set cellSize equal to your joinRadius for maximum efficiency.")]
    [SerializeField] private float joinRadius = 15f;
    [SerializeField] private float leaveRadius = 30f;
    [SerializeField] private float disconnectGraceTime = 5f;
    [SerializeField] private int maxPackSize = 6;

    [Header("Performance / Time-Slicing")]
    [Tooltip("How many agents to evaluate per frame. Higher = faster reaction, lower = better FPS.")]
    [SerializeField] private int agentsPerFrame = 15;

    // Master list of all active pack-capable creatures in the scene
    private readonly List<PackMember> allMembers = new List<PackMember>(256);
    
    // Spatial Hash Grid: Maps a 2D grid coordinate to a reusable list of members in that cell
    private readonly Dictionary<Vector2Int, List<PackMember>> spatialGrid = new Dictionary<Vector2Int, List<PackMember>>(128);
    
    // Pool of lists so we never allocate new memory during gameplay
    private readonly Stack<List<PackMember>> listPool = new Stack<List<PackMember>>(128);

    private int currentSliceIndex = 0;
    private float joinRadiusSqr;
    private float leaveRadiusSqr;

    [Header("Debug Gizmos")]
    [SerializeField] private bool drawSpatialGrid = true;
    [SerializeField] private bool drawSelectedAgentRadii = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        joinRadiusSqr = joinRadius * joinRadius;
        leaveRadiusSqr = leaveRadius * leaveRadius;
    }

    // Call these from PackMember.OnEnable() and PackMember.OnDisable()
    public void Register(PackMember member)
    {
        if (!allMembers.Contains(member))
            allMembers.Add(member);
    }

    public void Unregister(PackMember member)
    {
        allMembers.Remove(member);
        if (currentSliceIndex >= allMembers.Count)
            currentSliceIndex = 0;
    }

    private void Update()
    {
        if (allMembers.Count == 0) return;

        // 1. Rebuild the spatial grid (very fast: just position math, no physics)
        RebuildSpatialGrid();

        // 2. Time-sliced proximity & split evaluation
        int checksToRun = Mathf.Min(agentsPerFrame, allMembers.Count);
        float simulatedDeltaTime = Time.deltaTime * ((float)allMembers.Count / checksToRun);

        for (int i = 0; i < checksToRun; i++)
        {
            if (currentSliceIndex >= allMembers.Count)
                currentSliceIndex = 0;

            PackMember member = allMembers[currentSliceIndex];
            currentSliceIndex++;

            if (member == null || !member.isActiveAndEnabled) continue;

            EvaluateMemberSplits(member, simulatedDeltaTime);
            EvaluateMemberMerges(member);
        }
    }

    private void RebuildSpatialGrid()
    {
        // Return all active lists to the pool without clearing dictionary keys
        foreach (var kvp in spatialGrid)
        {
            kvp.Value.Clear();
            listPool.Push(kvp.Value);
        }
        spatialGrid.Clear();

        for (int i = 0; i < allMembers.Count; i++)
        {
            PackMember member = allMembers[i];
            if (member == null || !member.isActiveAndEnabled) continue;

            Vector2Int cell = GetCellCoord(member.transform.position);

            if (!spatialGrid.TryGetValue(cell, out List<PackMember> bucket))
            {
                bucket = listPool.Count > 0 ? listPool.Pop() : new List<PackMember>(16);
                spatialGrid[cell] = bucket;
            }
            bucket.Add(member);
        }
    }

    private void EvaluateMemberMerges(PackMember member)
    {
        // Skip if this member's pack is already full
        if (member.Group != null && member.Group.Members.Count >= maxPackSize) return;

        Vector3 myPos = member.transform.position;
        Vector2Int centerCell = GetCellCoord(myPos);

        // Only check the agent's current cell and its 8 immediate neighbors (3x3 area)
        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                Vector2Int neighborCell = new Vector2Int(centerCell.x + x, centerCell.y + z);
                if (!spatialGrid.TryGetValue(neighborCell, out List<PackMember> neighbors)) continue;

                for (int i = 0; i < neighbors.Count; i++)
                {
                    PackMember other = neighbors[i];
                    if (other == member || other.factionTag != member.factionTag) continue;
                    if (member.Group != null && member.Group == other.Group) continue;

                    // Use sqrMagnitude to avoid expensive square root math
                    float distSqr = (other.transform.position - myPos).sqrMagnitude;
                    if (distSqr <= joinRadiusSqr)
                    {
                        TryMergePacks(member, other);
                        return; // Stop scanning once a merge happens this tick
                    }
                }
            }
        }
    }

    private void EvaluateMemberSplits(PackMember member, float effectiveDeltaTime)
    {
        if (member.Group == null || member.IsLeader || member.Group.Leader == null)
        {
            member.TimeOutOfRange = 0f;
            return;
        }

        float distToLeaderSqr = (member.transform.position - member.Group.Leader.transform.position).sqrMagnitude;

        if (distToLeaderSqr > leaveRadiusSqr)
        {
            member.TimeOutOfRange += effectiveDeltaTime;
            if (member.TimeOutOfRange >= disconnectGraceTime)
            {
                // Eject into a new solo pack
                member.TimeOutOfRange = 0f;
                member.Group.RemoveMember(member);
                member.InitializeSoloPack(); 
            }
        }
        else
        {
            member.TimeOutOfRange = 0f;
        }
    }

    private void TryMergePacks(PackMember a, PackMember b)
    {
        int countA = a.Group?.Members.Count ?? 1;
        int countB = b.Group?.Members.Count ?? 1;

        if (countA + countB > maxPackSize) return;

        // Determine which group has the higher-ranking Alpha
        int rankA = a.Group?.Leader?.hierarchyRank ?? a.hierarchyRank;
        int rankB = b.Group?.Leader?.hierarchyRank ?? b.hierarchyRank;

        PackGroup hostGroup = (rankA >= rankB) ? a.Group : b.Group;
        PackGroup absorbedGroup = (rankA >= rankB) ? b.Group : a.Group;

        if (hostGroup == null) return;

        // Transfer combat target if the absorbed pack was already fighting something
        if (hostGroup.CurrentTarget == null && absorbedGroup?.CurrentTarget != null)
            hostGroup.CurrentTarget = absorbedGroup.CurrentTarget;

        // Move all members from absorbedGroup into hostGroup
        if (absorbedGroup != null)
        {
            // Iterate backwards safely while removing items
            for (int i = absorbedGroup.Members.Count - 1; i >= 0; i--)
            {
                hostGroup.AddMember(absorbedGroup.Members[i]);
            }
        }
        else
        {
            PackMember loner = (hostGroup == a.Group) ? b : a;
            hostGroup.AddMember(loner);
        }
    }

    private Vector2Int GetCellCoord(Vector3 worldPos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPos.x / joinRadius),
            Mathf.FloorToInt(worldPos.z / joinRadius)
        );
    }

#if UNITY_EDITOR
    

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        // 1. Draw active cells in the Spatial Hash Grid
        if (drawSpatialGrid && spatialGrid != null)
        {
            foreach (var kvp in spatialGrid)
            {
                Vector2Int cell = kvp.Key;
                int memberCount = kvp.Value.Count;
                if (memberCount == 0) continue;

                // Convert grid coordinate back to world center
                Vector3 cellCenter = new Vector3(
                    (cell.x + 0.5f) * joinRadius,
                    0.1f, // Slightly above ground to avoid Z-fighting
                    (cell.y + 0.5f) * joinRadius
                );
                Vector3 cellSize = new Vector3(joinRadius, 0.2f, joinRadius);

                // Tint brighter if multiple agents are sharing the cell
                Gizmos.color = memberCount > 1 
                    ? new Color(0f, 1f, 0.5f, 0.25f) 
                    : new Color(0.2f, 0.6f, 1f, 0.1f);
                
                Gizmos.DrawCube(cellCenter, cellSize);
                Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.5f);
                Gizmos.DrawWireCube(cellCenter, cellSize);
            }
        }

        // 2. Draw Join/Leave Hysteresis rings around the currently selected PackMember
        if (drawSelectedAgentRadii && UnityEditor.Selection.activeGameObject != null)
        {
            if (UnityEditor.Selection.activeGameObject.TryGetComponent(out PackMember selected))
            {
                Vector3 pos = selected.transform.position;
                
                // Green inner ring = Join Radius
                UnityEditor.Handles.color = new Color(0.2f, 1f, 0.2f, 0.8f);
                UnityEditor.Handles.DrawWireDisc(pos, Vector3.up, joinRadius);

                // Red outer ring = Leave Radius
                UnityEditor.Handles.color = new Color(1f, 0.3f, 0.3f, 0.6f);
                UnityEditor.Handles.DrawWireDisc(pos, Vector3.up, leaveRadius);
            }
        }
    }
#endif

#if UNITY_EDITOR
    public List<PackGroup> GetActiveGroupsForEditor()
    {
        List<PackGroup> uniqueGroups = new List<PackGroup>();
        for (int i = 0; i < allMembers.Count; i++)
        {
            PackMember member = allMembers[i];
            if (member != null && member.Group != null && !uniqueGroups.Contains(member.Group))
            {
                uniqueGroups.Add(member.Group);
            }
        }
        return uniqueGroups;
    }
#endif


}
