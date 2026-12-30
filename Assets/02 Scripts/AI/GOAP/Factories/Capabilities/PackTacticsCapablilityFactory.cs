using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using NUnit.Framework;

public class PackTacticsCapabilityFactory : CapabilityFactoryBase
{
    public override ICapabilityConfig Create()
    {
        var builder = new CapabilityBuilder("PackTacticsCapability");
        
        // High-level Goal
        builder.AddGoal<EliminateThreatGoal>()
            .AddCondition<TargetEliminatedKey>(Comparison.GreaterThanOrEqual, 1)
            .AddCondition<Threat>(Comparison.GreaterThan,100); // their own threat.

        // Register the Local World Sensor
        builder.AddWorldSensor<AssignedOrderSensor>()
            .SetKey<AssignedOrderKey>();
        
        // sensor for who should be the focus of the group's attack
        builder.AddTargetSensor<PackCombatTargetSensor>()
            .SetTarget<PackCombatTargetKey>();
        
        // Sensor for where they should move to
        builder.AddTargetSensor<TacticalPositionSensor>()
            .SetTarget<TacticalPositionKey>();

        builder.AddMultiSensor<InPackMultiSensor>();
        
        // Action that checks: AssignedOrderKey == (int)PackOrder.CircleTarget
        builder.AddAction<CircleTargetAction>()
            .SetTarget<TacticalPositionKey>()
            .SetStoppingDistance(1.0f) // Generous distance so slight orbit shifts don't stall movement
            .SetMoveMode(CrashKonijn.Agent.Core.ActionMoveMode.MoveBeforePerforming) // Runs to ring first, then orbits in Perform()
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.CircleTarget)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.CircleTarget)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(2);

        // Action that checks: AssignedOrderKey == (int)PackOrder.ChipAttack
        builder.AddAction<ChipAttackAction>()
            .SetTarget<PackCombatTargetKey>()
            .SetStoppingDistance(1.8f) // Bite/melee reach
            .SetMoveMode(CrashKonijn.Agent.Core.ActionMoveMode.MoveBeforePerforming)
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.ChipAttack)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.ChipAttack)
            .AddCondition<Threat>(Comparison.GreaterThanOrEqual,100)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(3);
        
        // Action that checks : AssignedOrderKey == (int)PackOrder.AllOutAttack
        builder.AddAction<AllOutAttackAction>()
            .SetTarget<PackCombatTargetKey>()
            .SetStoppingDistance(1.8f)
            .SetMoveMode(CrashKonijn.Agent.Core.ActionMoveMode.MoveBeforePerforming)
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.AllOutAttack)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.AllOutAttack)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(3);

        // Compatibility with wander action, but for packs
        // will probably wanna make a custom sensor for this action, for now they will jsut follow the leader.
        builder.AddAction<PackWanderAction>()
            .AddCondition<InPackKey>(Comparison.GreaterThan,0)
            .AddCondition<IsPackLeaderKey>(Comparison.SmallerThanOrEqual,0)
            .AddEffect<IsWandering>(EffectType.Increase)
            .SetBaseCost(4)
            .SetTarget<PackLeaderTargetKey>() 
            .SetInRange(1);

        return builder.Build();

    }
}
