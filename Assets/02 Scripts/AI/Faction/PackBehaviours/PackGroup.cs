using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PackGroup
{
    public List<PackMember> Members { get; private set; } = new List<PackMember>();
    public Transform CurrentTarget { get; set; }
    public Vector3 targetsLastPosition;

    private PackTacticsProfile tacticsProfile;
    private float evaluationTimer;
    private const float EVALUATION_INTERVAL = 1f; // Re-evaluate tactics once per second

    public float ChipAttackTimer { get; set; }
    public int AttackerRotationIndex { get; set; }
    public GroupAction currentGroupAction{get;set;} = GroupAction.Wander;


    public PackMember Leader => Members
        .Where(m => m != null && m.gameObject.activeInHierarchy)
        .OrderByDescending(m => m.hierarchyRank)
        .FirstOrDefault();

    public PackGroup(PackMember founder, PackTacticsProfile profile)
    {
        this.tacticsProfile = profile;
        AddMember(founder);
    }

    public void AddMember(PackMember member)
    {
        if (member == null || Members.Contains(member)) return;

        // Remove from old group if switching packs
        member.Group?.RemoveMember(member);

        Members.Add(member);
        member.Group = this;
        ForceImmediateEvaluation();
    }

    public void RemoveMember(PackMember member)
    {
        if (member == null || !Members.Contains(member)) return;

        Members.Remove(member);
        member.Group = null;
        member.CurrentOrder = PackOrder.None;
        member.IsInTacticalPosition = false;
        ForceImmediateEvaluation();
    }

    /// Called from the current Leader's Update() loop so only ONE agent ticks the group.
    public void TickGroup(float deltaTime)
    {
        // Clean up any dead/destroyed members
        Members.RemoveAll(m => m == null);
        if (Members.Count == 0) return;

        evaluationTimer -= deltaTime;
        if (evaluationTimer <= 0f)
        {
            evaluationTimer = EVALUATION_INTERVAL;
            tacticsProfile?.EvaluateAndAssignOrders(this,EVALUATION_INTERVAL);
        }
    }

    public void ForceImmediateEvaluation()
    {
        evaluationTimer = 0f;
    }
}

public enum GroupAction
{
    Wander = 0,
    Investigate = 1,
    Stalk = 2,
    Chase = 3
}

