using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class PlayerTargetSensor : LocalTargetSensorBase, IInjectable
{
    private AttackConfigSO attackConfig;
    public Collider[] colliders = new Collider[4];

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
        return data?.CurrentTarget != null ? new TransformTarget(data.CurrentTarget) : null;
        /*
        if(Physics.OverlapSphereNonAlloc(agent.Transform.position,attackConfig.SensorRadius, colliders, attackConfig.AttackableLayerMask) > 0)
        {
            return new TransformTarget(colliders[0].transform);
        }

        return null;
        */
    }

    public void Inject(GoapInjector injector)
    {
        attackConfig = injector.attackConfig;
    }
}
