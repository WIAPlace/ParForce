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
        var data = references.GetCachedComponent<NetworkEntity>();
        if(existingTarget is PositionTarget positionTarget)
        {
            return positionTarget.SetPosition(data.CurrentTarget);
        }
        return new PositionTarget(data.CurrentTarget);
    }

    public void Inject(GoapInjector injector)
    {
        attackConfig = injector.attackConfig;
    }
}
