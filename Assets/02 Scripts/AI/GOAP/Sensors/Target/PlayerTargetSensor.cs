using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class PlayerTargetSensor : LocalTargetSensorBase, IInjectable
{
    private AttackConfigSO attackConfig;

    public override void Created()
    {
        
    } 

    public override void Update()
    {
        //throw new System.NotImplementedException();
    }

    public override ITarget Sense(IActionReceiver agent, IComponentReference references, ITarget existingTarget)
    {
        if(existingTarget is DynamicPositionTarget) return existingTarget;

        var data = references.GetCachedComponent<PerceptionBehaviourBase>();
        return new DynamicPositionTarget(()=>data.CurrentTargetPosition);
    }

    public void Inject(GoapInjector injector)
    {
        attackConfig = injector.attackConfig;
    }
}
