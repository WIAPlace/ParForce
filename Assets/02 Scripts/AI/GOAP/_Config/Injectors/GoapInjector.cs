using UnityEngine;
using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Core;
using EQS;

public class GoapInjector : MonoBehaviour, IGoapInjector
{
    public AttackConfigSO attackConfig;
    public EnvironmentQueryAsset CloseCoverAsset;

    public void Inject(IAction action)
    {
        if(action is IInjectable injectable)
        {
            injectable.Inject(this);
        }
    }

    public void Inject(IGoal goal)
    {
        if(goal is IInjectable injectable)
        {
            injectable.Inject(this);
        }
    }

    public void Inject(ISensor sensor)
    {
        if(sensor is IInjectable injectable)
        {
            injectable.Inject(this);
        }
        if(sensor is CloseCover_EQSTargetSensor closeCover)
        {
            closeCover.Inject(CloseCoverAsset);
        }
    }

    public void Inject(IAgentTypeFactory factory)
    {
        if(factory is IInjectable injectable)
        {
            injectable.Inject(this);
        }
    }

    public void Inject(ICapabilityFactory factory)
    {
        if(factory is IInjectable injectable)
        {
            injectable.Inject(this);
        }
    }
}
