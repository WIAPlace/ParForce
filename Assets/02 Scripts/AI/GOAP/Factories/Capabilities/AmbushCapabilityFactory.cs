using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Cursed;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;

public class AmbushCapabilityFactory : CapabilityFactoryBase, IInjectable
{
    GoapInjector injector;

    public override ICapabilityConfig Create()
    {
        var builder = new CapabilityBuilder("AmbushCapability");

        // Goal
        builder.AddGoal<EliminateThreatGoal>()
            .AddCondition<PlayerHealth>(Comparison.SmallerThanOrEqual, 0);

        // Actions
        builder.AddAction<MoveToHideAction>()
            .SetTarget<CoverTarget>()
            .AddEffect<IsHiddenKey>(EffectType.Increase)
            .SetStoppingDistance(0.8f);

        builder.AddAction<WaitInAmbushAction>()
            .SetTarget<CoverTarget>()
            .AddCondition<IsHiddenKey>(Comparison.GreaterThanOrEqual, 1)
            .AddCondition<PlayerInAmbushRange>(Comparison.SmallerThanOrEqual, 0)
            .AddEffect<PlayerInAmbushRange>(EffectType.Increase)
            .SetStoppingDistance(0.5f);

        builder.AddAction<SneakAttackAction>()
            .SetTarget<PlayerTarget>()
            .AddCondition<IsHiddenKey>(Comparison.GreaterThanOrEqual, 1)
            .AddCondition<PlayerInAmbushRange>(Comparison.GreaterThanOrEqual, 1)
            .AddEffect<PlayerHealth>(EffectType.Decrease)
            .SetStoppingDistance(1.5f);

        // Sensors
        builder.AddWorldSensor<PlayerAmbushRangeSensor>()
            .SetKey<PlayerInAmbushRange>();

        builder.AddWorldSensor<IsHiddenSensor>()
            .SetKey<IsHiddenKey>();

        builder.AddTargetSensor<CloseCover_EQSTargetSensor>()
            .SetTarget<CoverTarget>();

        return builder.Build();
    }

    public void Inject(GoapInjector injector)
    {
        this.injector = injector; 
    }
}
