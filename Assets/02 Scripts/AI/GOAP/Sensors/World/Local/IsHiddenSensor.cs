using CrashKonijn.Agent.Core;
using CrashKonijn.Goap.Core;
using CrashKonijn.Goap.Runtime;
using UnityEngine;

public class IsHiddenSensor : LocalWorldSensorBase
{
    public override void Created() { }
    public override void Update() { }

    public override SenseValue Sense(IActionReceiver agent, IComponentReference references)
    {
        var stealth = references.GetCachedComponent<PerceptionBehaviourBase>();
        if (stealth == null)
            return false;

        return stealth.IsHidden;
    }
}
