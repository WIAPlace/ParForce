using CrashKonijn.Goap.Runtime;
using UnityEngine;
using CrashKonijn.Goap.Wolf;

public class WolfPerceptionMultiSensor : MultiSensorBase
{
    public override void Created(){}
    public override void Update(){}

     public WolfPerceptionMultiSensor()
    {
        AddLocalWorldSensor<CanSeePrey>((wolf, refs) => refs.GetCachedComponent<WolfPerceptionBehaviour>().HasSight ? 1 : 0);
        AddLocalWorldSensor<AllyCount>((wolf, refs) => refs.GetCachedComponent<WolfPerceptionBehaviour>().AllyCount);
        //AddLocalTargetSensor<CurrentPreyTarget>((wolf, refs, prev) => new TransformTarget(refs.GetCachedComponent<WolfPerceptionBehaviour>().GetTargetInSight()));
    }
}
