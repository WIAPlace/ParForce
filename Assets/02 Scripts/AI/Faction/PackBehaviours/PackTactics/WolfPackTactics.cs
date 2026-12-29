using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "AI/Pack Tactics/Wolf Tactics Profile")]
public class WolfTacticsProfile : PackTacticsProfile
{
    [Header("Tactical Thresholds")]
    [Tooltip("If true, the pack waits for flankers to get into position before rushing.")]
    public bool coordinateAmbush = true;

    public override void EvaluateAndAssignOrders(PackGroup group, float deltaTime)
    {
        PackMember leader = group.Leader;
        if (leader == null) return;

        // 1. NON-COMBAT: Everyone follows the Alpha
        if (group.CurrentTarget == null)
        {
            foreach (var member in group.Members)
            {
                member.IsInTacticalPosition = false;
                member.CurrentOrder = (member == leader) ? PackOrder.None : PackOrder.FollowLeader;
            }
            return;
        }

        // 2. COMBAT: Gather subordinates sorted by hierarchy (Betas first, Omegas last)
        List<PackMember> subordinates = group.Members
            .Where(m => m != leader)
            .OrderByDescending(m => m.hierarchyRank)
            .ToList();

        // Small pack fallback (1 or 2 wolves total): Just attack together
        if (subordinates.Count <= 1)
        {
            leader.CurrentOrder = PackOrder.AllOutAttack;
            foreach (var sub in subordinates) sub.CurrentOrder = PackOrder.AllOutAttack;
            return;
        }

        // Check if flankers are already in position to spring the trap
        bool flankersReady = subordinates.Any(m =>
            (m.CurrentOrder == PackOrder.FlankLeft || m.CurrentOrder == PackOrder.FlankRight)
            && m.IsInTacticalPosition);

        if (!coordinateAmbush || flankersReady)
        {
            // Spring the trap! Everyone attacks at once
            leader.CurrentOrder = PackOrder.AllOutAttack;
            foreach (var sub in subordinates)
            {
                sub.CurrentOrder = PackOrder.AllOutAttack;
            }
            return;
        }

        // 3. ASSIGN FLANKERS SPATIALLY (Smart positioning so wolves don't cross paths)
        Vector3 targetPos = group.CurrentTarget.position;
        Vector3 forwardToTarget = (targetPos - leader.transform.position).normalized;
        Vector3 rightOfTarget = Vector3.Cross(Vector3.up, forwardToTarget).normalized;

        PackMember leftFlanker = null;
        PackMember rightFlanker = null;

        // Pick the subordinate furthest to the left for FlankLeft, and furthest right for FlankRight
        leftFlanker = subordinates
            .OrderBy(m => Vector3.Dot((m.transform.position - targetPos).normalized, rightOfTarget))
            .FirstOrDefault();

        rightFlanker = subordinates
            .Where(m => m != leftFlanker)
            .OrderByDescending(m => Vector3.Dot((m.transform.position - targetPos).normalized, rightOfTarget))
            .FirstOrDefault();

        if (leftFlanker != null) leftFlanker.CurrentOrder = PackOrder.FlankLeft;
        if (rightFlanker != null) rightFlanker.CurrentOrder = PackOrder.FlankRight;

        // 4. ASSIGN REMAINING SUBORDINATES (Distract / Harass)
        foreach (var sub in subordinates)
        {
            if (sub == leftFlanker || sub == rightFlanker) continue;

            // Lowest-ranking Omegas act as distractions in front of the prey
            sub.CurrentOrder = PackOrder.Distract;
        }

        // Alpha holds back or pressures lightly until flankers are ready
        leader.CurrentOrder = PackOrder.Distract;
    }
}

