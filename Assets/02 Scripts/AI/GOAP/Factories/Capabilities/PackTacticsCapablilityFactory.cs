using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;

public class PackTacticsCapabilityFactory : CapabilityFactoryBase
{
    public override ICapabilityConfig Create()
    {
        var builder = new CapabilityBuilder("PackTacticsCapability");
        
        // High-level Goal
        builder.AddGoal<EliminateThreatGoal>()
            .AddCondition<TargetEliminatedKey>(Comparison.GreaterThanOrEqual, 1);

        // Follow LEader Goal
        
        // Action that checks: AssignedOrderKey == (int)PackOrder.CircleTarget
        builder.AddAction<CircleTargetAction>()
            .SetTarget<TacticalPositionKey>()
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.CircleTarget)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.CircleTarget)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(1);

        // Action that checks: AssignedOrderKey == (int)PackOrder.ChipAttack
        builder.AddAction<ChipAttackAction>()
            .SetTarget<PackCombatTargetKey>()
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.ChipAttack)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.ChipAttack)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(1);

        // Register the Local World Sensor
        builder.AddWorldSensor<AssignedOrderSensor>()
            .SetKey<AssignedOrderKey>();
        
        builder.AddTargetSensor<PackCombatTargetSensor>()
            .SetTarget<PackCombatTargetKey>();
            
        builder.AddAction<CircleTargetAction>()
            .SetTarget<TacticalPositionKey>()
            .SetStoppingDistance(1.0f) // Generous distance so slight orbit shifts don't stall movement
            .SetMoveMode(CrashKonijn.Agent.Core.ActionMoveMode.MoveBeforePerforming) // Runs to ring first, then orbits in Perform()
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.CircleTarget)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.CircleTarget)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(1);

        builder.AddAction<ChipAttackAction>()
            .SetTarget<PackCombatTargetKey>()
            .SetStoppingDistance(1.8f) // Bite/melee reach
            .SetMoveMode(CrashKonijn.Agent.Core.ActionMoveMode.MoveBeforePerforming)
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.ChipAttack)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.ChipAttack)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(1);
        
        builder.AddAction<AllOutAttackAction>()
            .SetTarget<PackCombatTargetKey>()
            .SetStoppingDistance(1.8f)
            .SetMoveMode(CrashKonijn.Agent.Core.ActionMoveMode.MoveBeforePerforming)
            .AddCondition<AssignedOrderKey>(Comparison.GreaterThanOrEqual, (int)PackOrder.AllOutAttack)
            .AddCondition<AssignedOrderKey>(Comparison.SmallerThanOrEqual, (int)PackOrder.AllOutAttack)
            .AddEffect<TargetEliminatedKey>(EffectType.Increase)
            .SetBaseCost(1);

        return builder.Build();

    }
}
