using UnityEngine;
using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Core;


public class WolfAgentTypeConfigFactory : AgentTypeFactoryBase
{
    [SerializeField] private KillPlayerCapabilityFactory killPlayerCapability;

    public override IAgentTypeConfig Create()
    {
        var builder = this.CreateBuilder("Wolf");

        builder.AddCapability<WanderCapability>();



        return builder.Build();
    }
}
