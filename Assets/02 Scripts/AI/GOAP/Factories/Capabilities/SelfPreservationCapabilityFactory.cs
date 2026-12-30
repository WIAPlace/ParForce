using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using NUnit.Framework;
public class SelfPreservationCapabilityFactory : CapabilityFactoryBase
{
    public override ICapabilityConfig Create()
    {
        var builder = new CapabilityBuilder("SelfPreservationCapability");

        builder.AddMultiSensor<ThreatMultisensor>();

        builder.AddTargetSensor<FleeTargetSensor>()
            .SetTarget<FleeTargetKey>();

        builder.AddAction<FleeAction>()
            .AddCondition<Threat>(Comparison.SmallerThan,93)// testing
            .AddEffect<Threat>(EffectType.Increase)
            .SetBaseCost(1)
            .SetTarget<FleeTargetKey>();

        return builder.Build();
    }
}
