using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class TacticalPositionSensor : LocalTargetSensorBase
{
    

    public override void Created() { }
    public override void Update() { }

    public override ITarget Sense(IActionReceiver agent, IComponentReference references, ITarget existingTarget)
    {
        if(existingTarget is DynamicPositionTarget) return existingTarget;

        var data = references.GetCachedComponent<PackMember>();
        // if destination is null return to self
        // keeping as V3 0 for testing.
        return new DynamicPositionTarget(()=> data.CurrentTacticalDestination ?? Vector3.zero);//data.gameObject.transform.position);
    }
}

