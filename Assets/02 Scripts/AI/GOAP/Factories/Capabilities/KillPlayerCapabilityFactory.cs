using CrashKonijn.Agent.Runtime;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using UnityEngine;

public class KillPlayerCapabilityFactory : CapabilityFactoryBase, IInjectable
{
    [SerializeField] GoapInjector injector;

    public override ICapabilityConfig Create()
    {
        var builder = new CapabilityBuilder("KillPlayerCapability");

        builder.AddGoal<TestKillPlayerGoal>()
            .AddCondition<PlayerHealth>(Comparison.SmallerThanOrEqual, 0);

        builder.AddAction<MeleeAttackAction>()
            .SetTarget<PlayerTarget>()
            .AddEffect<PlayerHealth>(EffectType.Decrease)
            .SetBaseCost(injector.attackConfig.MeleeAttackCost)
            .SetInRange(injector.attackConfig.SensorRadius);

        builder.AddTargetSensor<PlayerTargetSensor>()
            .SetTarget<PlayerTarget>();

        builder.AddMultiSensor<ThreatMultisensor>();

        return builder.Build(); // build
    }

    public void Inject(GoapInjector injector)
    {
        this.injector = injector; 
    }
}
