using UnityEngine;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Core;


public class WolfAgentTypeConfigFactory : AgentTypeFactoryBase
{
    
    public override IAgentTypeConfig Create()
    {
        var builder = this.CreateBuilder("Wolf");

        builder.AddCapability<WanderCapability>();
        builder.AddCapability<KillPlayerCapabilityFactory>();
        builder.AddCapability<PackTacticsCapabilityFactory>();
        builder.AddCapability<SelfPreservationCapabilityFactory>();

        return builder.Build();
    }
}
