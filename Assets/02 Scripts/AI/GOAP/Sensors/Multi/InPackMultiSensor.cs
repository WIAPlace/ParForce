using CrashKonijn.Goap.Runtime;
using CrashKonijn.Goap.Wolf;
using CrashKonijn.Agent.Core;
using UnityEngine;
using UnityEditor.Rendering.Universal;

// checks for if they are in a pack and where the leader is.
public class InPackMultiSensor : MultiSensorBase
{
    public override void Created(){}
    public override void Update(){}

    public InPackMultiSensor()
    {
        AddLocalWorldSensor<InPackKey>((agent, refs) => refs.GetCachedComponent<PackMember>().InGroup);
        AddLocalWorldSensor<IsPackLeaderKey>((agent, refs) => refs.GetCachedComponent<PackMember>().IsLeader);
        AddLocalTargetSensor<PackLeaderTargetKey>((agent, refs, target) =>
        {
            Transform found = refs.GetCachedComponent<PackMember>().Group.Leader.gameObject.transform;
            if (found == null) return null;
            if (target is TransformTarget tfTarget)
                return tfTarget.SetTransform(found);
            return new TransformTarget(found);
        });
    }
}
