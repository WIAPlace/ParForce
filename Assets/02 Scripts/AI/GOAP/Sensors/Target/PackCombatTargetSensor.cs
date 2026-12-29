using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class PackCombatTargetSensor : LocalTargetSensorBase
{
    public override void Created() { }
    public override void Update() { }

    public override ITarget Sense(IActionReceiver agent, IComponentReference references, ITarget existingTarget)
    {
        var packMember = references.GetCachedComponent<PackMember>();

        // 1. Validate that the pack exists and has an active combat target
        if (packMember == null || packMember.Group == null || packMember.Group.CurrentTarget == null)
        {
            return null;
        }

        Transform targetTransform = packMember.Group.CurrentTarget;

        // 2. Reuse the existing TransformTarget instance to avoid GC allocations
        if (existingTarget is TransformTarget transformTarget)
        {
            transformTarget.SetTransform(targetTransform);
            return transformTarget;
        }

        // 3. First-time allocation when acquiring a target
        return new TransformTarget(targetTransform);
    }
}
