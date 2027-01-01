using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class CursedAgentTypeConfigFactory : AgentTypeFactoryBase
{
    public override IAgentTypeConfig Create()
    {
        var builder = this.CreateBuilder("Cursed");

        builder.AddCapability<WanderCapability>();
        builder.AddCapability<KillPlayerCapabilityFactory>();
        builder.AddCapability<AmbushCapabilityFactory>();


        return builder.Build();
    }
}
