using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

[CreateAssetMenu(menuName = "AI/Pack Tactics/Harass and Execute Profile")]
public class HarassAndExecuteProfile : PackTacticsProfile
{
    [Header("Health Thresholds")]
    [Range(0.05f, 0.9f)]
    [Tooltip("Below this health %, all wolves abandon circling and attack together.")]
    public float frenzyHealthThreshold = 0.30f;

    [Header("Chip Damage Settings")]
    [Tooltip("How many wolves lunge in at the same time during the circling phase.")]
    public int simultaneousAttackers = 2;

    [Tooltip("How often (in seconds) a new wave of wolves darts in to attack.")]
    public float chipWaveInterval = 3.5f;

    public override void EvaluateAndAssignOrders(PackGroup group,float deltaTime)
    {
        PackMember leader = group.Leader;
        if (leader == null) return;

        // NON-COMBAT: Follow the Alpha
        if (group.CurrentTarget == null)
        {
            foreach (var member in group.Members)
            {
                member.IsInTacticalPosition = false;
                member.CurrentOrder = (member == leader) ? PackOrder.None : PackOrder.FollowLeader;
            }
            return;
        }

        // CHECK TARGET HEALTH
        float targetHealthPct = 1f;

        EntityData entityData = EntityRegistry.Instance.GetEntityData(group.CurrentTarget.gameObject);
        if (entityData!=null)
        {
            targetHealthPct = entityData.HealthPercentage;
        }

        // LOW HEALTH PHASE: Blood Frenzy (All-Out Attack)
        if (targetHealthPct <= frenzyHealthThreshold)
        {
            foreach (var member in group.Members)
            {
                member.CurrentOrder = PackOrder.AllOutAttack;
            }
            return;
        }

        // HIGH HEALTH PHASE: Circle & Chip Damage
        // Sort consistently so our rotation index stays predictable
        List<PackMember> activeWolves = group.Members
            .Where(m => m != null && m.isActiveAndEnabled)
            .OrderBy(m => m.GetInstanceID())
            .ToList();

        // Advance the attacker wave timer (TickGroup runs every ~1.0s, or pass deltaTime)
        //Debug.Log("Evaluated at : " + Time.time);
        group.ChipAttackTimer -= 1;
        if (group.ChipAttackTimer <= 0f)
        {
            //Debug.Log("Chip at : " + Time.time);
            group.ChipAttackTimer = chipWaveInterval;
            group.AttackerRotationIndex = (group.AttackerRotationIndex + 1) % activeWolves.Count;

            // Pick 'simultaneousAttackers' wolves starting at the current rotation index to lunge in
            int attackersToPick = Mathf.Min(simultaneousAttackers, activeWolves.Count);
            for (int i = 0; i < attackersToPick; i++)
            {
                int index = (group.AttackerRotationIndex + i) % activeWolves.Count;
                activeWolves[index].CurrentOrder = PackOrder.ChipAttack;
            }
        }

        // Default everyone to circling the target
        for (int i = 0; i < activeWolves.Count; i++)
        {
            if(activeWolves[i].CurrentOrder == PackOrder.ChipAttack) continue;
            activeWolves[i].CurrentOrder = PackOrder.CircleTarget;
        }

        
    }
}
